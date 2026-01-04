using groupProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizSystemTests
{
    [TestClass]
    public class OptionTests
    {
        // Test default constructor
        [TestMethod]
        public void Option_DefaultConstructor_CreatesObjectWithDefaultValues()
        {
            // Arrange & Act
            Option option = new Option();

            // Assert
            Assert.AreEqual(0, option.OptionId);
            Assert.AreEqual("", option.Text);
        }

        // Test custom constructor
        [TestMethod]
        public void Option_CustomConstructor_InitializesAllProperties()
        {
            // Arrange
            int expectedId = 1;
            string expectedText = "Object-Oriented Programming";

            // Act
            Option option = new Option(expectedId, expectedText);

            // Assert
            Assert.AreEqual(expectedId, option.OptionId);
            Assert.AreEqual(expectedText, option.Text);
        }

        // Test OptionId property
        [TestMethod]
        public void Option_OptionIdProperty_GetAndSetCorrectly()
        {
            // Arrange
            Option option = new Option();
            int expectedId = 5;

            // Act
            option.OptionId = expectedId;

            // Assert
            Assert.AreEqual(expectedId, option.OptionId);
        }

        // Test Text property
        [TestMethod]
        public void Option_TextProperty_GetAndSetCorrectly()
        {
            // Arrange
            Option option = new Option();
            string expectedText = "Encapsulation";

            // Act
            option.Text = expectedText;

            // Assert
            Assert.AreEqual(expectedText, option.Text);
        }

        // Test Edit method changes text
        [TestMethod]
        public void Option_EditMethod_UpdatesText()
        {
            // Arrange
            Option option = new Option(1, "Old Text");
            string newText = "New Text";

            // Act
            option.Edit(newText);

            // Assert
            Assert.AreEqual(newText, option.Text);
        }

        // Test option with empty text
        [TestMethod]
        public void Option_TextProperty_AcceptsEmptyString()
        {
            // Arrange
            Option option = new Option();

            // Act
            option.Text = "";

            // Assert
            Assert.AreEqual("", option.Text);
        }
    }
}
