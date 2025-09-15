namespace BMIcalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the BMI Calculator!");
            Console.WriteLine("Choose 1 for metric");
            Console.WriteLine("Choose 2 for imperial");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                CalculateBMIMetric();
            }
            else if (choice == "2")
            {
                CalculateBMIImperial();
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select 1 or 2.");
            }


        }
        static void CalculateBMIMetric()
        {
            Console.WriteLine("Enter your weight in kilograms:");
            double weight = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter your height in meters:");
            double height = double.Parse(Console.ReadLine());

            double bmi = weight / (height * height);
            Console.WriteLine($"Your BMI is {bmi:F2}");
        }
        static void CalculateBMIImperial()
        {
               Console.WriteLine("enter your weight in pounds:");
            double weight = double.Parse(Console.ReadLine());

            Console.WriteLine("enter your height in inches:");
            double height = double.Parse(Console.ReadLine());

            double bmi = (weight / (height * height)) * 703;
            Console.WriteLine($"Your BMI is {bmi:F2}");
        }
       
            }


        }
    


