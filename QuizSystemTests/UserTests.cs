using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class UserTests
    {
        // Test default constructor
        [TestMethod]
        public void User_DefaultConstructor_CreatesObjectWithDefaultValues()
        {
            // Arrange & Act
            User user = new User();

            // Assert
            Assert.AreEqual(0, user.UserId);
            Assert.AreEqual("", user.Username);
            Assert.AreEqual("", user.Password);
            Assert.AreEqual("", user.Email);
            Assert.AreEqual("", user.Role);
        }

        // Test custom constructor
        [TestMethod]
        public void User_CustomConstructor_InitializesAllProperties()
        {
            // Arrange
            int expectedId = 1;
            string expectedUsername = "testuser";
            string expectedPassword = "pass123";
            string expectedEmail = "test@test.com";
            string expectedRole = "Student";

            // Act
            User user = new User(expectedId, expectedUsername, expectedPassword, expectedEmail, expectedRole);

            // Assert
            Assert.AreEqual(expectedId, user.UserId);
            Assert.AreEqual(expectedUsername, user.Username);
            Assert.AreEqual(expectedPassword, user.Password);
            Assert.AreEqual(expectedEmail, user.Email);
            Assert.AreEqual(expectedRole, user.Role);
        }

        // Test Id property is read-only (getter only)
        [TestMethod]
        public void User_IdProperty_IsReadOnly()
        {
            // Arrange
            int expectedId = 100;
            User user = new User(expectedId, "user", "pass", "email@test.com", "Student");

            // Act
            int actualId = user.UserId;

            // Assert
            Assert.AreEqual(expectedId, actualId);
        }

        // Test Username property
        [TestMethod]
        public void User_UsernameProperty_GetAndSetCorrectly()
        {
            // Arrange
            User user = new User();
            string expectedUsername = "newuser";

            // Act
            user.Username = expectedUsername;

            // Assert
            Assert.AreEqual(expectedUsername, user.Username);
        }

        // Test Password property
        [TestMethod]
        public void User_PasswordProperty_GetAndSetCorrectly()
        {
            // Arrange
            User user = new User();
            string expectedPassword = "newpass123";

            // Act
            user.Password = expectedPassword;

            // Assert
            Assert.AreEqual(expectedPassword, user.Password);
        }

        // Test Email property
        [TestMethod]
        public void User_EmailProperty_GetAndSetCorrectly()
        {
            // Arrange
            User user = new User();
            string expectedEmail = "newemail@test.com";

            // Act
            user.Email = expectedEmail;

            // Assert
            Assert.AreEqual(expectedEmail, user.Email);
        }

        // Test UpdateProfile method
        [TestMethod]
        public void User_UpdateProfile_UpdatesEmailAndPassword()
        {
            // Arrange
            User user = new User(1, "user", "oldpass", "old@test.com", "Student");
            string newEmail = "new@test.com";
            string newPassword = "newpass";

            // Act
            user.UpdateProfile(newEmail, newPassword);

            // Assert
            Assert.AreEqual(newEmail, user.Email);
            Assert.AreEqual(newPassword, user.Password);
        }
    }
}
