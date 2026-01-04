using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Quiz
    {
        private int quizId;
        private string title;
        private string description;
        private Category category;
        private List<Question> questions;
        private DateTime dateCreated;

        public int QuizId
        {
            get { return quizId; }
            private set { quizId = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public Category Category
        {
            get { return category; }
            set { category = value; }
        }

        public List<Question> Questions
        {
            get { return questions; }
            set { questions = value; }
        }

        public DateTime DateCreated
        {
            get { return dateCreated; }
            set { dateCreated = value; }
        }

        // Default constructor
        public Quiz()
        {
            this.QuizId = 0;
            this.Title = "";
            this.Description = "";
            this.Category = new Category();
            this.Questions = new List<Question>();
            this.DateCreated = DateTime.Now;
        }

        // Custom constructor
        public Quiz(int quizId, string title, string description, Category category)
        {
            this.QuizId = quizId;
            this.Title = title;
            this.Description = description;
            this.Category = category;
            this.Questions = new List<Question>();
            this.DateCreated = DateTime.Now;
        }

        public void AddQuestion(Question question)
        {
            this.questions.Add(question);
            Console.WriteLine($"\nQuestion added to quiz: {title}");
        }

        public void RemoveQuestion(int questionId)
        {
            Question question = questions.FirstOrDefault(q => q.QuestionId == questionId);
            if (question != null)
            {
                questions.Remove(question);
                Console.WriteLine("\nQuestion removed from quiz successfully.");
            }
            else
            {
                Console.WriteLine("\nQuestion not found.");
            }
        }

        public void UpdateQuestion(int questionId, string text, List<Option> options, string correctAnswer, string difficulty)
        {
            Question question = questions.FirstOrDefault(q => q.QuestionId == questionId);
            if (question != null)
            {
                question.UpdateQuestion(text, options, correctAnswer, difficulty);
            }
            else
            {
                Console.WriteLine("\nQuestion not found.");
            }
        }

        public int CalculateScore(Dictionary<int, string> answers)
        {
            int score = 0;
            foreach (var question in questions)
            {
                if (answers.ContainsKey(question.QuestionId))
                {
                    if (answers[question.QuestionId].Equals(question.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                    {
                        score++;
                    }
                }
            }
            return score;
        }
    }
}
