using HRLib;
namespace HRApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Github connected");
                ConfirmEmployee ce1 = new ConfirmEmployee("Deep", "Nagpur", 1235, "Intern");
                Console.WriteLine(ce1);
                Console.WriteLine("Salary: " + ce1.CalculateSalary());
                Trainee ce2 = new Trainee("Deep", "Nagpur", 12345, "Intern", 15, 10);
                Console.WriteLine(ce2);
                Console.WriteLine("Salary: " + ce1.CalculateSalary());
            }
            catch (InvalidBasicException ex)
            {
                Console.WriteLine("Custom Exception" + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex.Message);
            }
        }
    }
}
