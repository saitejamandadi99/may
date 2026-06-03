using System.Threading.Channels;
using static Open_Close_principle.NotOpenClosePaymentProcessor;

namespace Open_Close_principle
{

    class NotOpenClosePaymentProcessor
    {
        public void PrintPayment()
        {
            if(Console.ReadLine() == "UPI")
            {
                Console.WriteLine("Upi payment running. ");
            }
            else
            {
                Console.WriteLine("Credit payment running");
            }

            //here this is okay but the problem occurs when we are creating some new payment methods and we need to modify the 
            //exising code we need to avoid it to use the open close principle
        }

        //using open close
        public interface IPayments
        {
            void PaymentProcess();
        }

        public class CreditCard : IPayments
        {
            public void PaymentProcess()
            {
                Console.WriteLine("Credit process running");
            }
        }

        public class Upi : IPayments
        {
            public void PaymentProcess()
            {
                Console.WriteLine("Upi Process running");
            }
        }


        public class Payments
        {
            public void Payment(IPayments payment)
            {
                Console.WriteLine("running payment");
                payment.PaymentProcess();
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //open - close states that a class should be open for the extension and closed for the modification 
            //this allows to reduce the testing the application for every new feature added to a class 
            IPayments upi = new Upi();
            Payments p = new Payments();
            p.Payment(upi);

            IPayments credit = new CreditCard();
            p.Payment(credit);

            //here now we are using the o-c principle open for extension and closed for modification 
            //if in feature we need to add a new payment then we inheirt the interface and implement it and then use it with payments class


        }
    }
}
