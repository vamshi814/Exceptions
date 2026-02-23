using System;

class TryCatchFinally
{
    //exceptions : errors that occur during execution

    //try   : try the code that might cause error / dangerous
    //catch : catches & handles exceptions when they occur
    //finally : always executes regardless of exception is caught/Not (optional)
    static void Main()
    {
        double x = double.Parse(Console.ReadLine());
        double y = double.Parse(Console.ReadLine());
        double result = 0;
        int[] ar1 = { 1, 2, 3 };
        try
        {
            result = x / y;
            Console.WriteLine(result);

            Console.WriteLine("Enter Index: ");
            int l = int.Parse(Console.ReadLine());
            int valAt5 = ar1[l];
            Console.WriteLine(valAt5);

        }
        catch (DivideByZeroException fx) { 
            //Console.WriteLine(fx.ToString());
            Console.WriteLine("You entered 0 in denominator");
        }
        catch(IndexOutOfRangeException ix)
        {
            Console.WriteLine(ix.Message);
            Console.WriteLine("Try below 3");
        }
        finally
        {
            Console.WriteLine("Finally block Your session expired!");
        }


    }
}
