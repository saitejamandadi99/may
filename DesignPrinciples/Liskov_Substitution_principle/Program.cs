namespace Liskov_Substitution_principle
{

    class BookDelivery
    {
        public string title { get; set; }
        public virtual void GetDeliveryLocations()
        {
            Console.WriteLine("Hyderabad, Bangloare, delhi");
        }

        //here we have a class and methods 
    }

    class HardCoverDelivery : BookDelivery
    {
        public override void GetDeliveryLocations()
        {
            base.GetDeliveryLocations();
        }
    }


    class AudioBookDelivery : BookDelivery
    {
        public override void GetDeliveryLocations()
        {
            throw new Exception("not valid");
        }
    } //here for this class even though the title from book delivery works the delivary locations does not work so we cannot replace the
    //book delivery with this class


    class BookDeliveryLPrincple
    {
        public string title { get; set; }
    }

    class OfflineBooksDelivery : BookDeliveryLPrincple
    {
        public virtual void GetDeliveryLocations()
        {
            Console.WriteLine("Hyderabd, banglore, delhi");
        }
    }

    class  OnlineBooksDelivery : BookDeliveryLPrincple
    {
        public virtual void getSoftware()
        {
            Console.WriteLine("Kindle , Good Reads, etc");
        }
    }

    class HardCoverLiskov : OfflineBooksDelivery
    {
        public override void GetDeliveryLocations()
        {
            base.GetDeliveryLocations();
        }
    }

    class AudioBookLiskov: OnlineBooksDelivery
    {
        public override void getSoftware()
        {
            base.getSoftware();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //L - Liskov substitute principle states that the child class should be able to replace parent class without breaking the code. It breaks the forced polymorphysm
            //without the Liskov subsitute principle 

            //BookDelivery b = new BookDelivery();
            //b.GetDeliveryLocations();

            //BookDelivery h = new HardCoverDelivery();
            //h.GetDeliveryLocations();

            //BookDelivery a = new AudioBookDelivery();
            //a.GetDeliveryLocations(); //here we are going to get an exception or error as we have not implemented this after override


            OfflineBooksDelivery h = new OfflineBooksDelivery();
            h.GetDeliveryLocations();

            OfflineBooksDelivery h1 = new HardCoverLiskov();
            h1.GetDeliveryLocations();

            OnlineBooksDelivery online = new OnlineBooksDelivery();
            online.getSoftware();

            OnlineBooksDelivery audio = new AudioBookLiskov();
            audio.getSoftware();

            //here the child are replacing the 
        }
    }
}
