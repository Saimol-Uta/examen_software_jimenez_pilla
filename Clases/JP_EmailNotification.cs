using examen_software_jimenez_pilla.Interfaces;

namespace examen_software_jimenez_pilla.Clases
{
    public class JP_EmailNotification : JP_INotifier
    {
        public void JP_SendNotifier()
        {
        
            Console.WriteLine("Enviando notificación por correo electrónico.");

        }
    }
}
