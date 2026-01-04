using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class Result
    {
        private int resultId;
        private int score;
        private bool passed;
        private string feedback;

        public int ResultId
        {
            get { return resultId; }
            set { resultId = value; }
        }

        public int Score
        {
            get { return score; }
            set { score = value; }
        }

        public bool Passed
        {
            get { return passed; }
            set { passed = value; }
        }

        public string Feedback
        {
            get { return feedback; }
            set { feedback = value; }
        }

        // Default constructor
        public Result()
        {
            this.ResultId = 0;
            this.Score = 0;
            this.Passed = false;
            this.Feedback = "";
        }

        // Custom constructor
        public Result(int resultId, int score, bool passed, string feedback)
        {
            this.ResultId = resultId;
            this.Score = score;
            this.Passed = passed;
            this.Feedback = feedback;
        }
    }
}
