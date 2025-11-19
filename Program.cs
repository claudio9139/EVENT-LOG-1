using System.IO;
using System.Text;
using static Event_Log.Class1;







namespace Event_Log
{
    public class Program
    {


        public static void DivideByZeroExample(int numerator, int denominator)
        {
            if (denominator == 0 )
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            
            if (numerator==denominator)
            {
                throw new InvalidOperationException("Numerator and denominator cannot be the same.");
            }





            Console.WriteLine($"Result:  {numerator} / {denominator} =  {numerator / denominator} (integer format)");
        }


        public static void SumIntegerwithFloat(int num1, float num2)
        {

            float myfloat;

            myfloat = num1 + num2;
            
            if (num1==num2)
            {
                throw new InvalidOperationException("Los numeros no pueden ser iguales");
                Console.WriteLine($"Result: {num1}  + {num2} = {myfloat}");
            }
            //throw new ArgumentException("Error generado por mi ");
            //HOLA COMO TE VA
            //RAMA NUEVA 235
            
        }













        static void Main(string[] args)
        {














            Random rand = new Random();


            for (int i = 0; i < 100; i++)
                

            {

                int a = i;
                float b = 2.0f;


                a =rand.Next(0, 10); // This will generate either 0 or 1
                b= rand.Next(0, 10); // This will generate either 0 or 1


                try
                {
                    // Simulate some application logic that might throw an error
                    // Console.WriteLine("Application started.");
                    //int a = i;
                    //float b = 2.0f;

                    SumIntegerwithFloat(a, b);
                    DivideByZeroExample(a, (int)b); // This will cause an error
                                                // Console.WriteLine("Application finished successfully.");
                }
                catch (Exception ex)
                {
                    // Log the error to the CSV file
                    EventLogger.LogErrorToCsv(ex, "An unhandled exception occurred in Main.");
                    Console.WriteLine($"An error occurred and was logged: {ex.Message}");
                }

                //Console.ReadKey();

            }
        }

    }

}






        //Console.WriteLine("Hello, World!");
    
    

