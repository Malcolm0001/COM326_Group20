using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Student : User
    {
        private string status;
        private Result lastResult;


        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public Result LastResult
        {
            get { return lastResult; }
            set { lastResult = value; }
        } 
        

        public Student(int id, string username, string password, string email, string status)
        : base(id, username, password, email, "Student") // Sets the role in the base class
        {
            this.Status = status;
            this.LastResult = null; // Initialize to null or a default Result object
        }

        public Student() : base()
        {
            this.Status = "";
            this.LastResult = null;
        }

       public void ViewResult()
       {
            try
            {
                if (LastResult != null)
                {
                    Console.WriteLine($"\n========== Quiz Result ==========");
                    Console.WriteLine($"Result ID: {LastResult.ResultId}");
                    Console.WriteLine($"Score: {LastResult.Score}");
                    Console.WriteLine($"Status: {(LastResult.Passed ? "PASSED" : "FAILED")}");
                    Console.WriteLine($"Feedback: {LastResult.Feedback}");
                    Console.WriteLine("=================================\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError displaying questions: {ex.Message}");
            }
        }


    }
}
