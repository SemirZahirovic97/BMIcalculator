namespace BMIcalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static double CalculateBMI(double weight, double height, string unit = "metric")
            {
                if unit == "metric"
                {
                    return weight / (height * height);
                }
                else if (unit == "imperial")
                {
                    return (weight / (height * height)) * 703;
                }
                else
                {
                    throw new ArgumentException("Invalid unit. Use 'metric' or 'imperial'.");
                }
            }
        }
    }
}
