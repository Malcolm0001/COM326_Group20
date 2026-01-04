using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Option
    {
        private int optionId;
        private string text;

        public int OptionId
        {
            get { return optionId; }
            set { optionId = value; }
        }

        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        // Default constructor
        public Option()
        {
            this.OptionId = 0;
            this.Text = "";
        }

        // Custom constructor
        public Option(int optionId, string text)
        {
            this.OptionId = optionId;
            this.Text = text;
        }

        public void Edit(string newText)
        {
            this.Text = newText;
            Console.WriteLine("\nOption edited successfully.");
        }

        public void AddOption()
        {
            Console.WriteLine("\nOption added successfully.");
        }

        public void DeleteOption()
        {
            Console.WriteLine("\nOption deleted successfully.");
        }
    }
}
