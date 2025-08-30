namespace ChainOfResponsibility
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without Pattern 
            //Doctor doctor1 = new Doctor { Name = "Dr. Vineet", IsAvailable = true };
            //Doctor doctor2 = new Doctor { Name = "Dr. Somesh", IsAvailable = false };
            //Doctor doctor3 = new Doctor { Name = "Dr. Kavin", IsAvailable = true };

            //Patient patient = new Patient { Name = "Sourav Maitra" };

            //doctor1.BookAppointment(patient);
            //doctor2.BookAppointment(patient);
            //doctor3.BookAppointment(patient);
            #endregion

            #region With Pattern
            Doctor doctor1 = new Doctor { Name = "Dr. Vineet", IsAvailable = false };
            Doctor doctor2 = new Doctor { Name = "Dr. Somesh", IsAvailable = false };
            Doctor doctor3 = new Doctor { Name = "Dr. Kavin", IsAvailable = true };

            doctor1.SetNextHandler(doctor2);
            doctor2.SetNextHandler(doctor3);

            Patient patient = new Patient { Name = "Sourav Maitra" };

            doctor1.HandleAppointment(patient);
            #endregion
        }
    }


    #region Without Chain Of Responsibility 
    //public class Doctor
    //{
    //    public string Name { get; set; }
    //    public bool IsAvailable { get; set; }

    //    public void BookAppointment(Patient patient)
    //    {
    //        if (IsAvailable)
    //        {
    //            Console.WriteLine($"Appointment booked with Dr. {Name} for {patient.Name}");
    //        }
    //        else
    //        {
    //            Console.WriteLine($"Dr. {Name} is not available. Please try another doctor.");
    //        }
    //    }
    //}

    //public class Patient
    //{
    //    public string Name { get; set; }
    //}
    #endregion

    #region With Pattern 
    public abstract class DoctorHandler
    {
        protected DoctorHandler _nextHandler;

        public void SetNextHandler(DoctorHandler nextHandler)
        {
            _nextHandler = nextHandler;
        }

        public abstract void HandleAppointment(Patient patient);
    }

    public class Doctor : DoctorHandler
    {
        public string Name { get; set; }
        public bool IsAvailable { get; set; }

        public override void HandleAppointment(Patient patient)
        {
            if (IsAvailable)
            {
                Console.WriteLine($"Appointment booked with Dr. {Name} for {patient.Name}");
            }
            else if (_nextHandler != null)
            {
                _nextHandler.HandleAppointment(patient);
            }
            else
            {
                Console.WriteLine("No available doctors. Please try another time.");
            }
        }
    }

    public class Patient
    {
        public string Name { get; set; }
    }
    #endregion
}
