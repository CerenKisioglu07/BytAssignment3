namespace CalculatorProject
{
    public class Calculator
    {
        public double A { get; }
        public double B { get; }
        public string Operation { get; }

        public Calculator(double a, double b, string op)
        {
            A = a; B = b; Operation = op;
        }

        public double Calculate()
        {
            return Operation switch
            {
                "+" => A + B,
                "-" => A - B,
                "*" => A * B,
                "/" => B == 0 ? throw new DivideByZeroException() : A / B,
                _ => throw new ArgumentException("Invalid operation")
            };
        }
    }
}
