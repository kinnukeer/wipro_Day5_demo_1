using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//In C#.NET We use Exception Handling for handling errors and exceptions in a controlled manner.
//With E.H we can gracefully handle runtime errors, maintain program stability, and provide meaningful feedback to users.
//hence Below staeps are used to implement Exception Handling in C#.NET
//in .NET There is gloabl exceptino class called System.Exception from where all exception classes are derived.
//hence .NET follows herirachal exception handling mechanism. Where base class are used to catch general exceptions and derived classes are used to catch specific exceptions.
//ex : System.IO.IOException is derived from System.Exception class.
//ex: System.DivideByZeroException is derived from System.ArithmeticException which is derived from System.Exception class.
// example of Exception Handling in C#.NET


namespace Day5_demo_1
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            try
            {
                // First transaction within limit
                account.MakeTransaction(500);

                // Second transaction that exceeds the daily limit
                account.MakeTransaction(600);
            }
            catch (DailyLimitException ex)
            {
                // Handling the custom exception
                Console.WriteLine($"Custom Exception Caught: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handling any other unexpected exceptions
                Console.WriteLine($"General Exception Caught: {ex.Message}");
            }
            finally
            {
                // Code that always executes (cleanup, logging, etc.)
                Console.WriteLine("Transaction attempt finished.");
            }

            Console.ReadLine();
        }
    }
}




//Common sceanrio where exception handling is used in C#.NET
//1. File I/O Operations: Handling exceptions when reading from or writing to files.
//2. Database Operations: Handling exceptions during database connections and queries.
//3. Network Communications: Handling exceptions during network requests and responses.
//4. User Input Validation: Handling exceptions when parsing and validating user inputs.
//5. Resource Management: Ensuring proper release of resources like file handles, database connections etc. using finally block or using statement.
//6. API Calls: Handling exceptions when calling external APIs or services.
//7. Multithreading: Handling exceptions in multi-threaded applications to prevent crashes and ensure thread safety.
//8. Configuration Management: Handling exceptions when reading configuration settings from files or environment variables.
//9. Data Serialization/Deserialization: Handling exceptions when converting data to/from formats like JSON, XML etc.
//10. Custom Exception Handling: Creating and handling custom exception classes for specific application scenarios.