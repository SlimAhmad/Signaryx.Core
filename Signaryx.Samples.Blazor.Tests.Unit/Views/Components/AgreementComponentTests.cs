// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Services.Views.AgreementViews;
using Signaryx.Samples.Blazor.Views.Components;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    public class AgreementComponentTests : ComponentTests
    {
        private readonly Mock<IAgreementViewService> agreementViewServiceMock = new Mock<IAgreementViewService>();

        public AgreementComponentTests() =>
            Services.AddSingleton(this.agreementViewServiceMock.Object);

        [Fact]
        public void ShouldRenderSigners()
        {
            // given, when
            IRenderedComponent<AgreementComponent> component = RenderComponent(providerName: null);

            // then
            component.FindAll(".signer").Should().HaveCount(2);
            component.FindAll("input[type=checkbox]").Should().HaveCount(2);
            component.FindAll("[role=alert]").Should().BeEmpty();
        }

        [Fact]
        public void ShouldNotOfferCodesIfProviderSigns()
        {
            // given, when
            IRenderedComponent<AgreementComponent> component = RenderComponent(providerName: "DocuSeal");

            // then
            component.FindAll("input[type=checkbox]").Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldAddAndRemoveSignersAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = RenderComponent(providerName: null);

            // when
            await FindButton(component, "Add signer").ClickAsync();
            int countAfterAdding = component.FindAll(".signer").Count;
            await FindButton(component, "Remove last").ClickAsync();
            await FindButton(component, "Remove last").ClickAsync();

            // then
            countAfterAdding.Should().Be(3);
            component.FindAll(".signer").Should().ContainSingle();
            FindButton(component, "Remove last").HasAttribute("disabled").Should().BeTrue();
        }

        [Fact]
        public async Task ShouldPlaceSignatureInsidePageAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>(parameters => parameters
                .Add(agreement => agreement.DocumentName, "Offer letter.pdf")
                .Add(agreement => agreement.Content, ReadSamplePdf()));

            // when
            await component.Find(".page").ClickAsync(new MouseEventArgs { OffsetX = 616, OffsetY = 0 });

            // then
            component.FindAll(".mark").Should().ContainSingle()
                .Which.GetAttribute("style").Should().StartWith("left:70%;top:0%;width:30%;height:6%;");
        }

        [Fact]
        public async Task ShouldMoveAndResizeSignatureAsync()
        {
            // given
            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>(parameters => parameters
                .Add(agreement => agreement.DocumentName, "Offer letter.pdf")
                .Add(agreement => agreement.Content, ReadSamplePdf()));

            await component.Find(".page").ClickAsync(new MouseEventArgs { OffsetX = 308, OffsetY = 0 });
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
            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>(parameters => parameters
                .Add(agreement => agreement.DocumentName, "Offer letter.pdf")
                .Add(agreement => agreement.Content, ReadSamplePdf()));

            await component.Find(".page").ClickAsync(new MouseEventArgs { OffsetX = 308, OffsetY = 0 });
            await ChangeMarkAsync(component, index: 0, left: 0.1, top: 0.2, width: 0.4, height: 0.1);

            // when
            await component.Find(".page").ClickAsync(new MouseEventArgs { OffsetX = 616, OffsetY = 0 });

            // then
            component.Find(".mark").GetAttribute("style")
                .Should().StartWith("left:60%;top:0%;width:40%;height:10%;");
        }

        [Fact]
        public async Task ShouldSendAgreementAsync()
        {
            // given
            AgreementView sentAgreementView = null;
            AgreementView expectedAgreementView = CreateAgreementView();

            this.agreementViewServiceMock.Setup(service =>
                service.SendAgreementViewAsync(
                    It.Is<AgreementView>(agreement =>
                        agreement.ProviderName == "DocuSeal"
                            && agreement.Signers.Last().Name == "New Name"),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedAgreementView);

            IRenderedComponent<AgreementComponent> component = Render<AgreementComponent>(parameters => parameters
                .Add(agreement => agreement.DocumentName, "Offer letter.pdf")
                .Add(agreement => agreement.ProviderName, "DocuSeal")
                .Add(agreement => agreement.OnSent, agreementView => sentAgreementView = agreementView));

            // when
            await component.FindAll("input[type=text]")[2].InputAsync("New Name");
            await FindButton(component, "Send for signature").ClickAsync();

            // then
            sentAgreementView.Should().BeSameAs(expectedAgreementView);
        }

        [Fact]
        public async Task ShouldRenderErrorsIfAgreementIsRefusedAsync()
        {
            // given
            this.agreementViewServiceMock.Setup(service =>
                service.SendAgreementViewAsync(It.IsAny<AgreementView>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("Signer 1 email", "Required"));

            IRenderedComponent<AgreementComponent> component = RenderComponent(providerName: null);

            // when
            await FindButton(component, "Send for signature").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Signer 1 email: Required");
            FindButton(component, "Send for signature").HasAttribute("disabled").Should().BeFalse();
        }

        private IRenderedComponent<AgreementComponent> RenderComponent(string providerName)
        {
            return Render<AgreementComponent>(parameters => parameters
                .Add(component => component.DocumentName, "Offer letter.pdf")
                .Add(component => component.ProviderName, providerName));
        }
    }
}
