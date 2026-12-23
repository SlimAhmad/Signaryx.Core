// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;

namespace Signaryx.Avalonia.Views.Bases
{
    // Keeps a control's content away from the system bars and the keyboard of a phone. Computers have neither.
    internal class ScreenEdges
    {
        private readonly Control control;
        private readonly Action<Thickness> usePadding;
        private TopLevel topLevel;

        public ScreenEdges(Control control, Action<Thickness> usePadding)
        {
            this.control = control;
            this.usePadding = usePadding;
            this.control.SizeChanged += (_, _) => Update();
        }

        public void Start()
        {
            this.topLevel = TopLevel.GetTopLevel(this.control);

            if (this.topLevel?.InsetsManager is IInsetsManager insetsManager)
            {
                insetsManager.SafeAreaChanged += OnSafeAreaChanged;
            }

            if (this.topLevel?.InputPane is IInputPane inputPane)
            {
                inputPane.StateChanged += OnInputPaneChanged;
            }

            Update();
        }

        public void Stop()
        {
            if (this.topLevel?.InsetsManager is IInsetsManager insetsManager)
            {
                insetsManager.SafeAreaChanged -= OnSafeAreaChanged;
            }

            if (this.topLevel?.InputPane is IInputPane inputPane)
            {
                inputPane.StateChanged -= OnInputPaneChanged;
            }

            this.topLevel = null;
        }

        // Only the part that is really covered counts, because the app may already keep its content free.
        internal static Thickness FindPadding(Size screen, Rect content, Thickness bars, Rect keyboard)
        {
            double visibleBottom = keyboard.Height > 0
                ? double.Min(screen.Height - bars.Bottom, keyboard.Top)
                : screen.Height - bars.Bottom;

            return new Thickness(
                left: double.Max(0, bars.Left - content.Left),
                top: double.Max(0, bars.Top - content.Top),
                right: double.Max(0, content.Right - (screen.Width - bars.Right)),
                bottom: double.Max(0, content.Bottom - visibleBottom));
        }

        private void OnSafeAreaChanged(object sender, SafeAreaChangedArgs e) =>
            Update();

        private void OnInputPaneChanged(object sender, InputPaneStateEventArgs e) =>
            Update();

        private void Update()
        {
            if (this.topLevel is not null
                && this.control.TranslatePoint(default, this.topLevel) is Point position)
            {
                this.usePadding(FindPadding(
                    this.topLevel.ClientSize,
                    new Rect(position, this.control.Bounds.Size),
                    this.topLevel.InsetsManager?.SafeAreaPadding ?? default,
                    this.topLevel.InputPane?.OccludedRect ?? default));
            }
        }
    }
}
