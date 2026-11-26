namespace alculator_test
{
    public class Calculator
    {
        public double Add(int x,int y)
        {
            return x + y;
        }

        public double Subtract(int x, int y)
        {
            return x - y;
        }

        public double Multiply(int x, int y)
        {
            return x * y;
        }

        public double Divine(double x, double y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("можно, а зачем?");
            }

            return x / y;
        }
    }
}
