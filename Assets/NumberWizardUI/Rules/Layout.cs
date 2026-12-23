using System;
using Kit;

namespace NumberWizardUI
{
    /// <summary>Where everything stands. The dial is so large that only its top shows, with the buttons on it.</summary>
    public readonly struct Layout
    {
        /// <summary>Width of the band of numbers along the rim.</summary>
        public const float Band = 34f;

        private const float ButtonHeight = 68f, Gap = 14f, Margin = 24f;
        /// <summary>Share of the rim on screen that holds the numbers.</summary>
        private const float Used = 0.88f;

        public readonly Field Field;
        public readonly float Middle, Radius;
        /// <summary>The top of the dial.</summary>
        public readonly float Rim;
        /// <summary>Angle from the top of the dial to the first and the last number.</summary>
        public readonly float Reach;
        /// <summary>Middle of the big digits, their height, and the row of guesses under them.</summary>
        public readonly float Digits, Cap, Guesses;
        /// <summary>Baselines: the headline, the line on the title, and the keys under the buttons.</summary>
        public readonly float Headline, Line, Keys;
        public readonly Zone Main, Left, Right;

        public float DialY => Rim + Radius;

        public Layout(in Field field)
        {
            Field = field;
            Middle = field.Width / 2f;
            if (field.Tall)
            {
                Radius = field.Width * 1.45f;
                Rim = field.Height * 0.37f;
                Headline = 104f;
                Line = 226f;
                var bottom = field.Height - 44f;
                Keys = bottom + 30f;
                var row = bottom - ButtonHeight * 1.5f - Gap;
                var half = (field.Width - Margin * 2f - Gap) / 2f;
                Main = new Zone(Middle, bottom - ButtonHeight / 2f, field.Width - Margin * 2f, ButtonHeight);
                Left = new Zone(Middle - (half + Gap) / 2f, row, half, ButtonHeight);
                Right = new Zone(Middle + (half + Gap) / 2f, row, half, ButtonHeight);
                Cap = 76f;
                Digits = Rim + Band + (Left.Top - Rim - Band) * 0.42f;
                Guesses = Digits + 84f;
            }
            else
            {
                const float row = 446f, width = 216f;
                Radius = 1250f;
                Rim = 196f;
                Headline = 92f;
                Line = 156f;
                Keys = row + ButtonHeight / 2f + 34f;
                Main = new Zone(Middle, row, width, ButtonHeight);
                Left = new Zone(Middle - width - Gap, row, width, ButtonHeight);
                Right = new Zone(Middle + width + Gap, row, width, ButtonHeight);
                Cap = 64f;
                Digits = 296f;
                Guesses = 368f;
            }
            Reach = (float)Math.Asin(Middle / Radius) * Used;
        }
    }
}
