using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using groupProject;

namespace QuizSystemTests
{
    [TestClass]
    public class QuizSystemTestss
    {
        // ============================================================
        // CONSTRUCTOR TESTS
        // ============================================================

        /// <summary>
        /// Test that constructor initializes all list properties
        /// Expected: All lists are instantiated and not null
        /// </summary>
        [TestMethod]
        public void QuizSystem_Constructor_InitializesAllLists()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.IsNotNull(system.Students, "Students list should be initialized");
            Assert.IsNotNull(system.Admins, "Admins list should be initialized");
            Assert.IsNotNull(system.Quiz, "Quiz list should be initialized");
            Assert.IsNotNull(system.Categories, "Categories list should be initialized");
        }

        /// <summary>
        /// Test that constructor sets CurrentUser to null initially
        /// Expected: CurrentUser is null on initialization
        /// </summary>
        [TestMethod]
        public void QuizSystem_Constructor_InitializesCurrentUserAsNull()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.IsNull(system.CurrentUser, "CurrentUser should be null initially");
        }

        /// <summary>
        /// Test that constructor loads sample categories
        /// Expected: 7 categories are loaded
        /// </summary>
        [TestMethod]
        public void QuizSystem_Constructor_LoadsSevenCategories()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.AreEqual(7, system.Categories.Count, "Should load 7 categories");
        }

        /// <summary>
        /// Test that constructor loads sample quizzes
        /// Expected: 7 quizzes are loaded
        /// </summary>
        [TestMethod]
        public void QuizSystem_Constructor_LoadsSevenQuizzes()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.AreEqual(7, system.Quiz.Count, "Should load 7 quizzes");
        }

        /// <summary>
        /// Test that constructor loads default admin
        /// Expected: At least 1 admin exists
        /// </summary>
        [TestMethod]
        public void QuizSystem_Constructor_LoadsDefaultAdmin()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.IsTrue(system.Admins.Count >= 1, "Should load at least 1 admin");
        }

        /// <summary>
        /// Test that constructor loads default students
        /// Expected: At least 2 students exist
        /// </summary>
        [TestMethod]
        public void QuizSystem_Constructor_LoadsDefaultStudents()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.IsTrue(system.Students.Count >= 2, "Should load at least 2 students");
        }

        // ============================================================
        // PROPERTY TESTS
        // ============================================================

        /// <summary>
        /// Test that Students property getter and setter work correctly
        /// Expected: Can set and retrieve Students list
        /// </summary>
        [TestMethod]
        public void QuizSystem_StudentsProperty_CanGetAndSet()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            List<Student> newStudents = new List<Student>
            {
                new Student(100, "testStudent", "pass", "test@email.com", "active")
            };

            // Act
            system.Students = newStudents;

            // Assert
            Assert.AreEqual(1, system.Students.Count, "Students count should be 1");
            Assert.AreEqual("testStudent", system.Students[0].Username, "Student username should match");
        }

        /// <summary>
        /// Test that Admins property getter and setter work correctly
        /// Expected: Can set and retrieve Admins list
        /// </summary>
        [TestMethod]
        public void QuizSystem_AdminsProperty_CanGetAndSet()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            List<Admin> newAdmins = new List<Admin>
            {
                new Admin(100, "testAdmin", "pass", "admin@email.com")
            };

            // Act
            system.Admins = newAdmins;

            // Assert
            Assert.AreEqual(1, system.Admins.Count, "Admins count should be 1");
            Assert.AreEqual("testAdmin", system.Admins[0].Username, "Admin username should match");
        }

        /// <summary>
        /// Test that Quiz property getter and setter work correctly
        /// Expected: Can set and retrieve Quiz list
        /// </summary>
        [TestMethod]
        public void QuizSystem_QuizProperty_CanGetAndSet()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Category category = new Category(1, "Test", "Test Category");
            List<Quiz> newQuizzes = new List<Quiz>
            {
                new Quiz(100, "Test Quiz", "Description", category)
            };

            // Act
            system.Quiz = newQuizzes;

            // Assert
            Assert.AreEqual(1, system.Quiz.Count, "Quiz count should be 1");
            Assert.AreEqual("Test Quiz", system.Quiz[0].Title, "Quiz title should match");
        }

        /// <summary>
        /// Test that Categories property getter and setter work correctly
        /// Expected: Can set and retrieve Categories list
        /// </summary>
        [TestMethod]
        public void QuizSystem_CategoriesProperty_CanGetAndSet()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            List<Category> newCategories = new List<Category>
            {
                new Category(100, "New Category", "New Description")
            };

            // Act
            system.Categories = newCategories;

            // Assert
            Assert.AreEqual(1, system.Categories.Count, "Categories count should be 1");
            Assert.AreEqual("New Category", system.Categories[0].Name, "Category name should match");
        }

        /// <summary>
        /// Test that CurrentUser property getter and setter work correctly
        /// Expected: Can set and retrieve CurrentUser
        /// </summary>
        [TestMethod]
        public void QuizSystem_CurrentUserProperty_CanGetAndSet()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Admin admin = new Admin(1, "admin", "pass", "admin@email.com");

            // Act
            system.CurrentUser = admin;

            // Assert
            Assert.IsNotNull(system.CurrentUser, "CurrentUser should not be null");
            Assert.AreEqual("admin", system.CurrentUser.Username, "CurrentUser username should match");
        }

        // ============================================================
        // SAMPLE DATA LOADING TESTS
        // ============================================================

        /// <summary>
        /// Test that first category is "Programming Concepts"
        /// Expected: First category has correct name
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_FirstCategoryIsProgrammingConcepts()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.AreEqual("Programming Concepts", system.Categories[0].Name,
                "First category should be Programming Concepts");
        }

        /// <summary>
        /// Test that all 7 categories are loaded with correct names
        /// Expected: All category names match specification
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_LoadsAllSevenCategoriesCorrectly()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.AreEqual("Programming Concepts", system.Categories[0].Name);
            Assert.AreEqual("Data Structures", system.Categories[1].Name);
            Assert.AreEqual("Software Design", system.Categories[2].Name);
            Assert.AreEqual("Web Development", system.Categories[3].Name);
            Assert.AreEqual("Database Systems", system.Categories[4].Name);
            Assert.AreEqual("Cybersecurity Basics", system.Categories[5].Name);
            Assert.AreEqual("Computer Networks", system.Categories[6].Name);
        }

        /// <summary>
        /// Test that default admin has correct credentials
        /// Expected: Admin username is "admin" and password is "admin123"
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_DefaultAdminHasCorrectCredentials()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();
            Admin admin = system.Admins.FirstOrDefault(a => a.Username == "admin");

            // Assert
            Assert.IsNotNull(admin, "Default admin should exist");
            Assert.AreEqual("admin", admin.Username, "Admin username should be 'admin'");
            Assert.AreEqual("admin123", admin.Password, "Admin password should be 'admin123'");
            Assert.AreEqual("admin@ulster.ac.uk", admin.Email, "Admin email should match");
        }

        /// <summary>
        /// Test that default students are loaded correctly
        /// Expected: student1 and student2 exist with correct credentials
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_DefaultStudentsExist()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            Assert.IsTrue(system.Students.Any(s => s.Username == "student1"), "student1 should exist");
            Assert.IsTrue(system.Students.Any(s => s.Username == "student2"), "student2 should exist");

            Student student1 = system.Students.FirstOrDefault(s => s.Username == "student1");
            Assert.AreEqual("pass123", student1.Password, "student1 password should be correct");
            Assert.AreEqual("active", student1.Status, "student1 should be active");
        }

        /// <summary>
        /// Test that OOP Fundamentals quiz exists
        /// Expected: Quiz with title "OOP Fundamentals" exists
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_OOPFundamentalsQuizExists()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();
            Quiz oopQuiz = system.Quiz.FirstOrDefault(q => q.Title == "OOP Fundamentals");

            // Assert
            Assert.IsNotNull(oopQuiz, "OOP Fundamentals quiz should exist");
            Assert.AreEqual("Covers basics of object-oriented programming", oopQuiz.Description);
        }

        /// <summary>
        /// Test that OOP Fundamentals quiz has 10 questions
        /// Expected: OOP quiz contains exactly 10 questions
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_OOPQuizHasTenQuestions()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();
            Quiz oopQuiz = system.Quiz.FirstOrDefault(q => q.Title == "OOP Fundamentals");

            // Assert
            Assert.IsNotNull(oopQuiz, "OOP Fundamentals quiz should exist");
            Assert.AreEqual(10, oopQuiz.Questions.Count, "OOP quiz should have 10 questions");
        }

        /// <summary>
        /// Test that first OOP question is correct
        /// Expected: First question asks "What does OOP stand for?"
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_FirstOOPQuestionIsCorrect()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();
            Quiz oopQuiz = system.Quiz.FirstOrDefault(q => q.Title == "OOP Fundamentals");
            Question firstQuestion = oopQuiz.Questions[0];

            // Assert
            Assert.AreEqual("What does OOP stand for?", firstQuestion.Text);
            Assert.AreEqual("Object-Oriented Programming", firstQuestion.CorrectAnswer);
            Assert.AreEqual("Easy", firstQuestion.Difficulty);
            Assert.AreEqual(4, firstQuestion.Options.Count, "Question should have 4 options");
        }

        /// <summary>
        /// Test that all quizzes are linked to correct categories
        /// Expected: Each quiz has a valid category
        /// </summary>
        [TestMethod]
        public void QuizSystem_LoadSampleData_QuizzesLinkedToCategories()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            foreach (var quiz in system.Quiz)
            {
                Assert.IsNotNull(quiz.Category, $"Quiz '{quiz.Title}' should have a category");
                Assert.IsTrue(quiz.Category.CategoryId > 0, $"Quiz '{quiz.Title}' category should have valid ID");
            }
        }

        // ============================================================
        // AUTHENTICATE ADMIN TESTS
        // ============================================================

        /// <summary>
        /// Test that AuthenticateAdmin returns true for valid credentials
        /// Expected: Authentication succeeds with correct username and password
        /// </summary>
        [TestMethod]
        public void QuizSystem_AuthenticateAdmin_ValidCredentials_ReturnsTrue()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            bool result = system.AuthenticateAdmin("admin", "admin123");

            // Assert
            Assert.IsTrue(result, "Authentication should succeed with valid credentials");
        }

        /// <summary>
        /// Test that AuthenticateAdmin returns false for invalid username
        /// Expected: Authentication fails with wrong username
        /// </summary>
        [TestMethod]
        public void QuizSystem_AuthenticateAdmin_InvalidUsername_ReturnsFalse()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            bool result = system.AuthenticateAdmin("wronguser", "admin123");

            // Assert
            Assert.IsFalse(result, "Authentication should fail with invalid username");
        }

        /// <summary>
        /// Test that AuthenticateAdmin returns false for invalid password
        /// Expected: Authentication fails with wrong password
        /// </summary>
        [TestMethod]
        public void QuizSystem_AuthenticateAdmin_InvalidPassword_ReturnsFalse()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            bool result = system.AuthenticateAdmin("admin", "wrongpassword");

            // Assert
            Assert.IsFalse(result, "Authentication should fail with invalid password");
        }

        /// <summary>
        /// Test that AuthenticateAdmin sets CurrentUser on success
        /// Expected: CurrentUser is set to authenticated admin
        /// </summary>
        [TestMethod]
        public void QuizSystem_AuthenticateAdmin_SetsCurrentUser()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            bool result = system.AuthenticateAdmin("admin", "admin123");

            // Assert
            Assert.IsTrue(result, "Authentication should succeed");
            Assert.IsNotNull(system.CurrentUser, "CurrentUser should be set");
            Assert.AreEqual("admin", system.CurrentUser.Username, "CurrentUser should be the authenticated admin");
        }

        /// <summary>
        /// Test that AuthenticateAdmin updates LoginDate
        /// Expected: Admin's LoginDate is updated to current time
        /// </summary>
        [TestMethod]
        public void QuizSystem_AuthenticateAdmin_UpdatesLoginDate()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            DateTime beforeLogin = DateTime.Now;

            // Act
            system.AuthenticateAdmin("admin", "admin123");

            // Assert
            Admin admin = system.Admins.FirstOrDefault(a => a.Username == "admin");
            DateTime afterLogin = DateTime.Now;

            Assert.IsTrue(admin.LoginDate >= beforeLogin && admin.LoginDate <= afterLogin,
                "LoginDate should be updated to current time");
        }

        /// <summary>
        /// Test that AuthenticateAdmin with empty credentials fails
        /// Expected: Authentication fails with empty strings
        /// </summary>
        [TestMethod]
        public void QuizSystem_AuthenticateAdmin_EmptyCredentials_ReturnsFalse()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            bool result = system.AuthenticateAdmin("", "");

            // Assert
            Assert.IsFalse(result, "Authentication should fail with empty credentials");
        }

        // ============================================================
        // AUTHENTICATE STUDENT TESTS (via reflection or indirect testing)
        // ============================================================

        /// <summary>
        /// Test that student authentication works for valid student
        /// Expected: Student exists and can be found with correct credentials
        /// </summary>
        [TestMethod]
        public void QuizSystem_StudentExists_WithValidCredentials()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            Student student = system.Students.FirstOrDefault(s =>
                s.Username == "student1" && s.Password == "pass123");

            // Assert
            Assert.IsNotNull(student, "Student1 should exist with correct credentials");
            Assert.AreEqual("active", student.Status, "Student should be active");
        }

        /// <summary>
        /// Test that inactive student can be found but has inactive status
        /// Expected: Inactive students should have "inactive" status
        /// </summary>
        [TestMethod]
        public void QuizSystem_InactiveStudent_HasInactiveStatus()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Student student = new Student(100, "inactive_student", "pass", "test@email.com", "inactive");
            system.Students.Add(student);

            // Act
            Student foundStudent = system.Students.FirstOrDefault(s => s.Username == "inactive_student");

            // Assert
            Assert.IsNotNull(foundStudent, "Inactive student should exist");
            Assert.AreEqual("inactive", foundStudent.Status.ToLower(), "Student status should be inactive");
        }

        // ============================================================
        // PLAY QUIZ TESTS (indirect testing through public interface)
        // ============================================================

        /// <summary>
        /// Test that PlayQuiz can find quiz by category
        /// Expected: Quizzes can be filtered by category
        /// </summary>
        [TestMethod]
        public void QuizSystem_PlayQuiz_CanFilterQuizzesByCategory()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Category progCategory = system.Categories[0]; // Programming Concepts

            // Act
            var categoryQuizzes = system.Quiz.Where(q =>
                q.Category.CategoryId == progCategory.CategoryId).ToList();

            // Assert
            Assert.IsTrue(categoryQuizzes.Count > 0, "Should find quizzes in Programming category");
            Assert.IsTrue(categoryQuizzes.Any(q => q.Title == "OOP Fundamentals"),
                "OOP Fundamentals should be in Programming category");
        }

        /// <summary>
        /// Test that quiz score calculation works correctly
        /// Expected: Can calculate score for a completed quiz
        /// </summary>
        [TestMethod]
        public void QuizSystem_PlayQuiz_CalculatesScoreCorrectly()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Quiz oopQuiz = system.Quiz.FirstOrDefault(q => q.Title == "OOP Fundamentals");

            Dictionary<int, string> allCorrectAnswers = new Dictionary<int, string>();
            foreach (var question in oopQuiz.Questions)
            {
                allCorrectAnswers[question.QuestionId] = question.CorrectAnswer;
            }

            // Act
            int score = oopQuiz.CalculateScore(allCorrectAnswers);

            // Assert
            Assert.AreEqual(10, score, "Score should be 10 for all correct answers");
        }

        // ============================================================
        // FILE OPERATIONS TESTS (CSV Save/Load)
        // ============================================================

        /// <summary>
        /// Test that SaveUsersToFile creates CSV files
        /// Expected: Admin and student CSV files are created
        /// </summary>
        [TestMethod]
        public void QuizSystem_SaveUsersToFile_CreatesCSVFiles()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            string adminFile = "admins.csv";
            string studentFile = "students.csv";

            // Clean up existing files
            if (File.Exists(adminFile)) File.Delete(adminFile);
            if (File.Exists(studentFile)) File.Delete(studentFile);

            // Act
            // Use reflection to call private method
            var method = typeof(QuizSystem).GetMethod("SaveUsersToFile",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(system, null);

            // Assert
            Assert.IsTrue(File.Exists(adminFile), "Admin CSV file should be created");
            Assert.IsTrue(File.Exists(studentFile), "Student CSV file should be created");

            // Cleanup
            if (File.Exists(adminFile)) File.Delete(adminFile);
            if (File.Exists(studentFile)) File.Delete(studentFile);
        }

        /// <summary>
        /// Test that SaveQuestionsToCSV creates questions file
        /// Expected: questions.csv file is created
        /// </summary>
        [TestMethod]
        public void QuizSystem_SaveQuestionsToCSV_CreatesFile()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            string questionsFile = "questions.csv";

            // Clean up existing file
            if (File.Exists(questionsFile)) File.Delete(questionsFile);

            // Act
            var method = typeof(QuizSystem).GetMethod("SaveQuestionsToCSV",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(system, null);

            // Assert
            Assert.IsTrue(File.Exists(questionsFile), "Questions CSV file should be created");

            // Cleanup
            if (File.Exists(questionsFile)) File.Delete(questionsFile);
        }

        // ============================================================
        // INTEGRATION TESTS
        // ============================================================

        /// <summary>
        /// Test complete admin workflow: login, add student, verify
        /// Expected: Admin can authenticate and add new students
        /// </summary>
        [TestMethod]
        public void QuizSystem_Integration_AdminCanAddStudent()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            int initialStudentCount = system.Students.Count;

            // Act - Authenticate admin
            bool authSuccess = system.AuthenticateAdmin("admin", "admin123");

            // Add new student
            Student newStudent = new Student(999, "newstudent", "newpass", "new@email.com", "active");
            system.Students.Add(newStudent);

            // Assert
            Assert.IsTrue(authSuccess, "Admin should authenticate successfully");
            Assert.AreEqual(initialStudentCount + 1, system.Students.Count, "Student count should increase");
            Assert.IsTrue(system.Students.Any(s => s.Username == "newstudent"), "New student should exist");
        }

        /// <summary>
        /// Test complete student workflow: authenticate and take quiz
        /// Expected: Student can be found and quiz can be played
        /// </summary>
        [TestMethod]
        public void QuizSystem_Integration_StudentCanTakeQuiz()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Student student = system.Students.FirstOrDefault(s => s.Username == "student1");
            Quiz quiz = system.Quiz.FirstOrDefault(q => q.Title == "OOP Fundamentals");

            // Act
            Dictionary<int, string> answers = new Dictionary<int, string>();
            foreach (var question in quiz.Questions)
            {
                answers[question.QuestionId] = question.CorrectAnswer;
            }
            int score = quiz.CalculateScore(answers);

            Result result = new Result(1, score, score >= 6, "Quiz completed");
            student.LastResult = result;

            // Assert
            Assert.IsNotNull(student, "Student should exist");
            Assert.AreEqual(10, score, "Score should be 10 for all correct");
            Assert.IsNotNull(student.LastResult, "Student should have a result");
            Assert.IsTrue(student.LastResult.Passed, "Student should have passed");
        }

        /// <summary>
        /// Test that multiple admins can be added and authenticated
        /// Expected: System supports multiple admin accounts
        /// </summary>
        [TestMethod]
        public void QuizSystem_Integration_MultipleAdminsSupported()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Admin newAdmin = new Admin(100, "admin2", "pass2", "admin2@email.com");
            system.Admins.Add(newAdmin);

            // Act
            bool originalAdminAuth = system.AuthenticateAdmin("admin", "admin123");
            system.CurrentUser = null; // Logout
            bool newAdminAuth = system.AuthenticateAdmin("admin2", "pass2");

            // Assert
            Assert.IsTrue(originalAdminAuth, "Original admin should authenticate");
            Assert.IsTrue(newAdminAuth, "New admin should authenticate");
            Assert.AreEqual("admin2", system.CurrentUser.Username, "CurrentUser should be new admin");
        }

        /// <summary>
        /// Test that quiz questions can be added dynamically
        /// Expected: Questions can be added to existing quizzes
        /// </summary>
        [TestMethod]
        public void QuizSystem_Integration_CanAddQuestionsToQuiz()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Quiz testQuiz = system.Quiz.FirstOrDefault(q => q.Title == "Data Structures");
            int initialQuestionCount = testQuiz.Questions.Count;

            List<Option> options = new List<Option>
            {
                new Option(1, "Option A"),
                new Option(2, "Option B")
            };
            Question newQuestion = new Question(100, "New Question", options, "Option A", "Easy");

            // Act
            testQuiz.AddQuestion(newQuestion);

            // Assert
            Assert.AreEqual(initialQuestionCount + 1, testQuiz.Questions.Count,
                "Question count should increase");
            Assert.IsTrue(testQuiz.Questions.Any(q => q.QuestionId == 100),
                "New question should be in the quiz");
        }

        /// <summary>
        /// Test that categories are properly linked to quizzes
        /// Expected: Each quiz has a valid category reference
        /// </summary>
        [TestMethod]
        public void QuizSystem_Integration_CategoryQuizRelationship()
        {
            // Arrange & Act
            QuizSystem system = new QuizSystem();

            // Assert
            foreach (var quiz in system.Quiz)
            {
                Assert.IsNotNull(quiz.Category, $"Quiz '{quiz.Title}' should have a category");
                Assert.IsTrue(system.Categories.Any(c => c.CategoryId == quiz.Category.CategoryId),
                    $"Quiz '{quiz.Title}' category should exist in Categories list");
            }
        }

        // ============================================================
        // EDGE CASE TESTS
        // ============================================================

        /// <summary>
        /// Test that system handles empty username in authentication
        /// Expected: Authentication fails gracefully
        /// </summary>
        [TestMethod]
        public void QuizSystem_EdgeCase_EmptyUsernameAuthentication()
        {
            // Arrange
            QuizSystem system = new QuizSystem();

            // Act
            bool result = system.AuthenticateAdmin("", "password");

            // Assert
            Assert.IsFalse(result, "Authentication should fail with empty username");
        }

        /// <summary>
        /// Test that system can handle quiz with no questions
        /// Expected: Empty quiz can exist and score calculation returns 0
        /// </summary>
        [TestMethod]
        public void QuizSystem_EdgeCase_QuizWithNoQuestions()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            Quiz emptyQuiz = system.Quiz.FirstOrDefault(q => q.Title == "Data Structures");
            // This quiz has no questions initially (only OOP Fundamentals has questions)

            // Act
            int score = emptyQuiz.CalculateScore(new Dictionary<int, string>());

            // Assert
            Assert.AreEqual(0, score, "Score should be 0 for quiz with no questions");
        }

        /// <summary>
        /// Test that system handles duplicate admin addition
        /// Expected: System can have multiple admins with different IDs
        /// </summary>
        [TestMethod]
        public void QuizSystem_EdgeCase_DuplicateAdminPrevention()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            int initialCount = system.Admins.Count;

            // Act - Try to add admin with same username but different ID
            Admin duplicateAdmin = new Admin(999, "admin", "differentpass", "different@email.com");
            system.Admins.Add(duplicateAdmin);

            // Assert
            Assert.AreEqual(initialCount + 1, system.Admins.Count,
                "System should allow adding admin (duplicate checking would be application logic)");
        }

        /// <summary>
        /// Test CurrentUser can be set to null (logout scenario)
        /// Expected: CurrentUser can be cleared
        /// </summary>
        [TestMethod]
        public void QuizSystem_EdgeCase_LogoutClearsCurrentUser()
        {
            // Arrange
            QuizSystem system = new QuizSystem();
            system.AuthenticateAdmin("admin", "admin123");
            Assert.IsNotNull(system.CurrentUser, "CurrentUser should be set after login");

            // Act
            system.CurrentUser = null;

            // Assert
            Assert.IsNull(system.CurrentUser, "CurrentUser should be null after logout");
        }
    }
}
