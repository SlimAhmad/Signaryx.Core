// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Formats.Asn1;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    /// <summary>
    /// Stands in for a certificate authority and its timestamp server, so that tests need no network.
    /// </summary>
    public sealed class CertificateAuthorityBroker : IDisposable
    {
        private const string DigitalSignature = "1.3.6.1.5.5.7.3.36";
        private const string TimeStamping = "1.3.6.1.5.5.7.3.8";
        private const string TimestampInfo = "1.2.840.113549.1.9.16.1.4";
        private const string SigningCertificateAttribute = "1.2.840.113549.1.9.16.2.47";
        private const string TimestampPolicy = "1.2.3.4.1";
        private readonly HttpListener httpListener;
        private readonly X509Certificate2 timestampCertificate;
        private readonly string address;
        private readonly ConcurrentBag<byte[]> revokedSerialNumbers = new();

        public CertificateAuthorityBroker()
            : this(timestampLifetime: TimeSpan.FromDays(20))
        { }

        private CertificateAuthorityBroker(TimeSpan timestampLifetime)
        {
            (this.httpListener, this.address) = StartListener();
            this.RootCertificate = CreateRootCertificate();

            this.timestampCertificate = IssueCertificate(
                "Test Timestamp Server",
                TimeStamping,
                expiryDate: DateTimeOffset.UtcNow + timestampLifetime);

            _ = AnswerRequestsAsync();
        }

        // A test fixture may have only one public constructor.
        public static CertificateAuthorityBroker CreateWithTimestampLifetime(TimeSpan timestampLifetime) =>
            new CertificateAuthorityBroker(timestampLifetime);

        public X509Certificate2 RootCertificate { get; }
        public int RequestCount { get; private set; }
        public Uri Address => new Uri(this.address);
        public Uri TimestampServer => new Uri(this.address + "timestamps");
        public DateTimeOffset TimestampExpiryDate => this.timestampCertificate.NotAfter;

        public X509Certificate2 IssueCertificate(string name) =>
            IssueCertificate(name, DigitalSignature);

        public X509Certificate2 IssueExpiredCertificate(string name) =>
            IssueCertificate(name, DigitalSignature, expiryDate: DateTimeOffset.UtcNow.AddDays(-1));

        public X509Certificate2 IssueCertificate(string name, TimeSpan lifetime) =>
            IssueCertificate(name, DigitalSignature, expiryDate: DateTimeOffset.UtcNow + lifetime);

        public X509Certificate2 IssueEllipticCurveCertificate(string name)
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256);

            using X509Certificate2 certificate =
                IssueCertificate(request, DigitalSignature, expiryDate: null);

            return certificate.CopyWithPrivateKey(key);
        }

        public X509Certificate2 IssueRevokedCertificate(string name)
        {
            X509Certificate2 certificate = IssueCertificate(name);
            this.revokedSerialNumbers.Add(certificate.SerialNumberBytes.ToArray());

            return certificate;
        }

        public void Dispose()
        {
            this.httpListener.Close();
            this.timestampCertificate.Dispose();
            this.RootCertificate.Dispose();
        }

        private static X509Certificate2 CreateRootCertificate()
        {
            using var key = RSA.Create(keySizeInBits: 2048);
            CertificateRequest request = CreateRequest($"Test Root {Guid.NewGuid():N}", key);

            request.CertificateExtensions.Add(
                new X509BasicConstraintsExtension(
                    certificateAuthority: true,
                    hasPathLengthConstraint: false,
                    pathLengthConstraint: 0,
                    critical: true));

            request.CertificateExtensions.Add(
                new X509KeyUsageExtension(
                    X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign,
                    critical: true));

            return request.CreateSelfSigned(
                notBefore: DateTimeOffset.UtcNow.AddDays(-30),
                notAfter: DateTimeOffset.UtcNow.AddDays(30));
        }

        private X509Certificate2 IssueCertificate(
            string name,
            string purpose,
            DateTimeOffset? expiryDate = null)
        {
            using var key = RSA.Create(keySizeInBits: 2048);

            using X509Certificate2 certificate =
                IssueCertificate(CreateRequest(name, key), purpose, expiryDate);

            return certificate.CopyWithPrivateKey(key);
        }

        private X509Certificate2 IssueCertificate(
            CertificateRequest request,
            string purpose,
            DateTimeOffset? expiryDate)
        {
            request.CertificateExtensions.Add(
                new X509KeyUsageExtension(
                    purpose == TimeStamping
                        ? X509KeyUsageFlags.DigitalSignature
                        : X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation,
                    critical: true));

            request.CertificateExtensions.Add(
                new X509EnhancedKeyUsageExtension(
                    [new Oid(purpose)],
                    critical: purpose == TimeStamping));

            request.CertificateExtensions.Add(
                X509AuthorityKeyIdentifierExtension.CreateFromCertificate(
                    this.RootCertificate,
                    includeKeyIdentifier: true,
                    includeIssuerAndSerial: false));

            request.CertificateExtensions.Add(
                CertificateRevocationListBuilder.BuildCrlDistributionPointExtension(
                    [this.address + "revoked.crl"]));

            return request.Create(
                this.RootCertificate.SubjectName,
                X509SignatureGenerator.CreateForRSA(
                    this.RootCertificate.GetRSAPrivateKey(),
                    RSASignaturePadding.Pkcs1),
                notBefore: DateTimeOffset.UtcNow.AddDays(-20),
                notAfter: expiryDate ?? DateTimeOffset.UtcNow.AddDays(20),
                serialNumber: RandomNumberGenerator.GetBytes(count: 8));
        }

        private static CertificateRequest CreateRequest(string name, RSA key)
        {
            var request = new CertificateRequest(
                $"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            request.CertificateExtensions.Add(
                new X509SubjectKeyIdentifierExtension(request.PublicKey, critical: false));

            return request;
        }

        private async Task AnswerRequestsAsync()
        {
            while (this.httpListener.IsListening)
            {
                try
                {
                    HttpListenerContext context = await this.httpListener.GetContextAsync();
                    RequestCount++;

                    byte[] answer = context.Request.HttpMethod == HttpMethod.Post.Method
                        ? await CreateTimestampAsync(context.Request.InputStream)
                        : CreateRevocationList();

                    context.Response.ContentType = context.Request.HttpMethod == HttpMethod.Post.Method
                        ? "application/timestamp-reply"
                        : "application/pkix-crl";

                    await context.Response.OutputStream.WriteAsync(answer);
                    context.Response.Close();
                }
                catch (Exception) when (this.httpListener.IsListening is false)
                {
                    return;
                }
            }
        }

        private byte[] CreateRevocationList()
        {
            var revocationListBuilder = new CertificateRevocationListBuilder();

            foreach (byte[] revokedSerialNumber in this.revokedSerialNumbers)
            {
                revocationListBuilder.AddEntry(
                    revokedSerialNumber,
                    revocationTime: DateTimeOffset.UtcNow.AddDays(-1));
            }

            return revocationListBuilder.Build(
                this.RootCertificate,
                crlNumber: BigInteger.One,
                nextUpdate: DateTimeOffset.UtcNow.AddDays(7),
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1,
                thisUpdate: DateTimeOffset.UtcNow.AddMinutes(-5));
        }

        private async Task<byte[]> CreateTimestampAsync(Stream requestContent)
        {
            using var requestBytes = new MemoryStream();
            await requestContent.CopyToAsync(requestBytes);

            Rfc3161TimestampRequest.TryDecode(
                requestBytes.ToArray(), out Rfc3161TimestampRequest request, out _);

            var signedTimestamp = new SignedCms(
                new ContentInfo(new Oid(TimestampInfo), CreateTimestampInfo(request)));

            var signer = new CmsSigner(this.timestampCertificate)
            {
                DigestAlgorithm = new Oid("2.16.840.1.101.3.4.2.1"),
                IncludeOption = X509IncludeOption.EndCertOnly
            };

            signer.SignedAttributes.Add(
                new AsnEncodedData(SigningCertificateAttribute, CreateSigningCertificateAttribute()));

            signedTimestamp.ComputeSignature(signer);
            var writer = new AsnWriter(AsnEncodingRules.DER);

            using (writer.PushSequence())
            {
                using (writer.PushSequence())
                {
                    writer.WriteInteger(0);
                }

                writer.WriteEncodedValue(signedTimestamp.Encode());
            }

            return writer.Encode();
        }

        private static byte[] CreateTimestampInfo(Rfc3161TimestampRequest request)
        {
            var writer = new AsnWriter(AsnEncodingRules.DER);

            using (writer.PushSequence())
            {
                writer.WriteInteger(1);
                writer.WriteObjectIdentifier(TimestampPolicy);

                using (writer.PushSequence())
                {
                    using (writer.PushSequence())
                    {
                        writer.WriteObjectIdentifier(request.HashAlgorithmId.Value);
                        writer.WriteNull();
                    }

                    writer.WriteOctetString(request.GetMessageHash().Span);
                }

                writer.WriteInteger(RandomNumberGenerator.GetInt32(1, int.MaxValue));
                writer.WriteGeneralizedTime(DateTimeOffset.UtcNow, omitFractionalSeconds: true);

                if (request.GetNonce() is { } nonce)
                {
                    writer.WriteInteger(nonce.Span);
                }
            }

            return writer.Encode();
        }

        private byte[] CreateSigningCertificateAttribute()
        {
            var writer = new AsnWriter(AsnEncodingRules.DER);

            using (writer.PushSequence())
            using (writer.PushSequence())
            using (writer.PushSequence())
            {
                writer.WriteOctetString(SHA256.HashData(this.timestampCertificate.RawData));
            }

            return writer.Encode();
        }

        // Another program can take a free port before the listener does, so a taken port means trying again.
        private static (HttpListener, string) StartListener()
        {
            for (int attempt = 1; ; attempt++)
            {
                string address = $"http://127.0.0.1:{GetFreePort()}/";
                var httpListener = new HttpListener();
                httpListener.Prefixes.Add(address);

                try
                {
                    httpListener.Start();

                    return (httpListener, address);
                }
                catch (HttpListenerException) when (attempt < 10)
                {
                    httpListener.Close();
                }
            }
        }

        private static int GetFreePort()
        {
            using var listener = new TcpListener(IPAddress.Loopback, port: 0);
            listener.Start();

            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }
    }
}
