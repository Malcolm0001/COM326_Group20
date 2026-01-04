using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Admin : User
    {
        private DateTime loginDate;

        public DateTime LoginDate
        {
            get { return loginDate; }
            set { loginDate = value; }
        }

        public Admin(int id, string username, string password, string email)
        : base(id, username, password, email, "Admin") // Sets the role in the base class
        {
            this.loginDate = DateTime.Now; // Set on creation or first login
        }

        // 2. Default Constructor
        public Admin() : base() 
        {
            this.LoginDate = DateTime.Now;
        }

        // Additional Public Methods (Placeholders for core administrative logic)
        public void ManageQuiz()
        {
            Console.WriteLine("Admin: Opening Quiz management menu...");
            // Logic for adding/removing/updating quizzes
        }

        public void ManageStudent()
        {
            Console.WriteLine("Admin: Opening Student management menu...");
            // Logic for adding/removing/updating student accounts
        }
    }
}
