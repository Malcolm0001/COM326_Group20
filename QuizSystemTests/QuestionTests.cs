using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class QuestionTests
    {
        // Test default constructor
        [TestMethod]
        public void Question_DefaultConstructor_CreatesObjectWithDefaultValues()
        {
            // Arrange & Act
            Question question = new Question();

            // Assert
            Assert.AreEqual(0, question.QuestionId);
            Assert.AreEqual("", question.Text);
            Assert.IsNotNull(question.Options);
            Assert.AreEqual(0, question.Options.Count);
            Assert.AreEqual("", question.CorrectAnswer);
            Assert.AreEqual("", question.Difficulty);
        }

        // Test custom constructor
        [TestMethod]
        public void Question_CustomConstructor_InitializesAllProperties()
        {
            // Arrange
            int expectedId = 1;
            string expectedText = "What does OOP stand for?";
            List<Option> options = new List<Option>
            {
                new Option(1, "Object-Oriented Programming"),
                new Option(2, "Output Processing")
            };
            string expectedAnswer = "Object-Oriented Programming";
            string expectedDifficulty = "Easy";

            // Act
            Question question = new Question(expectedId, expectedText, options, expectedAnswer, expectedDifficulty);

            // Assert
            Assert.AreEqual(expectedId, question.QuestionId);
            Assert.AreEqual(expectedText, question.Text);
            Assert.AreEqual(2, question.Options.Count);
            Assert.AreEqual(expectedAnswer, question.CorrectAnswer);
            Assert.AreEqual(expectedDifficulty, question.Difficulty);
        }

        // Test QuestionId is read-only
        [TestMethod]
        public void Question_QuestionIdProperty_IsReadOnly()
        {
            // Arrange
            int expectedId = 10;
            Question question = new Question(expectedId, "Test", new List<Option>(), "Answer", "Easy");

            // Act
            int actualId = question.QuestionId;

            // Assert
            Assert.AreEqual(expectedId, actualId);
        }

        // Test Options list can be modified
        [TestMethod]
        public void Question_OptionsProperty_CanBeModified()
        {
            // Arrange
            Question question = new Question();
            Option option = new Option(1, "Test Option");

            // Act
            question.Options.Add(option);

            // Assert
            Assert.AreEqual(1, question.Options.Count);
            Assert.AreEqual("Test Option", question.Options[0].Text);
        }

        // Test UpdateQuestion method
        [TestMethod]
        public void Question_UpdateQuestionMethod_UpdatesAllProperties()
        {
            // Arrange
            Question question = new Question(1, "Old Question", new List<Option>(), "Old Answer", "Easy");
            string newText = "New Question";
            List<Option> newOptions = new List<Option> { new Option(1, "New Option") };
            string newAnswer = "New Answer";
            string newDifficulty = "Hard";

            // Act
            question.UpdateQuestion(newText, newOptions, newAnswer, newDifficulty);

            // Assert
            Assert.AreEqual(newText, question.Text);
            Assert.AreEqual(1, question.Options.Count);
            Assert.AreEqual(newAnswer, question.CorrectAnswer);
            Assert.AreEqual(newDifficulty, question.Difficulty);
        }

        // Test Difficulty levels
        [TestMethod]
        public void Question_DifficultyProperty_AcceptsVariousLevels()
        {
            // Arrange
            Question easyQ = new Question();
            Question mediumQ = new Question();
            Question hardQ = new Question();

            // Act
            easyQ.Difficulty = "Easy";
            mediumQ.Difficulty = "Medium";
            hardQ.Difficulty = "Hard";

            // Assert
            Assert.AreEqual("Easy", easyQ.Difficulty);
            Assert.AreEqual("Medium", mediumQ.Difficulty);
            Assert.AreEqual("Hard", hardQ.Difficulty);
        }
    }
}
