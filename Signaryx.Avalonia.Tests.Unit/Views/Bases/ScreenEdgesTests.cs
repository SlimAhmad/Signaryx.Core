// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Avalonia;
using FluentAssertions;
using Signaryx.Avalonia.Views.Bases;

namespace Signaryx.Avalonia.Tests.Unit.Views.Bases
{
    public class ScreenEdgesTests
    {
        private static readonly Size Screen = new(width: 400, height: 800);
        private static readonly Thickness Bars = new(left: 0, top: 30, right: 0, bottom: 40);

        [Fact]
        public void ShouldKeepContentAwayFromBars()
        {
            // when
            Thickness padding = ScreenEdges.FindPadding(Screen, new Rect(Screen), Bars, keyboard: default);

            // then
            padding.Should().Be(new Thickness(0, 30, 0, 40));
        }

        [Fact]
        public void ShouldKeepContentAboveKeyboard()
        {
            // when
            Thickness padding =
                ScreenEdges.FindPadding(Screen, new Rect(Screen), Bars, new Rect(0, 500, 400, 300));

            // then
            padding.Should().Be(new Thickness(0, 30, 0, 300));
        }

        [Fact]
        public void ShouldNotAddSpaceIfAppAlreadyKeepsItFree()
        {
            // when
            Thickness padding =
                ScreenEdges.FindPadding(Screen, new Rect(0, 50, 400, 700), Bars, keyboard: default);

            // then
            padding.Should().Be(default(Thickness));
        }

        [Fact]
        public void ShouldNotAddSpaceOnComputers()
        {
            // when
            Thickness padding =
                ScreenEdges.FindPadding(Screen, new Rect(Screen), bars: default, keyboard: default);

            // then
            padding.Should().Be(default(Thickness));
        }
    }
}
