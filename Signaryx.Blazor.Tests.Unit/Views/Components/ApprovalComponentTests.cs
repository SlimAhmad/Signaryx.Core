// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Blazor.Services.Views.ApprovalViews;
using Signaryx.Blazor.Views.Components;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    public class ApprovalComponentTests : ComponentTests
    {
        private readonly Mock<IApprovalViewService> approvalViewServiceMock = new Mock<IApprovalViewService>();
        private readonly ApprovalDocumentView documentView = CreateDocumentView(version: 1);
        private readonly ApprovalDocumentView approvedDocumentView = CreateDocumentView(version: 2);
        private readonly Guid tenantId = Guid.NewGuid();
        private readonly Guid signatureIdentityId = Guid.NewGuid();
        private ApprovalDocumentView reportedDocumentView;

        public ApprovalComponentTests()
        {
            Services.AddSingleton(this.approvalViewServiceMock.Object);

            this.approvalViewServiceMock.Setup(service =>
                service.RetrieveDocumentAsync(It.IsAny<ApprovalView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(this.documentView);
        }

        [Fact]
        public async Task ShouldApproveDocumentAsync()
        {
            // given
            this.approvalViewServiceMock.Setup(service =>
                service.ApproveDocumentAsync(
                    It.Is<ApprovalView>(approval =>
                        approval.TenantId == this.tenantId
                            && approval.DocumentId == this.documentView.Id
                            && approval.SignatureIdentityId == this.signatureIdentityId
                            && approval.ApproverId == "ngozi"
                            && approval.PageNumber == 1),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(this.approvedDocumentView);

            IRenderedComponent<ApprovalComponent> component = RenderComponent();
            WaitForPages(component);
            await PickPointAsync(component, left: 0.5, top: 0.5);

            // when
            await FindButton(component, "Approve document").ClickAsync();

            // then
            this.reportedDocumentView.Should().BeSameAs(this.approvedDocumentView);
            component.Markup.Should().Contain("The saved signature is on version 2");
            component.FindAll("button").Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldKeepResultIfApplicationPassesApprovedVersionBackAsync()
        {
            // given
            this.approvalViewServiceMock.Setup(service =>
                service.ApproveDocumentAsync(It.IsAny<ApprovalView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(this.approvedDocumentView);

            IRenderedComponent<ApprovalComponent> component = RenderComponent();
            WaitForPages(component);
            await FindButton(component, "Approve document").ClickAsync();

            // when
            component.Render(parameters => parameters
                .Add(approval => approval.DocumentId, this.approvedDocumentView.Id));

            // then
            component.Markup.Should().Contain("The saved signature is on version 2");

            this.approvalViewServiceMock.Verify(service =>
                service.RetrieveDocumentAsync(It.IsAny<ApprovalView>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldRenderErrorsIfApprovalIsRefusedAsync()
        {
            // given
            this.approvalViewServiceMock.Setup(service =>
                service.ApproveDocumentAsync(It.IsAny<ApprovalView>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("Signature", "Click the page"));

            IRenderedComponent<ApprovalComponent> component = RenderComponent();
            WaitForPages(component);

            // when
            await FindButton(component, "Approve document").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Signature: Click the page");
            this.reportedDocumentView.Should().BeNull();
        }

        [Fact]
        public void ShouldNotApproveDocumentThatCannotBeShown()
        {
            // given
            this.documentView.Content = [1, 2, 3];

            // when
            IRenderedComponent<ApprovalComponent> component = RenderComponent();
            WaitForUnreadableDocument(component);

            // then
            IsDisabled(component, "Approve document").Should().BeTrue();
        }

        [Fact]
        public async Task ShouldMoveAndResizeSignatureAsync()
        {
            // given
            IRenderedComponent<ApprovalComponent> component = RenderComponent();
            WaitForPages(component);
            await PickPointAsync(component, left: 0.5, top: 0);

            // when
            await ChangeMarkAsync(component, index: 0, left: 0.1, top: 0.2, width: 0.4, height: 0.1);

            // then
            component.Find(".mark").GetAttribute("style")
                .Should().StartWith("left:10%;top:20%;width:40%;height:10%;");
        }

        private static ApprovalDocumentView CreateDocumentView(int version)
        {
            return new ApprovalDocumentView
            {
                Id = Guid.NewGuid(),
                Name = "Offer letter.pdf",
                Version = version,
                Content = ReadSamplePdf()
            };
        }

        private IRenderedComponent<ApprovalComponent> RenderComponent()
        {
            return Render<ApprovalComponent>(parameters => parameters
                .Add(component => component.TenantId, this.tenantId)
                .Add(component => component.DocumentId, this.documentView.Id)
                .Add(component => component.SignatureIdentityId, this.signatureIdentityId)
                .Add(component => component.ApproverId, "ngozi")
                .Add(component => component.OnApproved, document => this.reportedDocumentView = document));
        }
    }
}
