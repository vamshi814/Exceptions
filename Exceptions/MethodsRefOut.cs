using System;

// ref passing original conatainer but labeling is diffferent
//variable modifiable

//out
class MethodsRefOut
{
    static void Main()
    {
        // Usage:
        int myValue = 5;
        IncreaseValue(ref myValue);
        Console.WriteLine(myValue); // Output: 15

        //----------------------------------------
        // Usage (C# 7.0+ allows inline declaration):
        bool success = TryParseNumber("123", out int parsedValue);
        if (success)
        {
            Console.WriteLine(parsedValue); // Output: 123
        }

    }



    //ref 
    //Use the ref keyword when you need
    //a method to potentially read and modify the existing value of a variable.
    //The original variable is passed in, modified,
    //and the changes persist after the method returns
    public static void IncreaseValue(ref int number)
    {
        number += 10; // Reads the original value and modifies it
    }

    //---------------------------------------------------------
    //out
    //Use the out keyword when a
    //method needs to return one or more values to the caller,
    //especially when the return value is used for something else
    //(e.g., a bool for success/failure).
    //The variable's initial value is irrelevant and is not preserved.
    public static bool TryParseNumber(string input, out int result)
    {
        // The method is responsible for assigning 'result' before returning
        if (int.TryParse(input, out result))
        {
            return true;
        }
        else
        {
            result = 0; // Must assign a value before exiting the method
            return false;
        }
    }

  

}

