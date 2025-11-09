using NUnit.Framework;

namespace ShapesTests
{
    [TestFixture]
    public class ShapeTests
    {
        [Test]
        public void TestSphere()
        {
            IShape s = new Sphere(5);
            Assert.That(s.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
            Assert.That(s.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestCylinder()
        {
            IShape c = new Cylinder(3, 7);
            Assert.That(c.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
            Assert.That(c.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        [Test]
        public void TestRectangle()
        {
            IShape r = new Rectangle(4, 8);
            Assert.That(r.CalculateArea(), Is.EqualTo(32).Within(0.001));
            Assert.That(r.CalculateVolume(), Is.EqualTo(0).Within(0.001));
        }

        [Test]
        public void TestCube()
        {
            IShape c = new Cube(4);
            Assert.That(c.CalculateArea(), Is.EqualTo(96).Within(0.001));
            Assert.That(c.CalculateVolume(), Is.EqualTo(64).Within(0.001));
        }
    }
}
