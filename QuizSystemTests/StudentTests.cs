using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class StudentTests
    {
        // Test default constructor sets role to Student
        [TestMethod]
        public void Student_DefaultConstructor_SetsRoleToStudent()
        {
            // Arrange & Act
            Student student = new Student();

            // Assert
            Assert.AreEqual("Student", student.Role);
            Assert.AreEqual("active", student.Status);
        }

        // Test custom constructor
        [TestMethod]
        public void Student_CustomConstructor_InheritsFromUser()
        {
            // Arrange
            int expectedId = 2;
            string expectedUsername = "student1";
            string expectedPassword = "pass123";
            string expectedEmail = "student@test.com";
            string expectedStatus = "active";

            // Act
            Student student = new Student(expectedId, expectedUsername, expectedPassword, expectedEmail, expectedStatus);

            // Assert
            Assert.AreEqual(expectedId, student.UserId);
            Assert.AreEqual(expectedUsername, student.Username);
            Assert.AreEqual(expectedPassword, student.Password);
            Assert.AreEqual(expectedEmail, student.Email);
            Assert.AreEqual("Student", student.Role);
            Assert.AreEqual(expectedStatus, student.Status);
        }

        // Test Status property
        [TestMethod]
        public void Student_StatusProperty_GetAndSetCorrectly()
        {
            // Arrange
            Student student = new Student();
            string expectedStatus = "inactive";

            // Act
            student.Status = expectedStatus;

            // Assert
            Assert.AreEqual(expectedStatus, student.Status);
        }

        // Test Result property
        [TestMethod]
        public void Student_ResultProperty_CanStoreResult()
        {
            // Arrange
            Student student = new Student();
            Result result = new Result(1, 8, true, "Good job!");

            // Act
            student.LastResult = result;

            // Assert
            Assert.IsNotNull(student.LastResult);
            Assert.AreEqual(1, student.LastResult.ResultId);
            Assert.AreEqual(8, student.LastResult.Score);
        }

        // Test default Result is null
        [TestMethod]
        public void Student_DefaultResult_IsNull()
        {
            // Arrange & Act
            Student student = new Student();

            // Assert
            Assert.IsNull(student.LastResult);
        }

        // Test Student with inactive status
        [TestMethod]
        public void Student_Constructor_AcceptsInactiveStatus()
        {
            // Arrange & Act
            Student student = new Student(1, "student", "pass", "email@test.com", "inactive");

            // Assert
            Assert.AreEqual("inactive", student.Status);
        }

    }
}
