// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Services.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Views.Components;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    public class ApprovalComponentTests : ComponentTests
    {
        private readonly Mock<IApprovalViewService> approvalViewServiceMock = new Mock<IApprovalViewService>();

        public ApprovalComponentTests()
        {
            Services.AddSingleton(this.approvalViewServiceMock.Object);
            var streamReferenceMock = new Mock<IJSStreamReference>();

            streamReferenceMock.Setup(streamReference =>
                streamReference.OpenReadStreamAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(() => new MemoryStream([1, 2, 3]));

            BunitJSModuleInterop module =
                JSInterop.SetupModule("./Views/Bases/SignatureCanvasBase.razor.js");

            module.Setup<bool>("hasInk", _ => true).SetResult(true);
            module.Setup<IJSStreamReference>("read", _ => true).SetResult(streamReferenceMock.Object);
        }

        [Fact]
        public async Task ShouldApproveDocumentWithDrawnSignatureAsync()
        {
            // given
            ApprovalView sentApprovalView = null;

            this.approvalViewServiceMock.Setup(service =>
                service.ApproveDocumentAsync(It.IsAny<ApprovalView>(), It.IsAny<CancellationToken>()))
                    .Callback((ApprovalView approvalView, CancellationToken _) => sentApprovalView = approvalView)
                        .ReturnsAsync(new ApprovedDocumentView { Version = 2 });

            IRenderedComponent<ApprovalComponent> component = RenderComponent();

            // when
            await FindButton(component, "Approve document").ClickAsync();

            // then
            sentApprovalView.SignatureImage.Should().Equal(1, 2, 3);
            component.Markup.Should().Contain("Approved by Ngozi Eze").And.Contain("version 2");
        }

        [Fact]
        public async Task ShouldRenderErrorsIfApprovalIsRefusedAsync()
        {
            // given
            this.approvalViewServiceMock.Setup(service =>
                service.ApproveDocumentAsync(It.IsAny<ApprovalView>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("PageNumber", "Click the page"));

            IRenderedComponent<ApprovalComponent> component = RenderComponent();

            // when
            await FindButton(component, "Approve document").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("PageNumber: Click the page");
        }

        [Fact]
        public async Task ShouldMoveAndResizeSignatureAsync()
        {
            // given
            IRenderedComponent<ApprovalComponent> component = Render<ApprovalComponent>(parameters => parameters
                .Add(approval => approval.DocumentName, "Offer letter.pdf")
                .Add(approval => approval.Content, ReadSamplePdf()));

            await component.Find(".page").ClickAsync(new MouseEventArgs { OffsetX = 308, OffsetY = 0 });

            // when
            await ChangeMarkAsync(component, index: 0, left: 0.1, top: 0.2, width: 0.4, height: 0.1);

            // then
            component.Find(".mark").GetAttribute("style")
                .Should().StartWith("left:10%;top:20%;width:40%;height:10%;");
        }

        private IRenderedComponent<ApprovalComponent> RenderComponent()
        {
            return Render<ApprovalComponent>(parameters => parameters
                .Add(component => component.DocumentName, "Offer letter.pdf"));
        }
    }
}
