using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Question
    {
        private int questionId;
        private string text;
        private List<Option> options;
        private string correctAnswer;
        private string difficulty;

        public int QuestionId
        {
            get { return questionId; }
            private set { questionId = value; }
        }

        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        public List<Option> Options
        {
            get { return options; }
            set { options = value; }
        }

        public string CorrectAnswer
        {
            get { return correctAnswer; }
            set { correctAnswer = value; }
        }

        public string Difficulty
        {
            get { return difficulty; }
            set { difficulty = value; }
        }

        // Default constructor
        public Question()
        {
            this.QuestionId = 0;
            this.Text = "";
            this.Options = new List<Option>();
            this.CorrectAnswer = "";
            this.Difficulty = "";
        }

        // Custom constructor
        public Question(int questionId, string text, List<Option> options,
                       string correctAnswer, string difficulty)
        {
            this.QuestionId = questionId;
            this.Text = text;
            this.Options = options;
            this.CorrectAnswer = correctAnswer;
            this.Difficulty = difficulty;
        }

        public void AddQuestion()
        {
            Console.WriteLine("\nQuestion added successfully.");
        }

        public void DeleteQuestion()
        {
            Console.WriteLine("\nQuestion deleted successfully.");
        }

        public void UpdateQuestion(string text, List<Option> options, string correctAnswer, string difficulty)
        {
            this.Text = text;
            this.Options = options;
            this.CorrectAnswer = correctAnswer;
            this.Difficulty = difficulty;
            Console.WriteLine("\nQuestion updated successfully.");
        }
    }
}
