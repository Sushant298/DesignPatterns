namespace FactoryPattern
{
    //Step 1. Creating a Product Interface
    public interface INotification
    {
        void SendMessage();
    }

    //Step 2. Implement Interface for different Notification types
    public class EmailNotification : INotification
    {
        public void SendMessage()
        {
            Console.WriteLine("Message from Email");
        }
    }

    public class SMSNotification : INotification
    {
        public void SendMessage()
        {
            Console.WriteLine("Message from SMS");
        }
    }

    public class PushNotification : INotification
    {
        public void SendMessage()
        {
            Console.WriteLine("Message from Push");
        }
    }

    //Step 3. Create Notification Factory
    public class NotificationFactory
    {
        public static INotification CreateNotification(string type)
        {
            switch (type.ToLower())
            {
                case "email":
                    return new EmailNotification();
                case "sms":
                    return new SMSNotification();
                case "push":
                    return new PushNotification();
                default:
                    throw new ArgumentException("Invalid notification type.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string input;
            bool continueLoop = true;
            do
            {
                Console.Write("Enter Notification type (email/SMS/Push): ");
                input = Console.ReadLine();

                INotification notification = NotificationFactory.CreateNotification(input);
                notification.SendMessage(); // Output: Message from Email    

                Console.Write("Do you want to continue (yes/no): ");
                string continueInput = Console.ReadLine().ToLower();
                continueLoop = continueInput == "yes";
            } while (continueLoop);
        }
    }

}
