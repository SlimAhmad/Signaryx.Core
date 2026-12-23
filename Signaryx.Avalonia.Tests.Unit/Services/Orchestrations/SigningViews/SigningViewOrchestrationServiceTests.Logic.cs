// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;
using Signaryx.Avalonia.Models.Views.SigningViews;

namespace Signaryx.Avalonia.Tests.Unit.Services.Orchestrations.SigningViews
{
    public partial class SigningViewOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningViewAsync()
        {
            // given
            Signing signing = CreateRandomSigning();
            signing.RequiresCode = true;
            signing.ConfirmedDate = DateTimeOffset.UtcNow;

            var expectedSigningView = new SigningView
            {
                DocumentName = signing.DocumentName,
                SignerName = signing.SignerName,
                ExpirationDate = signing.ExpirationDate,
                RequiresCode = true,
                HasDocument = true,
                State = SigningViewState.Signing,

                Fields =
                [
                    new SigningFieldView { PageNumber = 2, Left = 0.1, Top = 0.2, Width = 0.3, Height = 0.4 }
                ]
            };

            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningAsync(TestToken))
                    .ReturnsAsync(signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.RetrieveSigningViewAsync(TestToken);

            // then
            actualSigningView.Should().BeEquivalentTo(expectedSigningView);

            this.signingServiceMock.Verify(service =>
                service.RetrieveSigningAsync(TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningViewIfApiSendsNoFieldsAsync()
        {
            // given
            Signing signing = CreateRandomSigning();
            signing.Fields = null;

            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningAsync(TestToken))
                    .ReturnsAsync(signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.RetrieveSigningViewAsync(TestToken);

            // then
            actualSigningView.Fields.Should().BeEmpty();
        }

        public static TheoryData<object, SigningViewState> States() => new TheoryData<object, SigningViewState>
        {
            { new Signing { Status = SigningStatus.Created }, SigningViewState.Waiting },
            { new Signing { Status = SigningStatus.InProgress }, SigningViewState.Waiting },
            { new Signing { Status = SigningStatus.InProgress, IsTurn = true }, SigningViewState.Signing },
            {
                new Signing { Status = SigningStatus.InProgress, IsTurn = true, RequiresCode = true },
                SigningViewState.ConfirmingCode
            },
            {
                new Signing { Status = SigningStatus.InProgress, ProviderName = "DocuSeal" },
                SigningViewState.SigningWithProvider
            },
            {
                new Signing
                {
                    Status = SigningStatus.InProgress,
                    ProviderName = "DocuSeal",
                    SignerStatus = SignerStatus.Signed
                },
                SigningViewState.Signed
            },
            {
                new Signing { Status = SigningStatus.InProgress, SignerStatus = SignerStatus.Declined },
                SigningViewState.Declined
            },
            {
                new Signing { Status = SigningStatus.Completed, SignerStatus = SignerStatus.Signed },
                SigningViewState.Completed
            },
            { new Signing { Status = SigningStatus.Declined }, SigningViewState.Declined },
            { new Signing { Status = SigningStatus.Expired }, SigningViewState.Expired },
            { new Signing { Status = SigningStatus.Cancelled }, SigningViewState.Cancelled }
        };

        [Theory]
        [MemberData(nameof(States), DisableDiscoveryEnumeration = true)]
        public async Task ShouldFindWhatTheSignerCanDoAsync(object signing, SigningViewState expectedState)
        {
            // given
            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningAsync(TestToken))
                    .ReturnsAsync((Signing)signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.RetrieveSigningViewAsync(TestToken);

            // then
            actualSigningView.State.Should().Be(expectedState);
        }

        [Theory]
        [InlineData(SigningStatus.Created, false)]
        [InlineData(SigningStatus.InProgress, true)]
        [InlineData(SigningStatus.Completed, true)]
        [InlineData(SigningStatus.Declined, false)]
        [InlineData(SigningStatus.Expired, false)]
        [InlineData(SigningStatus.Cancelled, false)]
        public async Task ShouldSayWhetherTheDocumentCanBeReadAsync(object status, bool expectedAnswer)
        {
            // given
            Signing signing = CreateRandomSigning();
            signing.Status = (SigningStatus)status;

            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningAsync(TestToken))
                    .ReturnsAsync(signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.RetrieveSigningViewAsync(TestToken);

            // then
            actualSigningView.HasDocument.Should().Be(expectedAnswer);
        }

        [Fact]
        public async Task ShouldRetrieveDocumentPagesAsync()
        {
            // given
            byte[] document = Guid.NewGuid().ToByteArray();
            var expectedPages = new List<DocumentPage>();

            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningDocumentAsync(TestToken))
                    .ReturnsAsync(document);

            this.documentPageServiceMock.Setup(service =>
                service.RetrieveDocumentPagesAsync(document, TestToken))
                    .ReturnsAsync(expectedPages);

            // when
            List<DocumentPage> actualPages =
                await this.signingViewOrchestrationService.RetrieveDocumentPagesAsync(TestToken);

            // then
            actualPages.Should().BeSameAs(expectedPages);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            var expectedAddress = new Uri("https://example.com/s/some-page");

            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningPageAsync(TestToken))
                    .ReturnsAsync(expectedAddress);

            // when
            Uri actualAddress =
                await this.signingViewOrchestrationService.RetrieveSigningPageAsync(TestToken);

            // then
            actualAddress.Should().BeSameAs(expectedAddress);
        }

        [Fact]
        public async Task ShouldAddSigningCodeAsync()
        {
            // given
            DateTimeOffset expectedDate = DateTimeOffset.UtcNow;

            this.signingServiceMock.Setup(service =>
                service.AddSigningCodeAsync(TestToken))
                    .ReturnsAsync(expectedDate);

            // when
            DateTimeOffset actualDate =
                await this.signingViewOrchestrationService.AddSigningCodeAsync(TestToken);

            // then
            actualDate.Should().Be(expectedDate);
        }

        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            string code = CreateRandomString();
            Signing signing = CreateRandomSigning();
            signing.SignerStatus = SignerStatus.Signed;

            this.signingServiceMock.Setup(service =>
                service.ConfirmSigningCodeAsync(code, TestToken))
                    .ReturnsAsync(signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.ConfirmSigningCodeAsync(code, TestToken);

            // then
            actualSigningView.DocumentName.Should().Be(signing.DocumentName);
            actualSigningView.State.Should().Be(SigningViewState.Signed);

            this.signingServiceMock.Verify(service =>
                service.ConfirmSigningCodeAsync(code, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            byte[] image = Guid.NewGuid().ToByteArray();
            Signing signing = CreateRandomSigning();
            signing.SignerStatus = SignerStatus.Signed;

            this.signingServiceMock.Setup(service =>
                service.SignDocumentAsync(image, TestToken))
                    .ReturnsAsync(signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.SignDocumentAsync(image, TestToken);

            // then
            actualSigningView.DocumentName.Should().Be(signing.DocumentName);
            actualSigningView.State.Should().Be(SigningViewState.Signed);

            this.signingServiceMock.Verify(service =>
                service.SignDocumentAsync(image, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDeclineDocumentAsync()
        {
            // given
            string reason = CreateRandomString();
            Signing signing = CreateRandomSigning();
            signing.SignerStatus = SignerStatus.Signed;

            this.signingServiceMock.Setup(service =>
                service.DeclineDocumentAsync(reason, TestToken))
                    .ReturnsAsync(signing);

            // when
            SigningView actualSigningView =
                await this.signingViewOrchestrationService.DeclineDocumentAsync(reason, TestToken);

            // then
            actualSigningView.DocumentName.Should().Be(signing.DocumentName);
            actualSigningView.State.Should().Be(SigningViewState.Signed);

            this.signingServiceMock.Verify(service =>
                service.DeclineDocumentAsync(reason, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
