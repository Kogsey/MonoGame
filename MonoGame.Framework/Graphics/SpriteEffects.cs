// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Xna.Framework.Graphics
{
    /// <summary>
    /// Defines sprite visual options for mirroring.
    /// </summary>
    [Flags]
    public enum SpriteEffects
    {
        /// <summary>
        /// No options specified.
        /// </summary>
		None = 0,
        /// <summary>
        /// Render the sprite reversed along the X axis.
        /// </summary>
        FlipHorizontally = 1,
        /// <summary>
        /// Render the sprite reversed along the Y axis.
        /// </summary>
        FlipVertically = 2,
        /// <summary>
        /// Render the sprite reversed along the XY axis.
        /// </summary>
        FlipDiagonally = 4,
    }

    internal static class SpriteEffectsUtils
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void SwapY(ref Vector2 lhs, ref Vector2 rhs)
            => (lhs.Y, rhs.Y) = (rhs.Y, lhs.Y);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void SwapX(ref Vector2 lhs, ref Vector2 rhs)
            => (lhs.X, rhs.X) = (rhs.X, lhs.X);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Swap(ref Vector2 lhs, ref Vector2 rhs)
            => (lhs, rhs) = (rhs, lhs);

        /// <summary>
        /// Flips texture coordinates based on the given <see cref="SpriteEffects"/> value. Does all 4 texture coordinates.
        /// </summary>
        public static void FlipTextureCoords(SpriteEffects effects, ref Vector2 texCoordTL, ref Vector2 texCoordTR,
            ref Vector2 texCoordBL, ref Vector2 texCoordBR)
        {
            bool flipDiagonally = (effects & SpriteEffects.FlipDiagonally) != 0;
            bool flipHorizontally = (effects & SpriteEffects.FlipHorizontally) != 0;
            bool flipVertically = (effects & SpriteEffects.FlipVertically) != 0;

            if (flipDiagonally)
            {
                Swap(ref texCoordTR, ref texCoordBL);
                if (flipHorizontally)
                {
                    SwapY(ref texCoordTL, ref texCoordTR);
                    SwapY(ref texCoordBL, ref texCoordBR);
                }

                if (flipVertically)
                {
                    SwapX(ref texCoordTL, ref texCoordBL);
                    SwapX(ref texCoordTR, ref texCoordBR);
                }

                return;
            }

            if (flipHorizontally)
            {
                SwapX(ref texCoordTL, ref texCoordTR);
                SwapX(ref texCoordBL, ref texCoordBR);
            }

            if (flipVertically)
            {
                SwapY(ref texCoordTL, ref texCoordBL);
                SwapY(ref texCoordTR, ref texCoordBR);
            }
        }
    }
}
