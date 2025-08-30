namespace Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without Singleton Pattern
            //Logger logger1 = new Logger();
            //logger1.Log("Message 1");

            //Logger logger2 = new Logger();
            //logger2.Log("Message 2");

            //Logger logger3 = new Logger();
            //logger3.Log("Message 3");
            #endregion

            #region With Singleton Pattern
            //Logger logger1 = Logger.Instance;
            //logger1.Log("Message 1");

            //Logger logger2 = Logger.Instance;
            //logger2.Log("Message 2");

            //Logger logger3 = Logger.Instance;
            //logger3.Log("Message 3");
            #endregion


            Console.ReadKey();
        }
    }
    #region Without SDE
    public class Logger
    {
        public Logger()
        {
            Console.WriteLine("Logger instance created.");
        }
        public void Log(string message)
        {
            Console.WriteLine($"Logging: {message}");
        }
        //}
        #endregion

        #region Design with Singleton Pattern
        public class Logger
    {
        private static Logger _instance;

        // Private constructor prevents instantiation from outside the class
        private Logger()
        {
            Console.WriteLine("Logger instance created.");
        }

        // Property to provide access to the single instance
        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Logger();
                }
                return _instance;
            }
        }

        public void Log(string message)
        {
            Console.WriteLine("Log: " + message);
        }
    }

    #endregion


}
