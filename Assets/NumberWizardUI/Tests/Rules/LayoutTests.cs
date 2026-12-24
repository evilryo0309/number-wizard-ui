using System;
using System.Linq;
using Kit;
using NumberWizardUI;
using NUnit.Framework;

public class LayoutTests
{
    /// <summary>The smallest button a finger can press, in pixels.</summary>
    private const float Finger = 44f;

    [TestCase(320f, 568f)]
    [TestCase(360f, 640f)]
    [TestCase(390f, 844f)]
    [TestCase(768f, 1024f)]
    [TestCase(568f, 276f)]
    [TestCase(667f, 331f)]
    [TestCase(667f, 375f)]
    [TestCase(844f, 296f)]
    [TestCase(844f, 346f)]
    [TestCase(844f, 390f)]
    [TestCase(932f, 430f)]
    [TestCase(1024f, 768f)]
    [TestCase(1440f, 900f)]
    [TestCase(2560f, 1080f)]
    public void EveryButtonIsOnTheDialAndLargeEnoughForAFinger(float width, float height)
    {
        var field = Field.Fit(width, height);
        var layout = new Layout(field);
        var scale = View.Fit(width, height, field.Width, field.Height).Scale;
        var buttons = new[] { layout.Main, layout.Left, layout.Right };

        foreach (var button in buttons)
        {
            Assert.That(button.Height * scale, Is.GreaterThanOrEqualTo(Finger));
            Assert.That(button.Left >= 0f && button.Right <= field.Width && button.Bottom <= field.Height, Is.True, "on the screen");
            foreach (var side in new[] { button.Left, button.Right })
                Assert.That(Math.Sqrt(Math.Pow(side - layout.Middle, 2) + Math.Pow(button.Top - layout.DialY, 2)), Is.LessThan(layout.Radius - Layout.Band), "inside the rim");
            Assert.That(button.Top, Is.GreaterThan(layout.Guesses + 12f), "under the digits");
            Assert.That(buttons.Count(other => button.Meets(other)), Is.EqualTo(1), "clear of the other buttons");
        }
    }
}
