namespace AbstractFactoryDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without AFDP
            //// Creating and using Luxury bus, seat, and ticket
            //LuxuryBus luxuryBus = new LuxuryBus();
            //LuxurySeat luxurySeat = new LuxurySeat();
            //LuxuryTicket luxuryTicket = new LuxuryTicket();

            //Console.WriteLine(luxuryBus.GetBusType());
            //Console.WriteLine(luxurySeat.GetSeatType());
            //Console.WriteLine(luxuryTicket.GetTicketDetails());

            //// Creating and using Standard bus, seat, and ticket
            //StandardBus standardBus = new StandardBus();
            //StandardSeat standardSeat = new StandardSeat();
            //StandardTicket standardTicket = new StandardTicket();

            //Console.WriteLine(standardBus.GetBusType());
            //Console.WriteLine(standardSeat.GetSeatType());
            //Console.WriteLine(standardTicket.GetTicketDetails());
            #endregion

            #region Applying AFDP
            IBusFactory luxuryFactory = new LuxuryBusFactory();
            IBus luxuryBus = luxuryFactory.CreateBus();
            ISeat luxurySeat = luxuryFactory.CreateSeat();
            ITicket luxuryTicket = luxuryFactory.CreateTicket();

            Console.WriteLine(luxuryBus.GetBusType());
            Console.WriteLine(luxurySeat.GetSeatType());
            Console.WriteLine(luxuryTicket.GetTicketDetails());

            IBusFactory standardFactory = new StandardBusFactory();
            IBus standardBus = standardFactory.CreateBus();
            ISeat standardSeat = standardFactory.CreateSeat();
            ITicket standardTicket = standardFactory.CreateTicket();

            Console.WriteLine(standardBus.GetBusType());
            Console.WriteLine(standardSeat.GetSeatType());
            Console.WriteLine(standardTicket.GetTicketDetails());
            #endregion
        }
    }

    #region AFDP Without Design Pattern 
    //public class LuxuryBus
    //{
    //    public string GetBusType()
    //    {
    //        return "Luxury Bus";
    //    }
    //}

    //public class StandardBus
    //{
    //    public string GetBusType()
    //    {
    //        return "Standard Bus";
    //    }
    //}


    //public class LuxurySeat
    //{
    //    public string GetSeatType()
    //    {
    //        return "Luxury Seat";
    //    }
    //}


    //public class StandardSeat
    //{
    //    public string GetSeatType()
    //    {
    //        return "Standard Seat";
    //    }
    //}


    //public class LuxuryTicket
    //{
    //    public string GetTicketDetails()
    //    {
    //        return "Luxury Bus Ticket with premium features";
    //    }
    //}


    //public class StandardTicket
    //{
    //    public string GetTicketDetails()
    //    {
    //        return "Standard Bus Ticket with basic features";
    //    }
    //}

    #endregion

    #region Applying AFDP
    #region Define Abstract Products First

    public interface IBus
    {
        string GetBusType();
    }


    public interface ISeat
    {
        string GetSeatType();
    }


    public interface ITicket
    {
        string GetTicketDetails();
    }
    #endregion

    #region Define Concrete Products 

    public class LuxuryBus : IBus
    {
        public string GetBusType()
        {
            return "Luxury Bus";
        }
    }


    public class StandardBus : IBus
    {
        public string GetBusType()
        {
            return "Standard Bus";
        }
    }


    public class LuxurySeat : ISeat
    {
        public string GetSeatType()
        {
            return "Luxury Seat";
        }
    }


    public class StandardSeat : ISeat
    {
        public string GetSeatType()
        {
            return "Standard Seat";
        }
    }


    public class LuxuryTicket : ITicket
    {
        public string GetTicketDetails()
        {
            return "Luxury Bus Ticket with premium features";
        }
    }


    public class StandardTicket : ITicket
    {
        public string GetTicketDetails()
        {
            return "Standard Bus Ticket with basic features";
        }
    }

    #endregion

    #region Define Abstract Factory
    public interface IBusFactory
    {
        IBus CreateBus();
        ISeat CreateSeat();
        ITicket CreateTicket();
    }
    #endregion

    #region Implement Concrete Factory 

    public class LuxuryBusFactory : IBusFactory
    {
        public IBus CreateBus()
        {
            return new LuxuryBus();
        }

        public ISeat CreateSeat()
        {
            return new LuxurySeat();
        }

        public ITicket CreateTicket()
        {
            return new LuxuryTicket();
        }
    }


    public class StandardBusFactory : IBusFactory
    {
        public IBus CreateBus()
        {
            return new StandardBus();
        }

        public ISeat CreateSeat()
        {
            return new StandardSeat();
        }

        public ITicket CreateTicket()
        {
            return new StandardTicket();
        }
    }

    #endregion
    #endregion
}
