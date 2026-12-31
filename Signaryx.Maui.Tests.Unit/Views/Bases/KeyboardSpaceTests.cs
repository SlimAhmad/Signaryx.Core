// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using FluentAssertions;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using Signaryx.Maui.Views.Bases;
using Application = Microsoft.Maui.Controls.Application;

namespace Signaryx.Maui.Tests.Unit.Views.Bases
{
    [Collection(nameof(ApplicationTestCollection))]
    public class KeyboardSpaceTests
    {
        [Fact]
        public void ShouldMakeRoomForKeyboardAndGiveChoiceOfAppBack()
        {
            // given
            var application = new Application();
            application.On<Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Pan);
            var keyboardSpace = new KeyboardSpace();

            // when
            keyboardSpace.Start(application);
            WindowSoftInputModeAdjust usedAdjust = application.On<Android>().GetWindowSoftInputModeAdjust();
            keyboardSpace.Stop();

            // then
            usedAdjust.Should().Be(WindowSoftInputModeAdjust.Resize);

            application.On<Android>().GetWindowSoftInputModeAdjust()
                .Should().Be(WindowSoftInputModeAdjust.Pan);
        }
    }
}
