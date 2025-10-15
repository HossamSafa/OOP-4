using OOP_Assignment_4.Interface;

namespace OOP_Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //ICircle circle = new Circle(5);
            //IRectangle rectangle = new Rectangle(4, 6);

            //circle.DisplayShapeInfo();
            //rectangle.DisplayShapeInfo(); 
            #endregion

            //--------------------------------------------

            #region Q2
            IAuthenticationService authService = new BasicAuthenticationService();

            Console.Write("Enter username: ");
            string? username = Console.ReadLine();

            Console.Write("Enter password: ");
            string? password = Console.ReadLine();

            if (authService.AuthenticateUser(username, password))
            {
                Console.WriteLine("Authentication successful!");

                Console.Write("Enter role to check: ");
                string? role = Console.ReadLine();

                if (authService.AuthorizeUser(username, role))
                {
                    Console.WriteLine("User is authorized for this role.");
                }
                else
                {
                    Console.WriteLine("User is NOT authorized for this role.");
                }
            }
            else
            {
                Console.WriteLine("Authentication failed!");
            }
            #endregion

            //---------------------------------------------------------

            #region Q3
            //INotificationService emailService = new EmailNotificationService();
            //INotificationService smsService = new SmsNotificationService();
            //INotificationService pushService = new PushNotificationService();

            //emailService.SendNotification("hossam@gmail.com", "Welcome to our service!");
            //smsService.SendNotification("+20123498789", "Your verification code is 1234.");
            //pushService.SendNotification("Hossam's Device", "You have a new message!");

            #endregion


        }
    }
}
