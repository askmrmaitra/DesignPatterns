namespace AdapterDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without Adapter
            //JobPortal jobPortal = new JobPortal();
            //PdfResumeParser pdfParser = new PdfResumeParser();

            //string pdfFilePath = "path/to/resume.pdf";
            //string resumeText = pdfParser.ExtractTextFromPdf(pdfFilePath);

            //jobPortal.ProcessResume(resumeText);
            #endregion

            #region With Adapter Pattern
            ////Decoupled 
            //JobPortal jobPortal = new JobPortal();
            //PdfResumeParser pdfParser = new PdfResumeParser();
            //IResumeAdapter adapter = new PdfToTextAdapter(pdfParser, "path/to/resume.pdf");

            //string resumeText = adapter.GetResumeText();
            //jobPortal.ProcessResume(resumeText);
            #endregion 
        }
    }

    #region Without using Adapter Pattern
    public class JobPortal
    {
        public void ProcessResume(string resumeText)
        {
            // Process the resume text
            Console.WriteLine("Processing resume: " + resumeText);
        }
    }
    public class PdfResumeParser
    {
        public string ExtractTextFromPdf(string pdfFilePath)
        {
            // Extract text from PDF (pseudo-code)
            return "Extracted resume text from PDF.";
        }
    }


    #endregion
    #region Adapter Design Pattern
    public interface IResumeAdapter
    {
        string GetResumeText();
    }

    public class PdfToTextAdapter : IResumeAdapter
    {
        private readonly PdfResumeParser _pdfResumeParser;
        private readonly string _pdfFilePath;

        public PdfToTextAdapter(PdfResumeParser pdfResumeParser, string pdfFilePath)
        {
            _pdfResumeParser = pdfResumeParser;
            _pdfFilePath = pdfFilePath;
        }

        public string GetResumeText()
        {
            return _pdfResumeParser.ExtractTextFromPdf(_pdfFilePath);
        }
    }


    #endregion
}
