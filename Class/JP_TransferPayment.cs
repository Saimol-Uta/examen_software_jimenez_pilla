using examen_software_jimenez_pilla.Interfaces;

namespace examen_software_jimenez_pilla.Class;

public class JP_TransferPayment : JP_IPaymentMethod
{
    
    public void JP_ProcessPayment(decimal n)
    {
        
        Console.WriteLine($"Procesando pago por transferencia de {n} Dolares.");

    }
}
