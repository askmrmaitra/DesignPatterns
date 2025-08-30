namespace ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without Pattern
            //var doctor = new Doctor("Dr. Suchitra");
            //doctor.UpdateSchedule();
            #endregion

            #region With Pattern 
            //var doctor = new Doctor("Dr. Suchitra");

            //var patient1 = new Patient("Sourav Maitra");
            //var patient2 = new Patient("Sumeet Sinha");

            //doctor.Attach(patient1);
            //doctor.Attach(patient2);

            //doctor.UpdateSchedule();
            #endregion
        }
    }

    #region Without Pattern 
    //// Patient classes
    //public class Patient
    //{
    //    public string Name { get; }

    //    public Patient(string name)
    //    {
    //        Name = name;
    //    }

    //    public void Notify(string doctorName, string message)
    //    {
    //        Console.WriteLine($"{Name} has been notified: {doctorName} - {message}");
    //    }
    //}

    //// Doctor class
    //public class Doctor
    //{
    //    public string Name { get; }

    //    public Doctor(string name)
    //    {
    //        Name = name;
    //    }

    //    public void UpdateSchedule()
    //    {
    //        // Notify all patients directly
    //        Patient patient1 = new Patient("Sourav Maitra");
    //        Patient patient2 = new Patient("Sumeet Sinha");

    //        patient1.Notify(Name, "Schedule has been updated.");
    //        patient2.Notify(Name, "Schedule has been updated.");
    //    }
    //}

    #endregion

    #region With Pattern 
    // Observer interface
    public interface IObserver
    {
        void Update(string doctorName, string message);
    }

    // Subject interface
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    // Concrete Observer
    public class Patient : IObserver
    {
        public string Name { get; }

        public Patient(string name)
        {
            Name = name;
        }

        public void Update(string doctorName, string message)
        {
            Console.WriteLine($"{Name} has been notified: {doctorName} - {message}");
        }
    }

    // Concrete Subject
    public class Doctor : ISubject
    {
        public string Name { get; }

        private List<IObserver> _observers = new List<IObserver>();

        public Doctor(string name)
        {
            Name = name;
        }

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update(Name, "Schedule has been updated.");
            }
        }

        public void UpdateSchedule()
        {
            Console.WriteLine($"{Name} has updated the schedule.");
            Notify();
        }
    }
    #endregion
}
