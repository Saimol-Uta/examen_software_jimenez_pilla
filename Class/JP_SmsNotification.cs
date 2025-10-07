using examen_software_jimenez_pilla.Interfaces;

namespace examen_software_jimenez_pilla.Class;

public class JP_SmsNotification: JP_INotifier
{
    public void JP_SendNotification(String Message)
    {
    
        Console.WriteLine("Enviando notificación por SMS al Numero: " + Message );
    }
}

