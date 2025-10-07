using examen_software_jimenez_pilla.Interfaces;
namespace examen_software_jimenez_pilla.Class;


//ISP - Principio de Segregación de Interfaces: En esta clase se aplica porque implementa una interfaz específica para notificaciones
//evitando la necesidad de implementar métodos no relacionados. 

//LSP - Principio de Sustitución de Liskov: Esta clase puede sustituir cualquier otra implementación de JP_INotifier sin afectar el comportamiento del sistema.
public class JP_CardPayment : JP_IPaymentMethod
{
    public JP_CardPayment() {
    }
    public void JP_ProcessPayment(decimal n)
    {
        Console.WriteLine($"Procesando pago con tarjeta de {n} Dolares.");
    }
}

