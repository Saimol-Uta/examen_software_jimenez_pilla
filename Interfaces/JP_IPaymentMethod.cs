namespace examen_software_jimenez_pilla.Interfaces;

// OCP Open/Closed Principle: se aplica al permitir la extensión de métodos de pago sin modificar el código existente.

public interface JP_IPaymentMethod
    {

     void JP_ProcessPayment(decimal n);

    }

