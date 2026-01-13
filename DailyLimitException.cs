using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Day5_demo_1
{
    public class DailyLimitException : Exception
    {
        //Here I can define properties and methods specific to this exception. as well as constructors.
        //using ultimate base class System.Exception to derive my custom exception class.

        public DailyLimitException(string message) : base(message)
        //calling base class constructor inside derived class constructor.
        {

        }
    }
    
    
    //Creating a account class that act as a busineslogic class for implementing user define exception 
    class BankAccount //business logic class
    {
        private decimal dailyLimit = 1000; //daily limit for transactions
        private decimal totalTransactionsToday = 0; //to keep track of total transactions made today
        public void MakeTransaction(decimal amount)
        {
            if (totalTransactionsToday + amount > dailyLimit)
            {
                //throwing user define exception when daily limit is exceeded.
                throw new DailyLimitException("Daily transaction limit exceeded.");
            }
            totalTransactionsToday += amount;
            Console.WriteLine($"Transaction of {amount} completed successfully.");
        }
    }

    
}
//Any class that derives from System.Exception is considered an exception class in C#.NET.
//If any child class inherits from DailyLimitExceededException, it will also be considered an exception class.
//hence we can create a hierarchy of exception classes in C#.NET by deriving custom exception classes from existing exception classes.