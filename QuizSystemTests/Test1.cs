using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
        }


        // Test default constructor creates object with default values
        [TestMethod]
        public void Result_DefaultConstructor_CreatesObjectWithDefaultValues()
        {
            // Arrange & Act
            Result result = new Result();

            // Assert
            Assert.AreEqual(0, result.ResultId);
            Assert.AreEqual(0, result.Score);
            Assert.IsFalse(result.Passed);
            Assert.AreEqual("", result.Feedback);
        }

        // Test custom constructor initializes all properties correctly
        [TestMethod]
        public void Result_CustomConstructor_InitializesAllProperties()
        {
            // Arrange
            int expectedId = 1001;
            int expectedScore = 8;
            bool expectedPassed = true;
            string expectedFeedback = "Great job!";

            // Act
            Result result = new Result(expectedId, expectedScore, expectedPassed, expectedFeedback);

            // Assert
            Assert.AreEqual(expectedId, result.ResultId);
            Assert.AreEqual(expectedScore, result.Score);
            Assert.AreEqual(expectedPassed, result.Passed);
            Assert.AreEqual(expectedFeedback, result.Feedback);
        }

        // Test ResultId property getter and setter
        [TestMethod]
        public void Result_ResultIdProperty_GetAndSetCorrectly()
        {
            // Arrange
            Result result = new Result();
            int expectedId = 5000;

            // Act
            result.ResultId = expectedId;

            // Assert
            Assert.AreEqual(expectedId, result.ResultId);
        }

        // Test Score property with minimum value (0)
        [TestMethod]
        public void Result_ScoreProperty_AcceptsMinimumValue()
        {
            // Arrange
            Result result = new Result();

            // Act
            result.Score = 0;

            // Assert
            Assert.AreEqual(0, result.Score);
        }

        // Test Score property with maximum value
        [TestMethod]
        public void Result_ScoreProperty_AcceptsMaximumValue()
        {
            // Arrange
            Result result = new Result();
            int maxScore = 100;

            // Act
            result.Score = maxScore;

            // Assert
            Assert.AreEqual(maxScore, result.Score);
        }

        // Test Passed property can be set to true
        [TestMethod]
        public void Result_PassedProperty_CanBeSetToTrue()
        {
            // Arrange
            Result result = new Result();

            // Act
            result.Passed = true;

            // Assert
            Assert.IsTrue(result.Passed);
        }

        // Test Feedback property can store feedback message
        [TestMethod]
        public void Result_FeedbackProperty_StoresMessage()
        {
            // Arrange
            Result result = new Result();
            string feedback = "Excellent work!";

            // Act
            result.Feedback = feedback;

            // Assert
            Assert.AreEqual(feedback, result.Feedback);
        }
    }
}
