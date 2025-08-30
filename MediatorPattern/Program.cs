namespace MediatorPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Without Pattern
            //var patient = new Patient();
            //patient.BookAppointment();

            // With Pattern
            var gp = new GeneralPractitioner();
            var specialist = new Specialist();
            var consultant = new Consultant();
            var mediator = new AppointmentMediator(gp, specialist, consultant);

            var patient = new Patient(mediator);
            patient.BookAppointment("GP");
            patient.BookAppointment("Specialist");

            Console.ReadKey();
        }
    }
    #region Without Mediator Pattern 
    //// Doctor classes
    //public class GeneralPractitioner
    //{
    //    public void BookAppointment(string patientName)
    //    {
    //        Console.WriteLine($"GP booked an appointment for {patientName}");
    //    }
    //}

    //public class Specialist
    //{
    //    public void BookAppointment(string patientName)
    //    {
    //        Console.WriteLine($"Specialist booked an appointment for {patientName}");
    //    }
    //}

    //public class Consultant
    //{
    //    public void BookAppointment(string patientName)
    //    {
    //        Console.WriteLine($"Consultant booked an appointment for {patientName}");
    //    }
    //}

    ////For Client 
    //public class Patient
    //{
    //    public void BookAppointment()
    //    {
    //        string patientName = "Sourav Maitra";
    //        GeneralPractitioner gp = new GeneralPractitioner();
    //        Specialist specialist = new Specialist();
    //        Consultant consultant = new Consultant();

    //        // Patient has to directly interact with each doctor
    //        gp.BookAppointment(patientName);
    //        specialist.BookAppointment(patientName);
    //        consultant.BookAppointment(patientName);
    //    }
    //}

    #endregion

    #region With Mediator Pattern
    // Mediator Interface
    public interface IAppointmentMediator
    {
        void BookAppointment(string patientName, string doctorType);
    }

    // Concrete Mediator
    public class AppointmentMediator : IAppointmentMediator
    {
        private readonly GeneralPractitioner _gp;
        private readonly Specialist _specialist;
        private readonly Consultant _consultant;

        public AppointmentMediator(GeneralPractitioner gp, Specialist specialist, Consultant consultant)
        {
            _gp = gp;
            _specialist = specialist;
            _consultant = consultant;
        }

        public void BookAppointment(string patientName, string doctorType)
        {
            if (doctorType == "GP")
            {
                _gp.BookAppointment(patientName);
            }
            else if (doctorType == "Specialist")
            {
                _specialist.BookAppointment(patientName);
            }
            else if (doctorType == "Consultant")
            {
                _consultant.BookAppointment(patientName);
            }
        }
    }

    // Doctor classes
    public class GeneralPractitioner
    {
        public void BookAppointment(string patientName)
        {
            Console.WriteLine($"GP booked an appointment for {patientName}");
        }
    }

    public class Specialist
    {
        public void BookAppointment(string patientName)
        {
            Console.WriteLine($"Specialist booked an appointment for {patientName}");
        }
    }

    public class Consultant
    {
        public void BookAppointment(string patientName)
        {
            Console.WriteLine($"Consultant booked an appointment for {patientName}");
        }
    }

    public class Patient
    {
        private readonly IAppointmentMediator _mediator;

        public Patient(IAppointmentMediator mediator)
        {
            _mediator = mediator;
        }

        public void BookAppointment(string doctorType)
        {
            string patientName = "Sourav Maitra";
            _mediator.BookAppointment(patientName, doctorType);
        }
    }
    #endregion
}
