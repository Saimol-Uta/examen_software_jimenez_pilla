using examen_software_jimenez_pilla.Interfaces;

namespace examen_software_jimenez_pilla.Class;

public class JP_WhatsappNotification : JP_INotifier
{
    public void JP_SendNotification(String Message)
    {
    
        Console.WriteLine("Enviando notificación por Whatsapp al numero: " + Message);

    }
}
