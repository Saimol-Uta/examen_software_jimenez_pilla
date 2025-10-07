using examen_software_jimenez_pilla.Interfaces;
namespace examen_software_jimenez_pilla.Clases;


public class JP_CardPayment : JP_IPaymentMethod
{
    public JP_CardPayment() {
    }
    public void JP_ProcessPayment(decimal n)
    {
        Console.WriteLine($"Procesando pago con tarjeta de {n} Dolares.");
    }
}

