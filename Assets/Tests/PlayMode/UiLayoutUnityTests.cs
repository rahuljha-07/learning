using NUnit.Framework;
using Statue.UI;
using Statue.WaterSort;
using UnityEngine;

public sealed class UiLayoutUnityTests
{
    private static readonly Vector2 Reference = new Vector2(720, 1280);

    [TestCase(1080, 2400, 0, 126, 1080, 2100)]
    [TestCase(1179, 2556, 0, 102, 1179, 2230)]
    [TestCase(768, 1024, 0, 24, 768, 1000)]
    [TestCase(320, 480, 0, 0, 320, 480)]
    [TestCase(1920, 1080, 25, 0, 1870, 1080)]
    public void PortraitReferenceStaysWithinTheSafeArea(int width, int height, int x, int y,
        int safeWidth, int safeHeight)
    {
        var safe = new Rect(x, y, safeWidth, safeHeight);
        var layout = PortraitStage.PlaceInsideSafeArea(safe, new Vector2(width, height), Reference);

        Assert.That(layout.xMin, Is.GreaterThanOrEqualTo(safe.xMin - .01f));
        Assert.That(layout.yMin, Is.GreaterThanOrEqualTo(safe.yMin - .01f));
        Assert.That(layout.xMax, Is.LessThanOrEqualTo(safe.xMax + .01f));
        Assert.That(layout.yMax, Is.LessThanOrEqualTo(safe.yMax + .01f));
        Assert.That(layout.center.x, Is.EqualTo(safe.center.x).Within(.01f));
        Assert.That(layout.center.y, Is.EqualTo(safe.center.y).Within(.01f));
        Assert.That(layout.width / layout.height, Is.EqualTo(Reference.x / Reference.y).Within(.0001f));
    }

    [Test]
    public void InvalidPlatformInsetsRecoverToDisplayBounds()
    {
        var display = new Vector2(720, 1280);
        var withMissingInsets = PortraitStage.PlaceInsideSafeArea(new Rect(), display, Reference);
        var withOutsideInsets = PortraitStage.PlaceInsideSafeArea(new Rect(-100, -100, 1300, 1600), display, Reference);
        var expected = new Rect(Vector2.zero, display);
        Assert.That(withMissingInsets, Is.EqualTo(expected));
        Assert.That(withOutsideInsets, Is.EqualTo(expected));
    }

    [Test]
    public void UprightTubeHasVisiblyEmptyHeadroomWhenFull()
    {
        var fill = new TubeFillGeometry();
        fill.Orient(0);
        Assert.That(fill.HeightAt(0), Is.EqualTo(-86).Within(.01f));
        Assert.That(fill.HeightAt(1), Is.EqualTo(67).Within(.03f));
    }

    [Test]
    public void TiltingEitherWayPreservesOrderedSymmetricVolumes()
    {
        var clockwise = new TubeFillGeometry();
        var anticlockwise = new TubeFillGeometry();
        clockwise.Orient(-59);
        anticlockwise.Orient(59);

        float previous = float.NegativeInfinity;
        for (int quarter = 0; quarter <= 4; quarter++)
        {
            float fraction = quarter / 4f;
            float surface = clockwise.HeightAt(fraction);
            Assert.That(surface, Is.GreaterThan(previous));
            Assert.That(surface, Is.EqualTo(anticlockwise.HeightAt(fraction)).Within(.026f));
            previous = surface;
        }
    }
}
