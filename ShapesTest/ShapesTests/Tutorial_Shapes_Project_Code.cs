using System;

namespace ShapesTests
{
    public interface IShape
    {
        double CalculateArea();
        double CalculateVolume();
    }

    public class Sphere : IShape
    {
        double radius;
        public Sphere(double r) => radius = r;
        public double CalculateArea() => 4 * Math.PI * Math.Pow(radius, 2);
        public double CalculateVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
    }

    public class Cylinder : IShape
    {
        double radius, height;
        public Cylinder(double r, double h) { radius = r; height = h; }
        public double CalculateArea() => 2 * Math.PI * radius * (radius + height);
        public double CalculateVolume() => Math.PI * Math.Pow(radius, 2) * height;
    }

    public class Rectangle : IShape
    {
        double length, width;
        public Rectangle(double l, double w) { length = l; width = w; }
        public double CalculateArea() => length * width;
        public double CalculateVolume() => 0;
    }

    public class Cube : IShape
    {
        double side;
        public Cube(double s) => side = s;
        public double CalculateArea() => 6 * Math.Pow(side, 2);
        public double CalculateVolume() => Math.Pow(side, 3);
    }
}
