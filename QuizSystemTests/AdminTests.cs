using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class AdminTests
    {
        // Test default constructor sets role to Admin
        [TestMethod]
        public void Admin_DefaultConstructor_SetsRoleToAdmin()
        {
            // Arrange & Act
            Admin admin = new Admin();

            // Assert
            Assert.AreEqual("Admin", admin.Role);
        }

        // Test custom constructor inherits from User
        [TestMethod]
        public void Admin_CustomConstructor_InheritsFromUser()
        {
            // Arrange
            int expectedId = 1;
            string expectedUsername = "admin1";
            string expectedPassword = "adminpass";
            string expectedEmail = "admin@test.com";

            // Act
            Admin admin = new Admin(expectedId, expectedUsername, expectedPassword, expectedEmail);

            // Assert
            Assert.AreEqual(expectedId, admin.UserId);
            Assert.AreEqual(expectedUsername, admin.Username);
            Assert.AreEqual(expectedPassword, admin.Password);
            Assert.AreEqual(expectedEmail, admin.Email);
            Assert.AreEqual("Admin", admin.Role);
        }

        // Test LoginDate property
        [TestMethod]
        public void Admin_LoginDateProperty_GetAndSetCorrectly()
        {
            // Arrange
            Admin admin = new Admin();
            DateTime expectedDate = DateTime.Now;

            // Act
            admin.LoginDate = expectedDate;

            // Assert
            Assert.AreEqual(expectedDate, admin.LoginDate);
        }

        

        // Test Admin inherits UpdateProfile from User
        [TestMethod]
        public void Admin_InheritsUpdateProfile_FromUser()
        {
            // Arrange
            Admin admin = new Admin(1, "admin", "pass", "old@test.com");
            string newEmail = "new@test.com";
            string newPassword = "newpass";

            // Act
            admin.UpdateProfile(newEmail, newPassword);

            // Assert
            Assert.AreEqual(newEmail, admin.Email);
            Assert.AreEqual(newPassword, admin.Password);
        }
    }
}
