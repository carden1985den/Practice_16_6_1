namespace Practices
{
    public class MyException():Exception
    {

    }
    public class Calculator
    {
        public int Additional(int a, int b)
        {
            return a + b;
        }

        public int Subtraction(int a, int b)
        {
            return a - b;
        }

        public int Miltiplication(int a, int b)
        {
            return a * b;
        }

        public int Division(int a, int b)
        {
            try
            {
                return a / b;
            }
            catch
            {
                throw new MyException();
            }
        }
    }
}

class Program
{
    static void Main()
    {

    }
}