// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Blazor.Services.Views.SavedSignatureViews;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SavedSignatureViews
{
    public partial class SavedSignatureViewServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock;
        private readonly Mock<IIdentifierBroker> identifierBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISavedSignatureViewService savedSignatureViewService;

        public SavedSignatureViewServiceTests()
        {
            this.signaryxBrokerMock = new Mock<ISignaryxBroker>();
            this.identifierBrokerMock = new Mock<IIdentifierBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.savedSignatureViewService = new SavedSignatureViewService(
                signaryxBroker: this.signaryxBrokerMock.Object,
                identifierBroker: this.identifierBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityClientValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityClientDependencyException(GetRandomString(), innerException),
                new SignatureIdentityClientServiceException(GetRandomString(), innerException)
            };
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static SavedSignatureView CreateSavedSignatureView()
        {
            return new SavedSignatureView
            {
                TenantId = Guid.NewGuid(),
                UserId = GetRandomString(),
                Name = GetRandomString(),
                Title = GetRandomString(),
                Image = Guid.NewGuid().ToByteArray()
            };
        }
    }
}
