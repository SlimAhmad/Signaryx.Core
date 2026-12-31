// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SavedSignatureViews
{
    public partial class SavedSignatureViewServiceTests
    {
        [Fact]
        public async Task ShouldAddSavedSignatureViewAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SavedSignatureView inputSavedSignatureView = CreateSavedSignatureView();
            DateTimeOffset now = DateTimeOffset.UtcNow;

            var expectedSignatureIdentity = new SignatureIdentity
            {
                Id = Guid.NewGuid(),
                TenantId = inputSavedSignatureView.TenantId,
                UserId = inputSavedSignatureView.UserId,
                Name = inputSavedSignatureView.Name,
                Title = inputSavedSignatureView.Title,
                Image = inputSavedSignatureView.Image,
                EffectiveDate = now,
                CreatedDate = now
            };

            SignatureIdentity actualSignatureIdentity = null;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(now);

            this.identifierBrokerMock.Setup(broker =>
                broker.GetIdentifierAsync(cancellationToken))
                    .ReturnsAsync(expectedSignatureIdentity.Id);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddSignatureIdentityAsync(It.IsAny<SignatureIdentity>(), cancellationToken))
                    .Callback((SignatureIdentity signatureIdentity, CancellationToken _) =>
                        actualSignatureIdentity = signatureIdentity)
                            .ReturnsAsync(expectedSignatureIdentity);

            // when
            SavedSignatureView actualSavedSignatureView =
                await this.savedSignatureViewService.AddSavedSignatureViewAsync(
                    inputSavedSignatureView, cancellationToken);

            // then
            actualSavedSignatureView.Id.Should().Be(expectedSignatureIdentity.Id);
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity);

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddSignatureIdentityAsync(It.IsAny<SignatureIdentity>(), cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
