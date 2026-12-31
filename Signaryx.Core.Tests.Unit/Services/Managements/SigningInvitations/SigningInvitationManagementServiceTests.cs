// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Signaryx.Core.Services.Coordinations.SigningRequests;
using Signaryx.Core.Services.Managements.SigningInvitations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.SigningInvitations
{
    public partial class SigningInvitationManagementServiceTests
    {
        private readonly Mock<ISigningRequestCoordinationService> signingRequestCoordinationServiceMock;
        private readonly Mock<IProviderSigningCoordinationService> providerSigningCoordinationServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningInvitationManagementService signingInvitationManagementService;

        public SigningInvitationManagementServiceTests()
        {
            this.signingRequestCoordinationServiceMock =
                new Mock<ISigningRequestCoordinationService>(MockBehavior.Strict);

            this.providerSigningCoordinationServiceMock =
                new Mock<IProviderSigningCoordinationService>(MockBehavior.Strict);

            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>(MockBehavior.Strict);
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingInvitationManagementService = new SigningInvitationManagementService(
                signingRequestCoordinationService: this.signingRequestCoordinationServiceMock.Object,
                providerSigningCoordinationService: this.providerSigningCoordinationServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static T CreateRandom<T>() where T : class
        {
            var filler = new Filler<T>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().Use(GetRandomDateTimeOffset());

            return filler.Create();
        }

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => new CompareLogic().Compare(expected, actual).AreEqual;

        private static SigningInvitation CreateRandomSigningInvitation(string providerName = null)
        {
            return new SigningInvitation
            {
                TenantId = Guid.NewGuid(),
                DocumentName = GetRandomString(),
                Content = new MemoryStream(),
                SentBy = GetRandomString(),
                ExpirationDate = GetRandomDateTimeOffset(),
                ProviderName = providerName,
                Signers = [CreateRandom<InvitedSigner>(), CreateRandom<InvitedSigner>()]
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningRequestCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningRequestCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationServiceException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
