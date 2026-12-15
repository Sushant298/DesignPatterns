using Singleton;

Console.WriteLine("Hello, World!");

Logger logger1 = Logger.Instance;
logger1.Log("Application started log message from logger1");

Logger logger2 = Logger.Instance;
logger2.Log("This is a Additional log message from logger2");