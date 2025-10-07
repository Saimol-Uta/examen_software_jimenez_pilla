using examen_software_jimenez_pilla.Interfaces;

namespace examen_software_jimenez_pilla.Clases;

public class JP_CashPayment : JP_IPaymentMethod
{
    public void JP_ProcessPayment(decimal n)
    {
    
        Console.WriteLine($"Procesando pago en efectivo de {n} Dolares.");

    }
}

