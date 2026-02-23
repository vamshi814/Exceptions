using System;
using System.Data;
using System.Linq;

// must be inherit from system.Exception
//--------------------------------------------------------------------------------
public class Program
{
    static void Main()
    {
        //Throwing the exception: Use the throw keyword when the exceptional condition
        //(e.g., a business rule violation) occurs.

        try
        {
            Program.ValidateStudentName("John123Doe");
        }
        catch (InvalidStudentNameException ex)
        {
            Console.WriteLine($"Custom Exception Caught: {ex.Message} \n" +
                $"Invalid name provided: {ex.InvalidName}");
            // Add custom logging or user feedback logic here
        }
    }
    static void ValidateStudentName(string name)
    {
        if (name.Any(char.IsDigit) || name.Any(char.IsPunctuation))
        {
            throw new InvalidStudentNameException("Name cannot contain numbers or special characters.", name);
        }
        // ... other validation logic ...
    }

}
//-----------------------------------------------------------------------------------
//1..Define the Class: Create a class that inherits from System.Exception.
//By convention, the class name should end with the "Exception" suffix (e.g., InvalidStudentNameException).

class InvalidStudentNameException : Exception
{
    //2..Implement Standard Constructors: Custom exceptions should
    //typically implement the three common constructors found in standard exception types.
    //These constructors allow you to set the error message and an inner exception.
    public InvalidStudentNameException() { }

    public InvalidStudentNameException(string message) : base(message) { }

    public InvalidStudentNameException(string message, Exception innerException)
        : base(message, innerException) { }

    public string InvalidName { get; }

    // Additional constructor to accept the invalid name
    public InvalidStudentNameException(string message, string invalidName)
        : this(message) // Calls the constructor with just the message
    {
        InvalidName = invalidName;
    }
    // ... include other constructors ...

}
