using Tut2_s20123;

namespace Tut2_s20123_Tests {
    public class Tests {
        private readonly IShape sphere = new Sphere(5);
        private readonly IShape cylinder = new Cylinder(3, 7);
        private readonly IShape rectangle = new Rectangle(4, 8);
        private readonly IShape cube = new Cube(4);

        [Test]
        public void TestSphereCalculateArea() {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001)); }

        [Test]
        public void TestSphereCalculateVolume() {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001)); }

        [Test]
        public void TestCylinderCalculateArea() {
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(2 * Math.PI * 3 * (3 + 7)).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(Math.PI * Math.Pow(3, 2) * 7).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(4 * 8).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(cube.CalculateArea(), Is.EqualTo(6 * Math.Pow(4, 2)).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume() {
            Assert.That(cube.CalculateVolume(), Is.EqualTo(Math.Pow(4, 3)).Within(0.001));
        }
    }
}