using System;
using NotificadoresApp;
public class EmailNotificador : INotificador
    {
        public void Enviar()
        {
            Console.WriteLine("Enviando notificación por Email...");
        }
    }