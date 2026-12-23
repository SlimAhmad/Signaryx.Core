// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia.Controls;

namespace Signaryx.Avalonia.Views.Bases
{
    public class SignaturePad : Control
    {
        /// <summary>Raised when the signature changes.</summary>
        public event EventHandler SignatureChanged { add { } remove { } }

        /// <summary>Whether nothing was drawn or written.</summary>
        public bool IsEmpty => true;

        /// <summary>Removes the signature.</summary>
        public void Clear()
        {
        }

        /// <summary>Writes a name as the signature, for people who can't draw. It replaces a drawn signature.</summary>
        public void WriteName(string name)
        {
        }

        /// <summary>Returns the signature as a PNG image, without the empty space around it.</summary>
        public byte[] ToPng()
        {
            throw new NotImplementedException();
        }
    }
}
