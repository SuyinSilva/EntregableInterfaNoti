using System;
using NotificadoresApp;

public class SmsNotificador : INotificador
    {
        public void Enviar()
        {
            Console.WriteLine("Enviando notificación por SMS...");
        }
    }
