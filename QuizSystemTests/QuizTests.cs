using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class QuizTests
    {
        // ============================================================
        // CONSTRUCTOR TESTS
        // ============================================================

        /// <summary>
        /// Test that default constructor initializes all properties with default values
        /// Expected: QuizId = 0, Title = "", Description = "", Questions list is empty
        /// </summary>
        [TestMethod]
        public void Quiz_DefaultConstructor_InitializesAllPropertiesWithDefaultValues()
        {
            // Arrange & Act
            Quiz quiz = new Quiz();

            // Assert
            Assert.AreEqual(0, quiz.QuizId, "QuizId should be initialized to 0");
            Assert.AreEqual("", quiz.Title, "Title should be initialized to empty string");
            Assert.AreEqual("", quiz.Description, "Description should be initialized to empty string");
            Assert.IsNotNull(quiz.Category, "Category should not be null");
            Assert.IsNotNull(quiz.Questions, "Questions list should not be null");
            Assert.AreEqual(0, quiz.Questions.Count, "Questions list should be empty");
        }

        /// <summary>
        /// Test that default constructor sets DateCreated to current date/time
        /// Expected: DateCreated is set to approximately now
        /// </summary>
        [TestMethod]
        public void Quiz_DefaultConstructor_SetsDateCreatedToNow()
        {
            // Arrange
            DateTime beforeCreation = DateTime.Now;

            // Act
            Quiz quiz = new Quiz();

            // Assert
            DateTime afterCreation = DateTime.Now;
            Assert.IsTrue(quiz.DateCreated >= beforeCreation && quiz.DateCreated <= afterCreation,
                "DateCreated should be set to current date/time");
        }

        /// <summary>
        /// Test that custom constructor initializes all properties correctly
        /// Expected: All parameters are set to provided values
        /// </summary>
        [TestMethod]
        public void Quiz_CustomConstructor_InitializesAllPropertiesCorrectly()
        {
            // Arrange
            int expectedQuizId = 1;
            string expectedTitle = "OOP Fundamentals";
            string expectedDescription = "Test your OOP knowledge";
            Category expectedCategory = new Category(1, "Programming", "Programming concepts");

            // Act
            Quiz quiz = new Quiz(expectedQuizId, expectedTitle, expectedDescription, expectedCategory);

            // Assert
            Assert.AreEqual(expectedQuizId, quiz.QuizId, "QuizId should match constructor parameter");
            Assert.AreEqual(expectedTitle, quiz.Title, "Title should match constructor parameter");
            Assert.AreEqual(expectedDescription, quiz.Description, "Description should match constructor parameter");
            Assert.AreEqual(expectedCategory.CategoryId, quiz.Category.CategoryId, "Category should match constructor parameter");
            Assert.IsNotNull(quiz.Questions, "Questions list should be initialized");
            Assert.AreEqual(0, quiz.Questions.Count, "Questions list should start empty");
        }

        /// <summary>
        /// Test that custom constructor initializes empty Questions list
        /// Expected: Questions list is not null and has count of 0
        /// </summary>
        [TestMethod]
        public void Quiz_CustomConstructor_InitializesEmptyQuestionsList()
        {
            // Arrange
            Category category = new Category(1, "Test", "Test Category");

            // Act
            Quiz quiz = new Quiz(1, "Test Quiz", "Description", category);

            // Assert
            Assert.IsNotNull(quiz.Questions, "Questions list should not be null");
            Assert.AreEqual(0, quiz.Questions.Count, "Questions list should be empty initially");
        }

        // ============================================================
        // PROPERTY TESTS
        // ============================================================

        /// <summary>
        /// Test that QuizId property can be read but not set externally
        /// Expected: QuizId is read-only from outside the class
        /// </summary>
        [TestMethod]
        public void Quiz_QuizIdProperty_IsReadOnlyExternally()
        {
            // Arrange
            int expectedQuizId = 5;
            Category category = new Category(1, "Test", "Test");

            // Act
            Quiz quiz = new Quiz(expectedQuizId, "Title", "Description", category);
            int actualQuizId = quiz.QuizId;

            // Assert
            Assert.AreEqual(expectedQuizId, actualQuizId, "QuizId should be readable");
            // Note: Cannot test setting externally as it has private setter
        }

        /// <summary>
        /// Test that Title property can be get and set
        /// Expected: Title can be modified after construction
        /// </summary>
        [TestMethod]
        public void Quiz_TitleProperty_CanGetAndSet()
        {
            // Arrange
            Quiz quiz = new Quiz();
            string expectedTitle = "New Quiz Title";

            // Act
            quiz.Title = expectedTitle;
            string actualTitle = quiz.Title;

            // Assert
            Assert.AreEqual(expectedTitle, actualTitle, "Title should be settable and gettable");
        }

        /// <summary>
        /// Test that Description property can be get and set
        /// Expected: Description can be modified after construction
        /// </summary>
        [TestMethod]
        public void Quiz_DescriptionProperty_CanGetAndSet()
        {
            // Arrange
            Quiz quiz = new Quiz();
            string expectedDescription = "This is a new description";

            // Act
            quiz.Description = expectedDescription;
            string actualDescription = quiz.Description;

            // Assert
            Assert.AreEqual(expectedDescription, actualDescription, "Description should be settable and gettable");
        }

        /// <summary>
        /// Test that Category property can be get and set
        /// Expected: Category can be modified after construction
        /// </summary>
        [TestMethod]
        public void Quiz_CategoryProperty_CanGetAndSet()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Category expectedCategory = new Category(2, "Science", "Science topics");

            // Act
            quiz.Category = expectedCategory;
            Category actualCategory = quiz.Category;

            // Assert
            Assert.AreEqual(expectedCategory.CategoryId, actualCategory.CategoryId, "Category should be settable and gettable");
            Assert.AreEqual(expectedCategory.Name, actualCategory.Name, "Category name should match");
        }

        /// <summary>
        /// Test that Questions property can be get and set
        /// Expected: Questions list can be replaced entirely
        /// </summary>
        [TestMethod]
        public void Quiz_QuestionsProperty_CanGetAndSet()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Question> expectedQuestions = new List<Question>
            {
                new Question(1, "Q1", new List<Option>(), "Answer", "Easy"),
                new Question(2, "Q2", new List<Option>(), "Answer", "Medium")
            };

            // Act
            quiz.Questions = expectedQuestions;
            List<Question> actualQuestions = quiz.Questions;

            // Assert
            Assert.AreEqual(2, actualQuestions.Count, "Questions list should have 2 items");
            Assert.AreEqual(expectedQuestions[0].QuestionId, actualQuestions[0].QuestionId, "First question should match");
        }

        /// <summary>
        /// Test that DateCreated property can be get and set
        /// Expected: DateCreated can be modified after construction
        /// </summary>
        [TestMethod]
        public void Quiz_DateCreatedProperty_CanGetAndSet()
        {
            // Arrange
            Quiz quiz = new Quiz();
            DateTime expectedDate = new DateTime(2025, 1, 1);

            // Act
            quiz.DateCreated = expectedDate;
            DateTime actualDate = quiz.DateCreated;

            // Assert
            Assert.AreEqual(expectedDate, actualDate, "DateCreated should be settable and gettable");
        }

        // ============================================================
        // ADD QUESTION METHOD TESTS
        // ============================================================

        /// <summary>
        /// Test that AddQuestion method adds a question to the list
        /// Expected: Questions count increases by 1 and question is in the list
        /// </summary>
        [TestMethod]
        public void Quiz_AddQuestion_AddsQuestionToList()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Question question = new Question(1, "What is OOP?", new List<Option>(), "Answer", "Easy");

            // Act
            quiz.AddQuestion(question);

            // Assert
            Assert.AreEqual(1, quiz.Questions.Count, "Questions count should be 1");
            Assert.AreEqual(question.QuestionId, quiz.Questions[0].QuestionId, "Added question should be in the list");
        }

        /// <summary>
        /// Test that AddQuestion method adds multiple questions
        /// Expected: All questions are added and count is correct
        /// </summary>
        [TestMethod]
        public void Quiz_AddQuestion_AddsMultipleQuestions()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Question question1 = new Question(1, "Question 1", new List<Option>(), "Answer1", "Easy");
            Question question2 = new Question(2, "Question 2", new List<Option>(), "Answer2", "Medium");
            Question question3 = new Question(3, "Question 3", new List<Option>(), "Answer3", "Hard");

            // Act
            quiz.AddQuestion(question1);
            quiz.AddQuestion(question2);
            quiz.AddQuestion(question3);

            // Assert
            Assert.AreEqual(3, quiz.Questions.Count, "Questions count should be 3");
            Assert.AreEqual(1, quiz.Questions[0].QuestionId, "First question ID should be 1");
            Assert.AreEqual(2, quiz.Questions[1].QuestionId, "Second question ID should be 2");
            Assert.AreEqual(3, quiz.Questions[2].QuestionId, "Third question ID should be 3");
        }

        /// <summary>
        /// Test that AddQuestion maintains the order of added questions
        /// Expected: Questions appear in the order they were added
        /// </summary>
        [TestMethod]
        public void Quiz_AddQuestion_MaintainsOrderOfQuestions()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Question firstQuestion = new Question(10, "First", new List<Option>(), "A", "Easy");
            Question secondQuestion = new Question(20, "Second", new List<Option>(), "B", "Easy");
            Question thirdQuestion = new Question(30, "Third", new List<Option>(), "C", "Easy");

            // Act
            quiz.AddQuestion(firstQuestion);
            quiz.AddQuestion(secondQuestion);
            quiz.AddQuestion(thirdQuestion);

            // Assert
            Assert.AreEqual(10, quiz.Questions[0].QuestionId, "First position should have first added question");
            Assert.AreEqual(20, quiz.Questions[1].QuestionId, "Second position should have second added question");
            Assert.AreEqual(30, quiz.Questions[2].QuestionId, "Third position should have third added question");
        }

        // ============================================================
        // REMOVE QUESTION METHOD TESTS
        // ============================================================

        /// <summary>
        /// Test that RemoveQuestion removes the correct question by ID
        /// Expected: Specified question is removed, count decreases by 1
        /// </summary>
        [TestMethod]
        public void Quiz_RemoveQuestion_RemovesCorrectQuestionById()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Question question1 = new Question(1, "Q1", new List<Option>(), "A", "Easy");
            Question question2 = new Question(2, "Q2", new List<Option>(), "B", "Easy");
            quiz.AddQuestion(question1);
            quiz.AddQuestion(question2);

            // Act
            quiz.RemoveQuestion(1);

            // Assert
            Assert.AreEqual(1, quiz.Questions.Count, "Questions count should be 1 after removal");
            Assert.AreEqual(2, quiz.Questions[0].QuestionId, "Remaining question should have ID 2");
        }

        /// <summary>
        /// Test that RemoveQuestion handles non-existent question ID
        /// Expected: No questions are removed, count remains the same
        /// </summary>
        [TestMethod]
        public void Quiz_RemoveQuestion_HandlesNonExistentQuestionId()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Question question = new Question(1, "Q1", new List<Option>(), "A", "Easy");
            quiz.AddQuestion(question);

            // Act
            quiz.RemoveQuestion(999); // Non-existent ID

            // Assert
            Assert.AreEqual(1, quiz.Questions.Count, "Questions count should remain 1");
            Assert.AreEqual(1, quiz.Questions[0].QuestionId, "Original question should still be present");
        }

        /// <summary>
        /// Test that RemoveQuestion works on empty quiz
        /// Expected: No exception thrown, quiz remains empty
        /// </summary>
        [TestMethod]
        public void Quiz_RemoveQuestion_WorksOnEmptyQuiz()
        {
            // Arrange
            Quiz quiz = new Quiz();

            // Act
            quiz.RemoveQuestion(1);

            // Assert
            Assert.AreEqual(0, quiz.Questions.Count, "Questions count should remain 0");
        }

        /// <summary>
        /// Test that RemoveQuestion removes all questions when called multiple times
        /// Expected: All questions can be removed one by one
        /// </summary>
        [TestMethod]
        public void Quiz_RemoveQuestion_CanRemoveAllQuestions()
        {
            // Arrange
            Quiz quiz = new Quiz();
            quiz.AddQuestion(new Question(1, "Q1", new List<Option>(), "A", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", new List<Option>(), "B", "Easy"));
            quiz.AddQuestion(new Question(3, "Q3", new List<Option>(), "C", "Easy"));

            // Act
            quiz.RemoveQuestion(1);
            quiz.RemoveQuestion(2);
            quiz.RemoveQuestion(3);

            // Assert
            Assert.AreEqual(0, quiz.Questions.Count, "All questions should be removed");
        }

        // ============================================================
        // UPDATE QUESTION METHOD TESTS
        // ============================================================

        /// <summary>
        /// Test that UpdateQuestion updates the correct question properties
        /// Expected: Question with matching ID is updated with new values
        /// </summary>
        [TestMethod]
        public void Quiz_UpdateQuestion_UpdatesCorrectQuestion()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> originalOptions = new List<Option> { new Option(1, "Old Option") };
            Question question = new Question(1, "Old Question", originalOptions, "Old Answer", "Easy");
            quiz.AddQuestion(question);

            string newText = "Updated Question";
            List<Option> newOptions = new List<Option> { new Option(1, "New Option") };
            string newAnswer = "New Answer";
            string newDifficulty = "Hard";

            // Act
            quiz.UpdateQuestion(1, newText, newOptions, newAnswer, newDifficulty);

            // Assert
            Assert.AreEqual(newText, quiz.Questions[0].Text, "Question text should be updated");
            Assert.AreEqual(newAnswer, quiz.Questions[0].CorrectAnswer, "Correct answer should be updated");
            Assert.AreEqual(newDifficulty, quiz.Questions[0].Difficulty, "Difficulty should be updated");
            Assert.AreEqual(1, quiz.Questions[0].Options.Count, "Options should be updated");
        }

        /// <summary>
        /// Test that UpdateQuestion handles non-existent question ID
        /// Expected: No questions are modified
        /// </summary>
        [TestMethod]
        public void Quiz_UpdateQuestion_HandlesNonExistentQuestionId()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Question question = new Question(1, "Original Question", new List<Option>(), "Original", "Easy");
            quiz.AddQuestion(question);

            // Act
            quiz.UpdateQuestion(999, "New Text", new List<Option>(), "New Answer", "Hard");

            // Assert
            Assert.AreEqual("Original Question", quiz.Questions[0].Text, "Original question should remain unchanged");
            Assert.AreEqual("Original", quiz.Questions[0].CorrectAnswer, "Original answer should remain unchanged");
        }

        /// <summary>
        /// Test that UpdateQuestion updates only the specified question
        /// Expected: Other questions remain unchanged
        /// </summary>
        [TestMethod]
        public void Quiz_UpdateQuestion_UpdatesOnlySpecifiedQuestion()
        {
            // Arrange
            Quiz quiz = new Quiz();
            quiz.AddQuestion(new Question(1, "Q1", new List<Option>(), "A1", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", new List<Option>(), "A2", "Medium"));
            quiz.AddQuestion(new Question(3, "Q3", new List<Option>(), "A3", "Hard"));

            // Act
            quiz.UpdateQuestion(2, "Updated Q2", new List<Option>(), "Updated A2", "Easy");

            // Assert
            Assert.AreEqual("Q1", quiz.Questions[0].Text, "First question should remain unchanged");
            Assert.AreEqual("Updated Q2", quiz.Questions[1].Text, "Second question should be updated");
            Assert.AreEqual("Q3", quiz.Questions[2].Text, "Third question should remain unchanged");
        }

        // ============================================================
        // CALCULATE SCORE METHOD TESTS
        // ============================================================

        /// <summary>
        /// Test that CalculateScore returns correct score for all correct answers
        /// Expected: Score equals total number of questions
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_ReturnsFullScoreForAllCorrectAnswers()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> options = new List<Option>
            {
                new Option(1, "Correct Answer"),
                new Option(2, "Wrong Answer")
            };

            quiz.AddQuestion(new Question(1, "Q1", options, "Correct Answer", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", options, "Correct Answer", "Easy"));
            quiz.AddQuestion(new Question(3, "Q3", options, "Correct Answer", "Easy"));

            Dictionary<int, string> answers = new Dictionary<int, string>
            {
                { 1, "Correct Answer" },
                { 2, "Correct Answer" },
                { 3, "Correct Answer" }
            };

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(3, score, "Score should be 3 out of 3");
        }

        /// <summary>
        /// Test that CalculateScore returns zero for all wrong answers
        /// Expected: Score equals 0
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_ReturnsZeroForAllWrongAnswers()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> options = new List<Option>
            {
                new Option(1, "Correct Answer"),
                new Option(2, "Wrong Answer")
            };

            quiz.AddQuestion(new Question(1, "Q1", options, "Correct Answer", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", options, "Correct Answer", "Easy"));

            Dictionary<int, string> answers = new Dictionary<int, string>
            {
                { 1, "Wrong Answer" },
                { 2, "Wrong Answer" }
            };

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(0, score, "Score should be 0 out of 2");
        }

        /// <summary>
        /// Test that CalculateScore returns correct score for partial correct answers
        /// Expected: Score reflects number of correct answers
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_ReturnsCorrectScoreForPartialAnswers()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> options = new List<Option>
            {
                new Option(1, "Answer A"),
                new Option(2, "Answer B")
            };

            quiz.AddQuestion(new Question(1, "Q1", options, "Answer A", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", options, "Answer B", "Easy"));
            quiz.AddQuestion(new Question(3, "Q3", options, "Answer A", "Easy"));
            quiz.AddQuestion(new Question(4, "Q4", options, "Answer B", "Easy"));

            Dictionary<int, string> answers = new Dictionary<int, string>
            {
                { 1, "Answer A" },  // Correct
                { 2, "Answer A" },  // Wrong
                { 3, "Answer A" },  // Correct
                { 4, "Answer A" }   // Wrong
            };

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(2, score, "Score should be 2 out of 4");
        }

        /// <summary>
        /// Test that CalculateScore is case-insensitive
        /// Expected: Answers with different case match correctly
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_IsCaseInsensitive()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> options = new List<Option>
            {
                new Option(1, "Object-Oriented Programming"),
                new Option(2, "Other")
            };

            quiz.AddQuestion(new Question(1, "Q1", options, "Object-Oriented Programming", "Easy"));

            Dictionary<int, string> answers = new Dictionary<int, string>
            {
                { 1, "object-oriented programming" }  // Different case
            };

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(1, score, "Score should be 1, case should not matter");
        }

        /// <summary>
        /// Test that CalculateScore handles missing answers (unanswered questions)
        /// Expected: Unanswered questions are counted as wrong
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_HandlesMissingAnswers()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> options = new List<Option>
            {
                new Option(1, "Answer A"),
                new Option(2, "Answer B")
            };

            quiz.AddQuestion(new Question(1, "Q1", options, "Answer A", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", options, "Answer B", "Easy"));
            quiz.AddQuestion(new Question(3, "Q3", options, "Answer A", "Easy"));

            Dictionary<int, string> answers = new Dictionary<int, string>
            {
                { 1, "Answer A" }  // Only answered question 1
                // Questions 2 and 3 are not answered
            };

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(1, score, "Score should be 1 out of 3 (unanswered = wrong)");
        }

        /// <summary>
        /// Test that CalculateScore returns zero for empty quiz
        /// Expected: Score is 0 when there are no questions
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_ReturnsZeroForEmptyQuiz()
        {
            // Arrange
            Quiz quiz = new Quiz();
            Dictionary<int, string> answers = new Dictionary<int, string>();

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(0, score, "Score should be 0 for empty quiz");
        }

        /// <summary>
        /// Test that CalculateScore handles empty answers dictionary
        /// Expected: Score is 0 when no answers are provided
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_HandlesEmptyAnswersDictionary()
        {
            // Arrange
            Quiz quiz = new Quiz();
            quiz.AddQuestion(new Question(1, "Q1", new List<Option>(), "Answer", "Easy"));
            quiz.AddQuestion(new Question(2, "Q2", new List<Option>(), "Answer", "Easy"));

            Dictionary<int, string> answers = new Dictionary<int, string>(); // Empty

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(0, score, "Score should be 0 when no answers provided");
        }

        /// <summary>
        /// Test that CalculateScore with 10 questions (like OOP Fundamentals)
        /// Expected: Correctly calculates score for realistic quiz size
        /// </summary>
        [TestMethod]
        public void Quiz_CalculateScore_WorksWithTenQuestions()
        {
            // Arrange
            Quiz quiz = new Quiz();
            List<Option> options = new List<Option>
            {
                new Option(1, "Correct"),
                new Option(2, "Wrong")
            };

            // Add 10 questions
            for (int i = 1; i <= 10; i++)
            {
                quiz.AddQuestion(new Question(i, $"Question {i}", options, "Correct", "Easy"));
            }

            // Answer 7 correctly, 3 incorrectly (70%)
            Dictionary<int, string> answers = new Dictionary<int, string>();
            for (int i = 1; i <= 10; i++)
            {
                answers[i] = i <= 7 ? "Correct" : "Wrong";
            }

            // Act
            int score = quiz.CalculateScore(answers);

            // Assert
            Assert.AreEqual(7, score, "Score should be 7 out of 10");
        }
    }
}
