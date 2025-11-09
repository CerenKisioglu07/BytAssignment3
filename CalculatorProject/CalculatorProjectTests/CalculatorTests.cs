using NUnit.Framework;
using CalculatorProject;
using System;

namespace CalculatorProjectTests
{
    public class CalculatorTests
    {
        [Test]
        public void TestAddition() => Assert.That(new Calculator(2, 3, "+").Calculate(), Is.EqualTo(5));
        [Test]
        public void TestSubtraction() => Assert.That(new Calculator(10, 4, "-").Calculate(), Is.EqualTo(6));
        [Test]
        public void TestMultiplication() => Assert.That(new Calculator(3, 5, "*").Calculate(), Is.EqualTo(15));
        [Test]
        public void TestDivision() => Assert.That(new Calculator(10, 2, "/").Calculate(), Is.EqualTo(5));
        [Test]
        public void TestDivisionByZero() => Assert.Throws<DivideByZeroException>(() => new Calculator(5, 0, "/").Calculate());
        [Test]
        public void TestInvalidOperation() => Assert.Throws<ArgumentException>(() => new Calculator(2, 3, "%").Calculate());
    }
}
