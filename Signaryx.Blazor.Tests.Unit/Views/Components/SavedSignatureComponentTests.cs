// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Blazor.Services.Views.SavedSignatureViews;
using Signaryx.Blazor.Views.Components;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    public class SavedSignatureComponentTests : ComponentTests
    {
        private readonly Mock<ISavedSignatureViewService> savedSignatureViewServiceMock =
            new Mock<ISavedSignatureViewService>();

        private readonly Guid tenantId = Guid.NewGuid();
        private SavedSignatureView sentSavedSignatureView;
        private SavedSignatureView reportedSavedSignatureView;

        public SavedSignatureComponentTests()
        {
            Services.AddSingleton(this.savedSignatureViewServiceMock.Object);

            this.savedSignatureViewServiceMock.Setup(service =>
                service.AddSavedSignatureViewAsync(
                    It.IsAny<SavedSignatureView>(), It.IsAny<CancellationToken>()))
                        .Returns((SavedSignatureView savedSignatureView, CancellationToken _) =>
                        {
                            this.sentSavedSignatureView = savedSignatureView;

                            return ValueTask.FromResult(savedSignatureView);
                        });
        }

        [Fact]
        public async Task ShouldSaveDrawnSignatureAsync()
        {
            // given
            SetupDrawnSignature([1, 2, 3]);
            IRenderedComponent<SavedSignatureComponent> component = RenderComponent();

            var expectedSavedSignatureView = new SavedSignatureView
            {
                TenantId = this.tenantId,
                UserId = "ngozi",
                Name = "Ngozi Eze",
                Title = "Director",
                Image = [1, 2, 3]
            };

            // when
            await component.FindAll("input[type=text]")[1].InputAsync("Director");
            await FindButton(component, "Save signature").ClickAsync();

            // then
            this.sentSavedSignatureView.Should().BeEquivalentTo(expectedSavedSignatureView);
            this.reportedSavedSignatureView.Should().BeSameAs(this.sentSavedSignatureView);
        }

        [Fact]
        public async Task ShouldSaveUploadedPictureAsync()
        {
            // given
            IRenderedComponent<SavedSignatureComponent> component = RenderComponent();
            InputFileContent file = InputFileContent.CreateFromBinary([4, 5, 6], "seal.png");

            // when
            component.FindComponent<InputFile>().UploadFiles(file);
            component.WaitForState(() => component.Markup.Contains("Using your picture, seal.png."));
            await FindButton(component, "Save signature").ClickAsync();

            // then
            this.sentSavedSignatureView.Image.Should().Equal(4, 5, 6);
        }

        [Fact]
        public async Task ShouldRenderErrorsIfSignatureIsRefusedAsync()
        {
            // given
            this.savedSignatureViewServiceMock.Setup(service =>
                service.AddSavedSignatureViewAsync(
                    It.Is<SavedSignatureView>(savedSignatureView => savedSignatureView.Image.Length == 0),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(CreateRefusal("Signature", "Draw, type or upload a signature"));

            IRenderedComponent<SavedSignatureComponent> component = RenderComponent();

            // when
            await FindButton(component, "Save signature").ClickAsync();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Draw, type or upload a signature");
            this.reportedSavedSignatureView.Should().BeNull();
        }

        private IRenderedComponent<SavedSignatureComponent> RenderComponent()
        {
            return Render<SavedSignatureComponent>(parameters => parameters
                .Add(component => component.TenantId, this.tenantId)
                .Add(component => component.UserId, "ngozi")
                .Add(component => component.Name, "Ngozi Eze")
                .Add(
                    component => component.OnSaved,
                    savedSignatureView => this.reportedSavedSignatureView = savedSignatureView));
        }
    }
}
