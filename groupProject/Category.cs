using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Category
    {
        private int categoryId;
        private string name;
        private string description;

        public int CategoryId
        {
            get { return categoryId; }
            private set{ categoryId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        // Default constructor
        public Category()
        {
            
            this.Name = "";
            this.Description = "";
        }

        // Custom constructor
        public Category(int categoryId, string name, string description)
        {
            this.CategoryId = categoryId;
            this.Name = name;
            this.Description = description;
        }

        public void Rename(string newName)
        {
            this.name = newName;
            Console.WriteLine($"\nCategory renamed to: {newName}");
        }

        public void UpdateDescription(string newDescription)
        {
            this.description = newDescription;
            Console.WriteLine("\nCategory description updated successfully.");
        }
    }
}
