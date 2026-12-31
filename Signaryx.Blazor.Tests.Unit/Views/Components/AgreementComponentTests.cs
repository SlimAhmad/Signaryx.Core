// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Blazor.Services.Views.AgreementViews;
using Signaryx.Blazor.Views.Components;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    public class AgreementComponentTests : ComponentTests
    {
        private readonly Mock<IAgreementViewService> agreementViewServiceMock = new Mock<IAgreementViewService>();
        private readonly Guid tenantId = Guid.NewGuid();
        private AgreementView sentAgreementView;

        public AgreementComponentTests() =>
            Services.AddSingleton(this.agreementViewServiceMock.Object);

        [Fact]
        public void ShouldStartWithOneEmptySignerAndNoDocument()
        {
            // given, when
            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>();

            // then
            component.FindAll(".signer").Should().ContainSingle();
            component.FindAll("[role=alert]").Should().BeEmpty();
            IsDisabled(component, "Send for signature").Should().BeTrue();
        }

        [Theory]
        [InlineData(null, 2)]
        [InlineData("", 2)]
        [InlineData("DocuSeal", 0)]
        public void ShouldOfferCodesOnlyIfSignaryxSigns(string providerName, int expectedCount)
        {
            // given, when
            IRenderedComponent<AgreementComponent> component = RenderComponent(providerName);

            // then
            component.FindAll(".signer").Should().HaveCount(2);
            component.FindAll("input[type=checkbox]").Should().HaveCount(expectedCount);
        }

        [Fact]
        public async Task ShouldAddAndRemoveSignersAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = RenderComponent();

            // when
            await FindButton(component, "Add signer").ClickAsync();
            int countAfterAdding = component.FindAll(".signer").Count;
            await FindButton(component, "Remove last").ClickAsync();
            await FindButton(component, "Remove last").ClickAsync();

            // then
            countAfterAdding.Should().Be(3);
            component.FindAll(".signer").Should().ContainSingle();
            IsDisabled(component, "Remove last").Should().BeTrue();
        }

        [Fact]
        public async Task ShouldPlaceSignatureInsidePageAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = RenderComponent();
            WaitForPages(component);

            // when
            await PickPointAsync(component, left: 1, top: 0);

            // then
            component.FindAll(".mark").Should().ContainSingle()
                .Which.GetAttribute("style").Should().StartWith("left:70%;top:0%;width:30%;height:6%;");
        }

        [Fact]
        public async Task ShouldMoveAndResizeSignatureAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = RenderComponent();
            WaitForPages(component);
            await PickPointAsync(component, left: 0.5, top: 0);
            await FindButton(component, "Place signature").ClickAsync();

            // when
            await ChangeMarkAsync(component, index: 0, left: 0.1, top: 0.2, width: 0.4, height: 0.1);

            // then
            component.FindAll(".mark").Should().ContainSingle()
                .Which.GetAttribute("style").Should().StartWith("left:10%;top:20%;width:40%;height:10%;");

            component.FindAll(".signer")[0].ClassList.Should().Contain("selected");
        }

        [Fact]
        public async Task ShouldKeepSizeIfSignatureIsPlacedAgainAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = RenderComponent();
            WaitForPages(component);
            await PickPointAsync(component, left: 0.5, top: 0);
            await ChangeMarkAsync(component, index: 0, left: 0.1, top: 0.2, width: 0.4, height: 0.1);

            // when
            await PickPointAsync(component, left: 1, top: 0);

            // then
            component.Find(".mark").GetAttribute("style")
                .Should().StartWith("left:60%;top:0%;width:40%;height:10%;");
        }

        [Fact]
        public async Task ShouldSendAgreementAsync()
        {
            // given
            var expectedAgreementView = new AgreementView();

            this.agreementViewServiceMock.Setup(service =>
                service.SendAgreementViewAsync(
                    It.Is<AgreementView>(agreement =>
                        agreement.TenantId == this.tenantId
                            && agreement.SenderId == "hr@acme.example"
                            && agreement.DocumentName == "Offer letter.pdf"
                            && agreement.ProviderName == "DocuSeal"
                            && agreement.DaysToSign == 7
                            && agreement.Signers.Last().Name == "New Name"),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedAgreementView);

            IRenderedComponent<AgreementComponent> component = RenderComponent(providerName: "DocuSeal");
            WaitForPages(component);

            // when
            await component.FindAll("input[type=text]")[2].InputAsync("New Name");
            await FindButton(component, "Send for signature").ClickAsync();

            // then
            this.sentAgreementView.Should().BeSameAs(expectedAgreementView);
        }

        [Fact]
        public void ShouldNotSendDocumentThatCannotBeShown()
        {
            // given, when
            IRenderedComponent<AgreementComponent> component = RenderComponent(content: [1, 2, 3]);
            WaitForUnreadableDocument(component);

            // then
            IsDisabled(component, "Send for signature").Should().BeTrue();
        }

        [Fact]
        public void ShouldUseChosenDocument()
        {
            // given
            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>();
            InputFileContent file = InputFileContent.CreateFromBinary(ReadSamplePdf(), "Contract.pdf");

            // when
            component.FindComponent<InputFile>().UploadFiles(file);
            WaitForPages(component);

            // then
            component.Find(".name").TextContent.Should().Be("Contract.pdf");
            IsDisabled(component, "Send for signature").Should().BeFalse();
        }

        [Fact]
        public void ShouldRefuseDocumentThatIsTooLarge()
        {
            // given
            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>(parameters => parameters
                .Add(agreement => agreement.MaximumDocumentSize, 2));

            InputFileContent file = InputFileContent.CreateFromBinary([1, 2, 3], "Contract.pdf");

            // when
            component.FindComponent<InputFile>().UploadFiles(file);

            // then
            component.WaitForAssertion(() =>
                component.Find("[role=alert]").TextContent.Should().Contain("Contract.pdf is too large."));
        }

        [Fact]
        public async Task ShouldRenderErrorsIfAgreementIsRefusedAsync()
        {
            // given
            this.agreementViewServiceMock.Setup(service =>
                service.SendAgreementViewAsync(It.IsAny<AgreementView>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("Signer 1 email", "Required"));

            IRenderedComponent<AgreementComponent> component = RenderComponent();
            WaitForPages(component);

            // when
            await FindButton(component, "Send for signature").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Signer 1 email: Required");
            IsDisabled(component, "Send for signature").Should().BeFalse();
            this.sentAgreementView.Should().BeNull();
        }

        private IRenderedComponent<AgreementComponent> RenderComponent(
            string providerName = null,
            byte[] content = null)
        {
            SignerView[] signers =
            [
                new SignerView
                {
                    Name = "Ada Obi",
                    Email = "ada@acme.example",
                    SigningOrder = 1
                },
                new SignerView
                {
                    Name = "Tunde Bello",
                    Email = "tunde@mail.example",
                    SigningOrder = 2,
                    RequiresCode = true
                }
            ];

            return Render<AgreementComponent>(parameters => parameters
                .Add(component => component.TenantId, this.tenantId)
                .Add(component => component.SenderId, "hr@acme.example")
                .Add(component => component.DocumentName, "Offer letter.pdf")
                .Add(component => component.Content, content ?? ReadSamplePdf())
                .Add(component => component.Signers, signers)
                .Add(component => component.ProviderName, providerName)
                .Add(component => component.OnSent, agreementView => this.sentAgreementView = agreementView));
        }
    }
}
