using examen_software_jimenez_pilla.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_software_jimenez_pilla.Clases
{
    public class JP_TransferPayment : JP_IPaymentMethod
    {
        
        public void JP_ProcessPayment(decimal n)
        {
            
            Console.WriteLine($"Procesando pago por transferencia de {n} euros.");

        }
    }
}
