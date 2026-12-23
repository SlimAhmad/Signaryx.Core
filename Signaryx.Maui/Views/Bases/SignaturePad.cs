// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;

namespace Signaryx.Maui.Views.Bases
{
    /// <summary>
    /// A place to draw a signature with a finger, a pen or a mouse. It looks the same in light and dark themes, because
    /// the signature goes on a white page.
    /// </summary>
    public partial class SignaturePad : ContentView
    {
        /// <summary>Raised when the signature changes.</summary>
        public event EventHandler SignatureChanged;

        /// <summary>Whether nothing was drawn or written.</summary>
        public bool IsEmpty => throw new NotImplementedException();

        /// <summary>Removes the signature.</summary>
        public void Clear() =>
            SignatureChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>Writes a name as the signature, for people who can't draw. It replaces a drawn signature.</summary>
        public void WriteName(string name) =>
            throw new NotImplementedException();

        /// <summary>Returns the signature as a PNG image, without the empty space around it.</summary>
        public byte[] ToPng() =>
            throw new NotImplementedException();
    }
}
