// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.DocuSeal.Models.Accounts;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    /// <summary>
    /// Answers like DocuSeal does, following https://www.docuseal.com/docs/api. It is not the real service.
    /// </summary>
    public sealed class DocuSealServerBroker : IDisposable
    {
        private readonly HttpListener httpListener;
        private readonly string address;
        private readonly Dictionary<long, JsonObject> submissions = [];
        private readonly Dictionary<long, byte[]> files = [];
        private readonly Dictionary<long, string> documents = [];
        private readonly object gate = new object();
        private long lastSubmissionId = 100;

        public DocuSealServerBroker()
        {
            (this.httpListener, this.address) = StartListener();
            _ = AnswerRequestsAsync();
        }

        public DocuSealAccount Account => new DocuSealAccount
        {
            ApiKey = "test-key",
            ApiAddress = this.address + "api",
            WebhookSecret = "whsec_test"
        };

        public JsonObject LastSubmissionRequest { get; private set; }
        public bool WasKeySentWithDownload { get; private set; }

        /// <summary>When set, the next request gets this answer instead.</summary>
        public (HttpStatusCode StatusCode, string Body)? NextFailure { get; set; }

        public int CountSubmissions(Guid signingSessionId)
        {
            lock (this.gate)
            {
                return this.submissions.Values.Count(submission =>
                    submission["submitters"].AsArray().Any(submitter =>
                        ((string)submitter["external_id"]).Contains(signingSessionId.ToString())));
            }
        }

        public string FindReference(Guid signingSessionId)
        {
            lock (this.gate)
            {
                return this.submissions.Single(submission =>
                    submission.Value["submitters"].AsArray().Any(submitter =>
                        ((string)submitter["external_id"]).Contains(signingSessionId.ToString())))
                            .Key.ToString();
            }
        }

        public string RetrieveArchiveDate(string reference) =>
            (string)this.submissions[long.Parse(reference)]["archived_at"];

        public void SetStatus(string reference, string status)
        {
            lock (this.gate)
            {
                this.submissions[long.Parse(reference)]["status"] = status;
            }
        }

        public void SetDocuments(string reference, string documents) =>
            this.documents[long.Parse(reference)] = documents;

        public void SignAs(string reference, Guid participantId) =>
            Answer(reference, participantId, "completed_at");

        public void DeclineAs(string reference, Guid participantId) =>
            Answer(reference, participantId, "declined_at");

        public SigningWebhook CreateFormWebhook(string reference, Guid participantId)
        {
            lock (this.gate)
            {
                JsonNode submitter = FindSubmitter(reference, participantId);

                return SignWebhook(new JsonObject
                {
                    ["event_type"] = "form.completed",
                    ["timestamp"] = FormatNow(),
                    ["data"] = submitter.DeepClone()
                }.ToJsonString());
            }
        }

        public SigningWebhook CreateSubmissionWebhook(string reference)
        {
            lock (this.gate)
            {
                return SignWebhook(new JsonObject
                {
                    ["event_type"] = "submission.completed",
                    ["timestamp"] = FormatNow(),
                    ["data"] = this.submissions[long.Parse(reference)].DeepClone()
                }.ToJsonString());
            }
        }

        public SigningWebhook SignWebhook(string body, DateTimeOffset? sentDate = null)
        {
            string timestamp = (sentDate ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds().ToString();

            byte[] hash = HMACSHA256.HashData(
                key: Encoding.UTF8.GetBytes(Account.WebhookSecret),
                source: Encoding.UTF8.GetBytes($"{timestamp}.{body}"));

            return new SigningWebhook
            {
                Body = body,
                Headers = new Dictionary<string, string>
                {
                    ["x-docuseal-signature"] = $"{timestamp}.{Convert.ToHexStringLower(hash)}"
                }
            };
        }

        public void Dispose() =>
            this.httpListener.Close();

        private void Answer(string reference, Guid participantId, string dateProperty)
        {
            lock (this.gate)
            {
                FindSubmitter(reference, participantId)[dateProperty] = FormatNow();
                JsonObject submission = this.submissions[long.Parse(reference)];

                if (dateProperty == "declined_at")
                {
                    submission["status"] = "declined";
                }
                else if (submission["submitters"].AsArray().All(submitter => submitter["completed_at"] is not null))
                {
                    submission["status"] = "completed";
                }
            }
        }

        public void SetSlug(string reference, Guid participantId, string slug) =>
            FindSubmitter(reference, participantId)["slug"] = slug;

        private JsonNode FindSubmitter(string reference, Guid participantId)
        {
            return this.submissions[long.Parse(reference)]["submitters"].AsArray()
                .Single(submitter => ((string)submitter["external_id"]).EndsWith(participantId.ToString()));
        }

        private async Task AnswerRequestsAsync()
        {
            while (this.httpListener.IsListening)
            {
                try
                {
                    HttpListenerContext context = await this.httpListener.GetContextAsync();
                    await AnswerRequestAsync(context);
                }
                catch (Exception) when (this.httpListener.IsListening is false)
                {
                    return;
                }
                catch (HttpListenerException)
                {
                    // The caller hung up. The next request still gets an answer.
                }
            }
        }

        private async Task AnswerRequestAsync(HttpListenerContext context)
        {
            using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
            string body = await reader.ReadToEndAsync();
            (HttpStatusCode statusCode, byte[] answer) = CreateAnswer(context.Request, body);
            context.Response.StatusCode = (int)statusCode;
            await context.Response.OutputStream.WriteAsync(answer);
            context.Response.Close();
        }

        private (HttpStatusCode, byte[]) CreateAnswer(HttpListenerRequest request, string body)
        {
            lock (this.gate)
            {
                string[] path = request.Url.AbsolutePath.Trim('/').Split('/');
                string key = request.Headers["X-Auth-Token"];

                if (path[0] == "file")
                {
                    this.WasKeySentWithDownload = key is not null;

                    return (HttpStatusCode.OK, this.files[long.Parse(path[1])]);
                }

                if (this.NextFailure is { } failure)
                {
                    this.NextFailure = null;

                    return (failure.StatusCode, Encoding.UTF8.GetBytes(failure.Body));
                }

                if (key != Account.ApiKey)
                {
                    return (HttpStatusCode.Unauthorized, Encoding.UTF8.GetBytes("""{"error":"Not authenticated"}"""));
                }

                JsonObject answer = (request.HttpMethod, path) switch
                {
                    ("POST", ["api", "submissions", "pdf"]) => CreateSubmission(body),
                    ("GET", ["api", "submitters"]) => FindSubmitters(request.QueryString["external_id"]),
                    ("GET", ["api", "submissions", string id]) => FindSubmission(id),
                    ("DELETE", ["api", "submissions", string id]) => ArchiveSubmission(id),
                    ("GET", ["api", "submissions", string id, "documents"]) => FindDocuments(id),
                    _ => null
                };

                return answer is null
                    ? (HttpStatusCode.NotFound, Encoding.UTF8.GetBytes("""{"error":"Not found"}"""))
                    : (HttpStatusCode.OK, Encoding.UTF8.GetBytes(answer.ToJsonString()));
            }
        }

        private JsonObject CreateSubmission(string body)
        {
            this.LastSubmissionRequest = JsonNode.Parse(body).AsObject();
            long submissionId = ++this.lastSubmissionId;
            var submitters = new JsonArray();

            foreach (JsonNode submitter in this.LastSubmissionRequest["submitters"].AsArray())
            {
                submitters.Add(new JsonObject
                {
                    ["id"] = submissionId * 100 + submitters.Count,
                    ["submission_id"] = submissionId,
                    ["email"] = (string)submitter["email"],
                    ["external_id"] = (string)submitter["external_id"],
                    ["slug"] = $"slug{submissionId}x{submitters.Count}",
                    ["completed_at"] = null,
                    ["declined_at"] = null
                });
            }

            var submission = new JsonObject
            {
                ["id"] = submissionId,
                ["name"] = (string)this.LastSubmissionRequest["name"],
                ["status"] = "pending",
                ["archived_at"] = null,
                ["submitters"] = submitters
            };

            this.files[submissionId] =
                Convert.FromBase64String((string)this.LastSubmissionRequest["documents"][0]["file"]);

            this.submissions[submissionId] = submission;

            return submission;
        }

        private JsonObject FindSubmitters(string externalId)
        {
            JsonNode[] submitters = this.submissions.Values
                .SelectMany(submission => submission["submitters"].AsArray())
                .Where(submitter => (string)submitter["external_id"] == externalId)
                .Select(submitter => submitter.DeepClone())
                .ToArray();

            return new JsonObject { ["data"] = new JsonArray(submitters) };
        }

        private JsonObject FindSubmission(string submissionId) =>
            this.submissions.GetValueOrDefault(long.Parse(submissionId));

        private JsonObject ArchiveSubmission(string submissionId)
        {
            JsonObject submission = FindSubmission(submissionId);

            if (submission is not null)
            {
                submission["archived_at"] = FormatNow();
            }

            return submission;
        }

        private JsonObject FindDocuments(string submissionId)
        {
            if (FindSubmission(submissionId) is null)
            {
                return null;
            }

            if (this.documents.TryGetValue(long.Parse(submissionId), out string documents))
            {
                return new JsonObject { ["documents"] = JsonNode.Parse(documents) };
            }

            return new JsonObject
            {
                ["id"] = long.Parse(submissionId),
                ["documents"] = new JsonArray(new JsonObject
                {
                    ["name"] = "document",
                    ["url"] = $"{this.address}file/{submissionId}"
                })
            };
        }

        private static string FormatNow() =>
            DateTimeOffset.UtcNow.ToString("O");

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
