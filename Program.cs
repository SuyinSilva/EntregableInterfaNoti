// Clase principal
using NotificadoresApp;

class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE NOTIFICACIONES ===");
            Console.WriteLine();

            // Lista de objetos que implementan la interfaz
            List<INotificador> notificadores = new List<INotificador>
            {
                new EmailNotificador(),
                new SmsNotificador(),
                new TeamsNotificador()
            };

            // Polimorfismo
            foreach (INotificador notificador in notificadores)
            {
                notificador.Enviar();
            }

            Console.WriteLine();
            Console.WriteLine("Todas las notificaciones fueron procesadas.");

            Console.ReadKey();
        }
    
}

