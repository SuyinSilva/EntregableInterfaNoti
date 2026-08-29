 
 using System;
using NotificadoresApp;
public class TeamsNotificador : INotificador
    {
        public void Enviar()
        {
            Console.WriteLine("Enviando notificación por Microsoft Teams...");
        }
    }