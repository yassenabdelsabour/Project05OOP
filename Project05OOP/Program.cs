using System;
using System.Data;
using System.Net;
using System.Threading.Channels;
using System.Threading;
using Project05OOP.NewFolder;
using Project05OOP.Question_02;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Project05OOP.Question_03;

namespace Project05OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment 5 OOP");
            Console.WriteLine("=============================================");
            #region 01
            //1.Define an interface named IShape with a property Area and a method DisplayShapeInfo.
            //Create two interfaces, ICircle and IRectangle, that inherit from IShape.
            //Implement these interfaces in classes Circle and Rectangle.
            //Test your implementation by creating instances of both classes and displaying their shape information.
            IShape rectangle = new Rectangle(5, 10);
            rectangle.DisplayShapeInfo();
            Console.WriteLine("=============================================");
            IShape circle = new Circle(7);
            circle.DisplayShapeInfo();
            #endregion
            Console.WriteLine("=============================================");
            #region 02
            //2.1-We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.
            //The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
            // 2.2 - In the BasicAuthenticationService class,
            // the AuthenticateUser method compares the provided username and password with the stored credentials.
            // It returns true if the user is authenticated and false otherwise.
            // The AuthorizeUser method checks if the user with the given username has the specified role.
            // It returns true if the user is authorized and false otherwise.
            //2.3In the Main method, we create an instance of the BasicAuthenticationService
            //class and assign it to the authService variable of type IAuthenticationService.
            //We then call the AuthenticateUser and AuthorizeUser methods using this interface reference..
            //This implementation allows you to switch the authentication
            //service implementation easily by creating a new class that implements the IAuthenticationService
            //interface and providing the desired logic for authentication and authorization.
            IAuthenticationService authService = new BasicAuthenticationService();
            bool Authenticate = authService.AuthenticateUser("admin", "1234");
            //bool Authenticate = authService.AuthenticateUser("admin", "123");//False=> لنقص رقم في Pass
            Console.WriteLine("Authentication successful: " + Authenticate);
            if (Authenticate)
            {
                bool Authorized = authService.AuthorizeUser("admin", "admin");
                // bool Authorized = authService.AuthorizeUser("admin", "Admin"); //False=> A small letter to a large letter لان غيرت اول حرف من الكلمة  
                Console.WriteLine("Authorization successful: " + Authorized);
            }
            #endregion
            Console.WriteLine("=============================================");
            #region 03
            //3.1-we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
            //3.2-We then create three classes: EmailNotificationService, SmsNotificationService, and PushNotificationService, which implement the INotificationService interface.
            //3.3-In each implementation, we provide the logic to send notifications through the respective communication channel:
            //3.4-The EmailNotificationService class simulates sending an email by outputting a message to the console.
            //3.5-The SmsNotificationService class simulates sending an SMS by outputting a message to the console.
            //3.6-The PushNotificationService class simulates sending a push notification by outputting a message to the console.
            //3.7-In the Main method, we create instances of each notification service class and call the SendNotification method with sample recipient and message values.
            //This implementation allows you to easily switch between different notification channels by creating new classes that implement the INotificationService interface and provide the specific logic for each channel.
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();
            emailService.SendNotification(emailService.GetType().Name, "Hello via Email!");
            smsService.SendNotification(smsService.GetType().Name, "Hello via SMS!");
            pushService.SendNotification(pushService.GetType().Name, "Hello via Push Notification!");
            #endregion

        }
    }
}
