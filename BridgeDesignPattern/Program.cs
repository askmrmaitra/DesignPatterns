namespace BridgeDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without Bridge Pattern
            //FullTimeJob fullTimeJob = new FullTimeJob();
            //fullTimeJob.PublishToWebsite();
            //fullTimeJob.PublishToMobileApp();

            //PartTimeJob partTimeJob = new PartTimeJob();
            //partTimeJob.PublishToWebsite();
            //partTimeJob.PublishToMobileApp();
            #endregion

            #region With Bridge
            //IPublishingPlatform websitePlatform = new WebsitePlatform();
            //IPublishingPlatform mobileAppPlatform = new MobileAppPlatform();

            //Job fullTimeJob = new FullTimeJob(websitePlatform);
            //fullTimeJob.Publish();  // Publishing Full-Time Job to Website

            //Job partTimeJob = new PartTimeJob(mobileAppPlatform);
            //partTimeJob.Publish();  // Publishing Part-Time Job to Mobile App

            //// New combination of job type and platform
            //Job anotherFullTimeJob = new FullTimeJob(mobileAppPlatform);
            //anotherFullTimeJob.Publish();  // Publishing Full-Time Job to Mobile App
            #endregion
        }
    }

    #region Without Bridge Pattern
    //// Different job types
    //public class FullTimeJob
    //{
    //    public string GetJobDetails()
    //    {
    //        return "Full-Time Job";
    //    }

    //    public void PublishToWebsite()
    //    {
    //        Console.WriteLine("Publishing Full-Time Job to Website");
    //    }

    //    public void PublishToMobileApp()
    //    {
    //        Console.WriteLine("Publishing Full-Time Job to Mobile App");
    //    }
    //}

    //public class PartTimeJob
    //{
    //    public string GetJobDetails()
    //    {
    //        return "Part-Time Job";
    //    }

    //    public void PublishToWebsite()
    //    {
    //        Console.WriteLine("Publishing Part-Time Job to Website");
    //    }

    //    public void PublishToMobileApp()
    //    {
    //        Console.WriteLine("Publishing Part-Time Job to Mobile App");
    //    }
    //}

    #endregion

    #region With Bridge
    public interface IPublishingPlatform
    {
        void Publish(string jobDetails);
    }

    public class WebsitePlatform : IPublishingPlatform
    {
        public void Publish(string jobDetails)
        {
            Console.WriteLine($"Publishing {jobDetails} to Website");
        }
    }

    public class MobileAppPlatform : IPublishingPlatform
    {
        public void Publish(string jobDetails)
        {
            Console.WriteLine($"Publishing {jobDetails} to Mobile App");
        }
    }
    public abstract class Job
    {
        protected readonly IPublishingPlatform _platform;

        protected Job(IPublishingPlatform platform)
        {
            _platform = platform;
        }

        public abstract void Publish();
    }
    public class FullTimeJob : Job
    {
        public FullTimeJob(IPublishingPlatform platform) : base(platform) { }

        public override void Publish()
        {
            _platform.Publish("Full-Time Job");
        }
    }

    public class PartTimeJob : Job
    {
        public PartTimeJob(IPublishingPlatform platform) : base(platform) { }

        public override void Publish()
        {
            _platform.Publish("Part-Time Job");
        }
    }

    #endregion
}
