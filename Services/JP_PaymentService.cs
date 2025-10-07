using examen_software_jimenez_pilla.Interfaces;
namespace examen_software_jimenez_pilla.Services;
public class JP_PaymentService
{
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
