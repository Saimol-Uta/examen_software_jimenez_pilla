using examen_software_jimenez_pilla.Class;
using examen_software_jimenez_pilla.Services;

namespace examen_software_jimenez_pilla;

public class Program
{

    public static void Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     PAYMENT PROCESSING SYSTEM - SOLID PRINCIPLES           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");


        // se van a inicializar las varibles que se van ausar en cada clase
        string userEmail = "saimol@gmail.com";
        
        string userPhone = "0967117362";
        
        decimal paymentAmount = 100;

        // se van a inicializar las clases que se van a usar
        var emailNotifier = new JP_EmailNotification();
        var smsNotifier = new JP_SmsNotification();
        var whatsappNotifier = new JP_WhatsappNotification();

        var cardPayment = new JP_CardPayment();
        var cashPayment = new JP_CashPayment();
        var transferPayment = new JP_TransferPayment();

        // se va a usar el servicio 

        var paymentServiceCard = new JP_PaymentService(cardPayment, whatsappNotifier);
        paymentServiceCard.JP_ProcessOrder(paymentAmount, userPhone);


        var paymentServiceTranfer = new JP_PaymentService(transferPayment, emailNotifier);
        paymentServiceTranfer.JP_ProcessOrder(paymentAmount, userEmail);

        var paymentServiceCash = new JP_PaymentService(cashPayment, smsNotifier);
        paymentServiceCash.JP_ProcessOrder(paymentAmount, userPhone);







    }

}
