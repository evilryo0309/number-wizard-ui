using Kit;
using UnityEngine;

namespace NumberWizardUI
{
    /// <summary>
    /// Draws the game as the top of a round date dial, the one of the portfolio site, too large for the screen. The rim
    /// holds the numbers from 1 to 1000. Amber is what the player's answers have left, and the hand is the guess.
    /// </summary>
    public sealed class DialLook
    {
        private const int Ticks = 40;
        /// <summary>Thinnest amber that can still be seen, in units along the rim.</summary>
        private const float Sliver = 6f;

        private readonly Painter painter;
        private readonly DialFonts fonts;

        public DialLook(Painter painter, DialFonts fonts)
        {
            this.painter = painter;
            this.fonts = fonts;
        }

        public void Draw(Stage stage, Choice? down)
        {
            var pen = new DialPen(painter, fonts, stage.Words.Chinese, stage.Calm);
            var layout = stage.Layout;
            pen.Sky(layout.Middle, layout.DialY, layout.Radius, stage.Clock);
            DrawDial(pen, stage);
            if (stage.Step == Step.Won) Dial.Burst(pen.Shapes, layout.Middle, layout.Digits, stage.Age, 2f, DialInk.Now);
            DrawDigits(pen, stage);
            DrawWords(pen, stage);
            foreach (var button in stage.Buttons) pen.Button(button, Equals(button.Choice, down), stage.ButtonShare);
            if (stage.Step == Step.Won && !stage.Calm)
                Dial.Shards(pen.Shapes, layout.Middle, layout.Digits, stage.Age, stage.Wizard.Guess, 34f, 1.6f, DialInk.Then);
            if (stage.Step == Step.Title) pen.Iris(layout.Middle, layout.Digits, stage.Age);
            pen.Mute(stage.Muted);
        }

        private static void DrawDial(in DialPen pen, Stage stage)
        {
            var (shapes, layout) = (pen.Shapes, stage.Layout);
            float x = layout.Middle, y = layout.DialY, radius = layout.Radius, middle = radius - Layout.Band / 2f;
            float Angle(float share) => Dial.Up + (share * 2f - 1f) * layout.Reach;

            shapes.Disc(x, y, radius, DialInk.Disc);
            shapes.Arc(x, y, middle, Angle(0f), Angle(1f), Layout.Band, DialInk.ThenDark);
            float from = Angle(stage.Low), to = Angle(stage.High), thin = Mathf.Max(0f, Sliver / radius - (to - from)) / 2f;
            shapes.Arc(x, y, middle, from - thin, to + thin, Layout.Band, DialInk.Now);

            shapes.Ring(x, y, radius + 9f, 1.5f, DialInk.Tick);
            for (var i = 0; i <= Ticks; i++)
                Dial.TickMark(shapes, x, y, Angle(i / (float)Ticks), radius + 9f, radius + (i % 10 == 0 ? 22f : 14f), 1.5f, DialInk.Tick);
            if (stage.Step != Step.Title) Dial.TickMark(shapes, x, y, Angle(stage.Hand), radius - Layout.Band - 8f, radius + 22f, 4f, DialInk.Light);
        }

        private static void DrawDigits(in DialPen pen, Stage stage)
        {
            var layout = stage.Layout;
            var ink = stage.Step == Step.Won ? DialInk.Tick : stage.Step == Step.Lost ? DialInk.Now : DialInk.Light;
            pen.Digits(stage.Digits, layout.Middle, layout.Digits, layout.Cap, layout.Field.Width * 0.8f, ink);
            if (stage.Step == Step.Title) return;
            for (var i = 0; i < Wizard.Guesses; i++)
            {
                var at = layout.Middle + (i - (Wizard.Guesses - 1) / 2f) * 26f;
                pen.Shapes.Disc(at, layout.Guesses, 6f, i < stage.Wizard.GuessesLeft ? DialInk.Then : DialInk.ThenDark);
            }
        }

        private static void DrawWords(in DialPen pen, Stage stage)
        {
            var (words, layout) = (stage.Words, stage.Layout);
            float x = layout.Middle, y = layout.Headline, widest = layout.Field.Width - 48f;
            var quiet = DialInk.Light.Fade(0.8f);
            var low = layout.Field.Low;
            switch (stage.Step)
            {
                case Step.Title:
                    if (layout.Field.Tall)
                        for (var i = 0; i < Words.Name.Count; i++) pen.Name(Words.Name[i], x, y - 8f + i * 46f, 50f);
                    else pen.Name(string.Join(" ", Words.Name), x, y, low ? 36f : 56f);
                    // The low field has no room above the dial, but the title leaves the row of the guesses empty.
                    pen.Body(words.Subtitle, x, layout.Field.Tall ? y + 66f : low ? layout.Guesses + 6f : y + 30f, 15f, widest, DialInk.Then);
                    pen.Body(stage.Line, x, layout.Line, 16f, widest, DialInk.Light);
                    return;
                case Step.Asking:
                    pen.Title(words.Question, x, y, low ? 34f : 40f, widest, stage.Age, DialInk.Light);
                    pen.Body(stage.Line, x, low ? layout.Line : y + 36f, 16f, widest, DialInk.Then);
                    if (!stage.Touch) pen.Body(words.Keys, x, layout.Keys, 15f, widest, quiet);
                    return;
                default:
                    var won = stage.Step == Step.Won;
                    pen.Title(stage.Title, x, y, low ? 38f : 52f, widest, stage.Age - (won ? 0.35f : 0f), won ? DialInk.Now : DialInk.Then);
                    if (stage.Age > 0.8f) pen.Body(stage.Line, x, low ? layout.Line : y + 40f, 16f, widest, quiet);
                    return;
            }
        }
    }
}
