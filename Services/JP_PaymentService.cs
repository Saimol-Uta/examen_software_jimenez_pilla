using examen_software_jimenez_pilla.Interfaces;
namespace examen_software_jimenez_pilla.Services;
public class JP_PaymentService
{
    // SRP : single Responsibility Principle : Orquesta el flujo de un pedido delegando el cobro a JP_IPaymentMethod y el envío de notificaciones a JP_INotifier.
    //      Su responsabilidad única es la coordinación (orquestación) del proceso; la lógica concreta de pago y notificación
    //      permanece en las implementaciones específicas para evitar mezclar responsabilidades.
    // LSP : Liskov Substitution Principle: JP_PaymentService trabaja contra las abstracciones JP_IPaymentMethod y JP_INotifier. Cualquier implementación que
    //      respete esos contratos puede sustituir a otra sin alterar el comportamiento esperado del servicio.
    // DIP : Dependency Inversion Principle:  La clase depende de abstracciones (interfaces) y recibe las dependencias por inyección en el constructor,
    //      lo que facilita la extensibilidad, el desacoplo y las pruebas unitarias.

    private readonly JP_IPaymentMethod _paymentMethod;
    private readonly JP_INotifier _notifier;
    public JP_PaymentService(JP_IPaymentMethod paymentMethod, JP_INotifier notifier)
    {
        _paymentMethod = paymentMethod;
        _notifier = notifier;
    }
    public void JP_ProcessOrder(decimal amount, String Message)
    {
        _paymentMethod.JP_ProcessPayment(amount);
        _notifier.JP_SendNotification(Message);
    }
}
