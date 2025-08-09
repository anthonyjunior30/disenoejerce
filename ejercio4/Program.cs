using System;

namespace SOLIDExample
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Seleccione el tipo de notificación:");
            Console.WriteLine("1. Email");
            Console.WriteLine("2. SMS");
            string opcion = Console.ReadLine();

            Console.Write("Ingrese el mensaje: ");
            string mensaje = Console.ReadLine();

            INotificationService servicio = opcion == "1"
                ? new EmailService()
                : new SmsService();

            servicio.Send(mensaje);

            var logger = new Logger();
            logger.Log("Notificación enviada.");
        }
    }

    interface INotificationService
    {
        void Send(string message);
    }

    class EmailService : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"Enviando Email: {message}");
        }
    }

    class SmsService : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"Enviando SMS: {message}");
        }
    }

    class Logger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[LOG]: {message}");
        }
    }
}