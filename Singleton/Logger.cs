using System;
using System.Collections.Generic;
using System.Text;

namespace Singleton
{
    //Step 1: Make class sealed and constructor private
    public sealed class Logger
    {
        //Step 2: Create a private static field for the instance
        private static Logger _instance = null;

        //Step 3: Create a static lock object for thread safety
        private static readonly object _lock = new object();

        //Step 1: Make class sealed and constructor private
        private Logger()
        {
            Console.WriteLine("Logger initialized.");
        }

        //Step 4: Create a public static Instance property
        public static Logger Instance
        {
            get
            {
                //double check locking pattern
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new Logger();
                    }
                }
                return _instance;
            }
        }

        //Step 5: Add a method to demonstrate the usage
        public void Log(string message)
        {
            Console.WriteLine("Log Entry: " + message);
        }
    }
}
