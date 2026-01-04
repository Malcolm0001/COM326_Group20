using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class User
    {
        private int userId;
        private string username;
        private string password;
        private string email;
        private string role;

        public int UserId
        {
            get { return userId; }
            private set { userId = value; }

        }

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Role
        {
            get { return role; }
            set { role = value; }

        }

        public User() 
        {
            userId = 0;
            this.Username = "";
            this.Password = "";
            this.Email = "";
            this.role = "";
        }

        public User(int userId, string username, string password, string email, string role)
        {
            this.UserId = userId;
            this.Username = username;
            this.Password = password;
            this.Email = email;
            this.Role = role;
        }

        public void Logout()
        {
            Console.WriteLine($"User {this.Username} logged out.");
            
        }

        public void UpdateProfile(string email, string password)
        {
            this.Email = email;
            this.Password = password;
            Console.WriteLine($"Updating profile for {this.Username}...");
            // Logic to prompt user for new details (email, password, etc.)
        }


    }
}
