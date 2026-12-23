// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Linq.Expressions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Services.Foundations.ProviderRequests;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IProviderRequestService providerRequestService;

        public ProviderRequestServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.providerRequestService = new ProviderRequestService(
                storageBroker: this.storageBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static DbException CreateDbException() =>
            new Mock<DbException>(GetRandomString()) { CallBase = true }.Object;

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static string GetRandomStringWithLengthOf(int length) =>
            new MnemonicString(wordCount: 1, wordMinLength: length, wordMaxLength: length).GetValue();



        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static ProviderRequest CreateRandomProviderRequest(DateTimeOffset createdDate) =>
            CreateProviderRequestFiller(createdDate).Create();

        private static Filler<ProviderRequest> CreateProviderRequestFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<ProviderRequest>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnProperty(providerRequest => providerRequest.Reference).IgnoreIt();

            return filler;
        }

        private static ProviderRequest CreateRandomModifiedProviderRequest(DateTimeOffset modifiedDate)
        {
            ProviderRequest providerRequest = CreateRandomProviderRequest(modifiedDate.AddDays(-1));
            providerRequest.Reference = "42";
            providerRequest.UpdatedDate = modifiedDate;

            return providerRequest;
        }

        private static ProviderRequest CreateStorageProviderRequest(ProviderRequest modifiedProviderRequest)
        {
            ProviderRequest storageProviderRequest = modifiedProviderRequest.DeepClone();
            storageProviderRequest.Reference = null;
            storageProviderRequest.UpdatedDate = storageProviderRequest.CreatedDate;

            return storageProviderRequest;
        }
    }
}
