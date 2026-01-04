using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace groupProject
{
    public class QuizSystem
    {
        private List<Student> students;
        private List<Admin> admins;
        private List<Quiz> quiz;
        private List<Category> categories;
        private User currentUser;

        public List<Student> Students
        {
            get { return students; }
            set { students = value; }
        }

        public List<Admin> Admins
        {
            get { return admins; }
            set { admins = value; }
        }

        public List<Quiz> Quiz
        {
            get { return quiz; }
            set { quiz = value; }
        }

        public List<Category> Categories
        {
            get { return categories; }
            set { categories = value; }
        }

        public User CurrentUser
        {
            get { return currentUser; }
            set { currentUser = value; }
        }

        // Constructor
        public QuizSystem()
        {
            this.Students = new List<Student>();
            this.Admins = new List<Admin>();
            this.Quiz = new List<Quiz>();
            this.Categories = new List<Category>();
            this.CurrentUser = null;
            LoadSampleData();
            LoadUsersFromFile();
        }

        private void LoadUsersFromFile()
        {
            try
            {
                string adminFile = "admins.csv";
                string studentFile = "students.csv";

                // Load admins
                if (File.Exists(adminFile))
                {
                    string[] adminLines = File.ReadAllLines(adminFile);
                    for (int i = 1; i < adminLines.Length; i++) // Skip header
                    {
                        string[] parts = adminLines[i].Split(',');
                        if (parts.Length >= 4)
                        {
                            int id = int.Parse(parts[0]);
                            string username = parts[1];
                            string password = parts[2];
                            string email = parts[3];

                            // Check if admin already exists (avoid duplicates)
                            if (!Admins.Any(a => a.UserId == id))
                            {
                                Admins.Add(new Admin(id, username, password, email));
                            }
                        }
                    }
                    Console.WriteLine($"Loaded {adminLines.Length - 1} admin(s) from file.");
                }

                // Load students
                if (File.Exists(studentFile))
                {
                    string[] studentLines = File.ReadAllLines(studentFile);
                    for (int i = 1; i < studentLines.Length; i++) // Skip header
                    {
                        string[] parts = studentLines[i].Split(',');
                        if (parts.Length >= 5)
                        {
                            int id = int.Parse(parts[0]);
                            string username = parts[1];
                            string password = parts[2];
                            string email = parts[3];
                            string status = parts[4];

                            // Check if student already exists (avoid duplicates)
                            if (!Students.Any(s => s.UserId == id))
                            {
                                Students.Add(new Student(id, username, password, email, status));
                            }
                        }
                    }
                    Console.WriteLine($"Loaded {studentLines.Length - 1} student(s) from file.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Note: Could not load users from file: {ex.Message}");
            }
        }

        // Save users to CSV file
        private void SaveUsersToFile()
        {
            try
            {
                // Save admins
                string adminFile = "admins.csv";
                using (StreamWriter writer = new StreamWriter(adminFile))
                {
                    writer.WriteLine("ID,Username,Password,Email");
                    foreach (var admin in Admins)
                    {
                        writer.WriteLine($"{admin.UserId},{admin.Username},{admin.Password},{admin.Email}");
                    }
                }

                // Save students
                string studentFile = "students.csv";
                using (StreamWriter writer = new StreamWriter(studentFile))
                {
                    writer.WriteLine("ID,Username,Password,Email,Status");
                    foreach (var student in Students)
                    {
                        writer.WriteLine($"{student.UserId},{student.Username},{student.Password},{student.Email},{student.Status}");
                    }
                }

                Console.WriteLine("\nUsers saved successfully to files.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError saving users to file: {ex.Message}");
            }
        }

        // Load sample data as per specification
        private void LoadSampleData()
        {
            // Load sample categories
            Categories.Add(new Category(1, "Programming Concepts", "Concepts of object-oriented programming and coding principles"));
            Categories.Add(new Category(2, "Data Structures", "Arrays, lists, stacks, queues, trees, and their applications"));
            Categories.Add(new Category(3, "Software Design", "Design patterns, architecture principles, and system modelling"));
            Categories.Add(new Category(4, "Web Development", "HTML, CSS, JavaScript, and client-server interactions"));
            Categories.Add(new Category(5, "Database Systems", "SQL queries, relational models, normalization, and transactions"));
            Categories.Add(new Category(6, "Cybersecurity Basics", "Encryption, authentication, and common security threats"));
            Categories.Add(new Category(7, "Computer Networks", "Protocols, IP addressing, routing, and network layers"));

            // Load sample admin users
            Admins.Add(new Admin(1, "admin", "admin123", "admin@ulster.ac.uk"));

            // Load sample student users
            Students.Add(new Student(2, "student1", "pass123", "student1@ulster.ac.uk", "active"));
            Students.Add(new Student(3, "student2", "pass456", "student2@ulster.ac.uk", "active"));

            // Create OOP Fundamentals Quiz with all 10 questions from specification
            Category progCategory = Categories[0];
            Quiz oopQuiz = new Quiz(1, "OOP Fundamentals", "Covers basics of object-oriented programming", progCategory);

            // Add all 10 OOP questions as per specification with Option objects
            List<Option> q1Options = new List<Option>
        {
            new Option(1, "Object-Oriented Programming"),
            new Option(2, "Operational Output Processing"),
            new Option(3, "Open Order Protocol"),
            new Option(4, "Overloaded Operator Procedure")
        };
            oopQuiz.AddQuestion(new Question(1, "What does OOP stand for?", q1Options, "Object-Oriented Programming", "Easy"));

            List<Option> q2Options = new List<Option>
        {
            new Option(1, "Encapsulation"),
            new Option(2, "Polymorphism"),
            new Option(3, "Abstraction"),
            new Option(4, "Compilation")
        };
            oopQuiz.AddQuestion(new Question(2, "Which of the following is NOT a core principle of OOP?", q2Options, "Compilation", "Easy"));

            List<Option> q3Options = new List<Option>
        {
            new Option(1, "Binding data and methods"),
            new Option(2, "Inheritance"),
            new Option(3, "Overloading"),
            new Option(4, "Creating objects")
        };
            oopQuiz.AddQuestion(new Question(3, "What is encapsulation in object-oriented programming?", q3Options, "Binding data and methods", "Medium"));

            List<Option> q4Options = new List<Option>
        {
            new Option(1, "extends"),
            new Option(2, "inherits"),
            new Option(3, ":"),
            new Option(4, "base")
        };
            oopQuiz.AddQuestion(new Question(4, "Which keyword is used in C# to inherit a class?", q4Options, ":", "Medium"));

            List<Option> q5Options = new List<Option>
        {
            new Option(1, "To destroy objects"),
            new Option(2, "To initialize objects"),
            new Option(3, "To inherit methods"),
            new Option(4, "To override properties")
        };
            oopQuiz.AddQuestion(new Question(5, "What is the purpose of a constructor in a class?", q5Options, "To initialize objects", "Easy"));

            List<Option> q6Options = new List<Option>
        {
            new Option(1, "Inheritance"),
            new Option(2, "Polymorphism"),
            new Option(3, "Overloading"),
            new Option(4, "Encapsulation")
        };
            oopQuiz.AddQuestion(new Question(6, "Which concept allows multiple methods with the same name but different parameters?", q6Options, "Overloading", "Medium"));

            List<Option> q7Options = new List<Option>
        {
            new Option(1, "System.Object"),
            new Option(2, "BaseClass"),
            new Option(3, "RootClass"),
            new Option(4, "MainClass")
        };
            oopQuiz.AddQuestion(new Question(7, "What is the base class for all classes in C#?", q7Options, "System.Object", "Hard"));

            List<Option> q8Options = new List<Option>
        {
            new Option(1, "Class is an instance, object is a blueprint"),
            new Option(2, "Class is a blueprint, object is an instance"),
            new Option(3, "They are the same"),
            new Option(4, "Object inherits class")
        };
            oopQuiz.AddQuestion(new Question(8, "What is the difference between a class and an object?", q8Options, "Class is a blueprint, object is an instance", "Medium"));

            List<Option> q9Options = new List<Option>
        {
            new Option(1, "public"),
            new Option(2, "private"),
            new Option(3, "protected"),
            new Option(4, "internal")
        };
            oopQuiz.AddQuestion(new Question(9, "Which access modifier makes a member accessible only within its own class?", q9Options, "private", "Easy"));

            List<Option> q10Options = new List<Option>
        {
            new Option(1, "Ability to hide data"),
            new Option(2, "Ability to inherit methods"),
            new Option(3, "Ability to take many forms"),
            new Option(4, "Ability to override constructors")
        };
            oopQuiz.AddQuestion(new Question(10, "What is polymorphism in OOP?", q10Options, "Ability to take many forms", "Medium"));

            Quiz.Add(oopQuiz);

            // Add other sample quizzes from specification
            Quiz.Add(new Quiz(2, "Data Structures", "Focuses on arrays, lists, stacks, queues, trees, and their applications", Categories[1]));
            Quiz.Add(new Quiz(3, "Software Design", "Includes design patterns, architecture principles, and system modelling", Categories[2]));
            Quiz.Add(new Quiz(4, "Web Development", "HTML, CSS, JavaScript, and client-server interactions", Categories[3]));
            Quiz.Add(new Quiz(5, "Database Systems", "SQL queries, relational models, normalization, and transactions", Categories[4]));
            Quiz.Add(new Quiz(6, "Cybersecurity Basics", "Encryption, authentication, and common security threats", Categories[5]));
            Quiz.Add(new Quiz(7, "Computer Networks", "Protocols, IP addressing, routing, and network layers", Categories[6]));
        }

        // Main menu
        public void MainMenu()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n╔════════════════════════════════════════╗");
                    Console.WriteLine("║     Online Quiz System - Main Menu    ║");
                    Console.WriteLine("╚════════════════════════════════════════╝");
                    Console.WriteLine("1. Admin Login");
                    Console.WriteLine("2. Student Login");
                    Console.WriteLine("3. Exit");
                    Console.WriteLine("─────────────────────────────────────────");
                    Console.Write("Select an option (1-3): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AdminLogin();
                            break;
                        case "2":
                            StudentMenu();
                            break;
                        case "3":
                            Console.WriteLine("\nThank you for using the Online Quiz System. Goodbye!");
                            return;
                        default:
                            Console.WriteLine("\nInvalid option. Please select 1, 2, or 3.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
        }

        // Admin authentication
        private void AdminLogin()
        {
            try
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║          Admin Authentication          ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("Username: ");
                string username = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();

                if (AuthenticateAdmin(username, password))
                {
                    AdminMenu();
                }
                else
                {
                    Console.WriteLine("\nAuthentication failed. Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError during authentication: {ex.Message}");
            }
        }



        // Authenticate admin
        public bool AuthenticateAdmin(string username, string password)
        {
            Admin admin = Admins.FirstOrDefault(a => a.Username == username && a.Password == password);
            if (admin != null)
            {
                admin.LoginDate = DateTime.Now;
                CurrentUser = admin;
                Console.WriteLine($"\n✓ Admin '{username}' authenticated successfully!");
                return true;
            }
            return false;
        }

        // Admin menu
        private void AdminMenu()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n╔════════════════════════════════════════╗");
                    Console.WriteLine("║           Admin Menu                   ║");
                    Console.WriteLine("╚════════════════════════════════════════╝");
                    Console.WriteLine("1. Add Quiz Question");
                    Console.WriteLine("2. Remove Quiz Question");
                    Console.WriteLine("3. Update Quiz Question");
                    Console.WriteLine("4. Show All Questions");
                    Console.WriteLine("5. View All Users");
                    Console.WriteLine("6. Add User");
                    Console.WriteLine("7. Remove User");
                    Console.WriteLine("8. Update User");
                    Console.WriteLine("9. Add Category");
                    Console.WriteLine("10. Remove Category");
                    Console.WriteLine("11. Update Category");
                    Console.WriteLine("12. Save Questions to CSV");
                    Console.WriteLine("13. Save all users to file");
                    Console.WriteLine("14. Logout");
                    Console.WriteLine("─────────────────────────────────────────");
                    Console.Write("Select an option (1-13): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddQuizQuestion();
                            break;
                        case "2":
                            RemoveQuizQuestion();
                            break;
                        case "3":
                            UpdateQuizQuestion();
                            break;
                        case "4":
                            ShowAllQuestions();
                            break;
                        case "5":
                            ViewAllUsers();
                            break;
                        case "6":
                            AddUser();
                            break;
                        case "7":
                            RemoveUser();
                            break;
                        case "8":
                            UpdateUser();
                            break;
                        case "9":
                            AddCategory();
                            break;
                        case "10":
                            RemoveCategory();
                            break;
                        case "11":
                            UpdateCategory();
                            break;
                        case "12":
                            SaveQuestionsToCSV();
                            break;
                        case "13":
                            SaveUsersToFile();
                            break;
                        case "14":
                            CurrentUser.Logout();
                            CurrentUser = null;
                            return;
                        default:
                            Console.WriteLine("\nInvalid option. Please select 1-14.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
        }

        // Add quiz question
        private void AddQuizQuestion()
        {
            try
            {
                Console.WriteLine("\n=== Add Quiz Question ===");

                Console.WriteLine("\nAvailable Quizzes:");
                for (int i = 0; i < Quiz.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Quiz[i].Title}");
                }

                Console.Write("\nSelect quiz number: ");
                if (!int.TryParse(Console.ReadLine(), out int quizIndex) || quizIndex < 1 || quizIndex > Quiz.Count)
                {
                    Console.WriteLine("\nInvalid quiz selection.");
                    return;
                }

                Quiz selectedQuiz = Quiz[quizIndex - 1];
                int newQuestionId = selectedQuiz.Questions.Count > 0 ?
                    selectedQuiz.Questions.Max(q => q.QuestionId) + 1 : 1;

                Console.Write("Question text: ");
                string text = Console.ReadLine();

                List<Option> options = new List<Option>();
                Console.WriteLine("Enter 4 options:");
                for (int i = 1; i <= 4; i++)
                {
                    Console.Write($"Option {i}: ");
                    string optionText = Console.ReadLine();
                    options.Add(new Option(i, optionText));
                }

                Console.Write("Correct answer (enter exactly as one of the options): ");
                string correctAnswer = Console.ReadLine();

                Console.Write("Difficulty level (Easy/Medium/Hard): ");
                string difficulty = Console.ReadLine();

                Question newQuestion = new Question(newQuestionId, text, options, correctAnswer, difficulty);
                selectedQuiz.AddQuestion(newQuestion);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError adding question: {ex.Message}");
            }
        }

        // Remove quiz question
        private void RemoveQuizQuestion()
        {
            try
            {
                Console.WriteLine("\n=== Remove Quiz Question ===");

                Console.WriteLine("\nAvailable Quizzes:");
                for (int i = 0; i < Quiz.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Quiz[i].Title}");
                }

                Console.Write("\nSelect quiz number: ");
                if (!int.TryParse(Console.ReadLine(), out int quizIndex) || quizIndex < 1 || quizIndex > Quiz.Count)
                {
                    Console.WriteLine("\nInvalid quiz selection.");
                    return;
                }

                Quiz selectedQuiz = Quiz[quizIndex - 1];

                if (selectedQuiz.Questions.Count == 0)
                {
                    Console.WriteLine("\nNo questions in this quiz.");
                    return;
                }

                Console.WriteLine("\nQuestions in this quiz:");
                foreach (var q in selectedQuiz.Questions)
                {
                    Console.WriteLine($"ID: {q.QuestionId} - {q.Text}");
                }

                Console.Write("\nEnter question ID to remove: ");
                if (!int.TryParse(Console.ReadLine(), out int questionId))
                {
                    Console.WriteLine("\nInvalid question ID.");
                    return;
                }

                selectedQuiz.RemoveQuestion(questionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError removing question: {ex.Message}");
            }
        }

        // Update quiz question
        private void UpdateQuizQuestion()
        {
            try
            {
                Console.WriteLine("\n=== Update Quiz Question ===");

                Console.WriteLine("\nAvailable Quizzes:");
                for (int i = 0; i < Quiz.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Quiz[i].Title}");
                }

                Console.Write("\nSelect quiz number: ");
                if (!int.TryParse(Console.ReadLine(), out int quizIndex) || quizIndex < 1 || quizIndex > Quiz.Count)
                {
                    Console.WriteLine("\nInvalid quiz selection.");
                    return;
                }

                Quiz selectedQuiz = Quiz[quizIndex - 1];

                if (selectedQuiz.Questions.Count == 0)
                {
                    Console.WriteLine("\nNo questions in this quiz.");
                    return;
                }

                Console.WriteLine("\nQuestions in this quiz:");
                foreach (var q in selectedQuiz.Questions)
                {
                    Console.WriteLine($"ID: {q.QuestionId} - {q.Text}");
                }

                Console.Write("\nEnter question ID to update: ");
                if (!int.TryParse(Console.ReadLine(), out int questionId))
                {
                    Console.WriteLine("\nInvalid question ID.");
                    return;
                }

                Console.Write("New question text: ");
                string text = Console.ReadLine();

                List<Option> options = new List<Option>();
                Console.WriteLine("Enter 4 new options:");
                for (int i = 1; i <= 4; i++)
                {
                    Console.Write($"Option {i}: ");
                    string optionText = Console.ReadLine();
                    options.Add(new Option(i, optionText));
                }

                Console.Write("New correct answer: ");
                string correctAnswer = Console.ReadLine();

                Console.Write("New difficulty level: ");
                string difficulty = Console.ReadLine();

                selectedQuiz.UpdateQuestion(questionId, text, options, correctAnswer, difficulty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError updating question: {ex.Message}");
            }
        }

        // Show all questions
        private void ShowAllQuestions()
        {
            try
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║         All Quiz Questions             ║");
                Console.WriteLine("╚════════════════════════════════════════╝");

                foreach (var q in Quiz)
                {
                    Console.WriteLine($"\n--- {q.Title} ---");
                    Console.WriteLine($"Category: {q.Category.Name}");
                    Console.WriteLine($"Total Questions: {q.Questions.Count}");

                    foreach (var question in q.Questions)
                    {
                        Console.WriteLine($"\nQ{question.QuestionId}: {question.Text}");
                        Console.WriteLine($"Difficulty: {question.Difficulty}");
                        Console.WriteLine("Options:");
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            Console.WriteLine($"  {i + 1}. {question.Options[i].Text}");
                        }
                        Console.WriteLine($"Correct Answer: {question.CorrectAnswer}");
                    }
                }
            }
            catch { }
        }

        private void AddUser()
        {
            try
            {
                Console.WriteLine("\n=== Add User ===");
                Console.WriteLine("1. Add Admin");
                Console.WriteLine("2. Add Student");
                Console.Write("Select user type: ");
                string choice = Console.ReadLine();

                Console.Write("Username: ");
                string username = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();

                if (choice == "1")
                {
                    int newId = Admins.Count > 0 ? Admins.Max(a => a.UserId) + 1 : 1;
                    Admin newAdmin = new Admin(newId, username, password, email);
                    Admins.Add(newAdmin);
                    Console.WriteLine("\nAdmin user added successfully.");
                    SaveUsersToFile();
                }
                else if (choice == "2")
                {
                    int newId = Students.Count > 0 ? Students.Max(s => s.UserId) + 1 : 1;
                    Console.Write("Status (active/inactive): ");
                    string status = Console.ReadLine();
                    Student newStudent = new Student(newId, username, password, email, status);
                    Students.Add(newStudent);
                    Console.WriteLine("\nStudent user added successfully.");
                    SaveUsersToFile();
                }
                else
                {
                    Console.WriteLine("\nInvalid user type.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError adding user: {ex.Message}");
            }
        }

        // Remove user
        private void RemoveUser()
        {
            try
            {
                Console.WriteLine("\n=== Remove User ===");
                Console.WriteLine("1. Remove Admin");
                Console.WriteLine("2. Remove Student");
                Console.Write("Select user type: ");
                string choice = Console.ReadLine();

                Console.Write("Enter user ID: ");
                if (!int.TryParse(Console.ReadLine(), out int userId))
                {
                    Console.WriteLine("\nInvalid user ID.");
                    return;
                }

                if (choice == "1")
                {
                    Admin admin = Admins.FirstOrDefault(a => a.UserId == userId);
                    if (admin != null)
                    {
                        Admins.Remove(admin);
                        Console.WriteLine("\nAdmin removed successfully.");
                        SaveUsersToFile();
                    }
                    else
                    {
                        Console.WriteLine("\nAdmin not found.");
                    }
                }
                else if (choice == "2")
                {
                    Student student = Students.FirstOrDefault(s => s.UserId == userId);
                    if (student != null)
                    {
                        Students.Remove(student);
                        Console.WriteLine("\nStudent removed successfully.");
                        SaveUsersToFile();
                    }
                    else
                    {
                        Console.WriteLine("\nStudent not found.");
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid user type.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError removing user: {ex.Message}");
            }
        }

        // Update user
        private void UpdateUser()
        {
            try
            {
                Console.WriteLine("\n=== Update User ===");
                Console.WriteLine("1. Update Admin");
                Console.WriteLine("2. Update Student");
                Console.Write("Select user type: ");
                string choice = Console.ReadLine();

                Console.Write("Enter user ID: ");
                if (!int.TryParse(Console.ReadLine(), out int userId))
                {
                    Console.WriteLine("\nInvalid user ID.");
                    return;
                }

                Console.Write("New email: ");
                string email = Console.ReadLine();
                Console.Write("New password: ");
                string password = Console.ReadLine();

                if (choice == "1")
                {
                    Admin admin = Admins.FirstOrDefault(a => a.UserId == userId);
                    if (admin != null)
                    {
                        admin.UpdateProfile(email, password);
                        SaveUsersToFile();
                    }
                    else
                    {
                        Console.WriteLine("\nAdmin not found.");
                    }
                }
                else if (choice == "2")
                {
                    Student student = Students.FirstOrDefault(s => s.UserId == userId);
                    if (student != null)
                    {
                        student.UpdateProfile(email, password);
                        Console.Write("Update status (active/inactive): ");
                        string status = Console.ReadLine();
                        student.Status = status;
                        SaveUsersToFile();
                    }
                    else
                    {
                        Console.WriteLine("\nStudent not found.");
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid user type.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError updating user: {ex.Message}");
            }
        }

        // Add category
        private void AddCategory()
        {
            try
            {
                Console.WriteLine("\n=== Add Category ===");
                int newId = Categories.Count > 0 ? Categories.Max(c => c.CategoryId) + 1 : 1;

                Console.Write("Category name: ");
                string name = Console.ReadLine();
                Console.Write("Category description: ");
                string description = Console.ReadLine();

                Category newCategory = new Category(newId, name, description);
                Categories.Add(newCategory);
                Console.WriteLine("\nCategory added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError adding category: {ex.Message}");
            }
        }

        // Remove category
        private void RemoveCategory()
        {
            try
            {
                Console.WriteLine("\n=== Remove Category ===");
                Console.WriteLine("\nAvailable Categories:");
                foreach (var cat in Categories)
                {
                    Console.WriteLine($"ID: {cat.CategoryId} - {cat.Name}");
                }

                Console.Write("\nEnter category ID to remove: ");
                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                {
                    Console.WriteLine("\nInvalid category ID.");
                    return;
                }

                Category category = Categories.FirstOrDefault(c => c.CategoryId == categoryId);
                if (category != null)
                {
                    Categories.Remove(category);
                    Console.WriteLine("\nCategory removed successfully.");
                }
                else
                {
                    Console.WriteLine("\nCategory not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError removing category: {ex.Message}");
            }
        }

        // Update category
        private void UpdateCategory()
        {
            try
            {
                Console.WriteLine("\n=== Update Category ===");
                Console.WriteLine("\nAvailable Categories:");
                foreach (var cat in Categories)
                {
                    Console.WriteLine($"ID: {cat.CategoryId} - {cat.Name}");
                }

                Console.Write("\nEnter category ID to update: ");
                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                {
                    Console.WriteLine("\nInvalid category ID.");
                    return;
                }

                Category category = Categories.FirstOrDefault(c => c.CategoryId == categoryId);
                if (category != null)
                {
                    Console.Write("New category name: ");
                    string name = Console.ReadLine();
                    Console.Write("New category description: ");
                    string description = Console.ReadLine();

                    category.Rename(name);
                    category.UpdateDescription(description);
                }
                else
                {
                    Console.WriteLine("\nCategory not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError updating category: {ex.Message}");
            }
        }

        // Save questions to CSV
        private void SaveQuestionsToCSV()
        {
            try
            {
                string fileName = "questions.csv";
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    writer.WriteLine("QuizID,QuizTitle,QuestionID,QuestionText,Options,CorrectAnswer,DifficultyLevel");

                    foreach (var q in Quiz)
                    {
                        foreach (var question in q.Questions)
                        {
                            string options = string.Join("|", question.Options.Select(o => o.Text));
                            writer.WriteLine($"{q.QuizId},{q.Title},{question.QuestionId}," +
                                           $"\"{question.Text}\",\"{options}\"," +
                                           $"\"{question.CorrectAnswer}\",{question.Difficulty}");
                        }
                    }
                }
                Console.WriteLine($"\nQuestions saved successfully to {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError saving questions to CSV: {ex.Message}");
            }
        }

        // Student menu
        private void StudentMenu()
        {
            try
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║       Student Authentication           ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("Username: ");
                string username = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();

                Student student = AuthenticateStudent(username, password);

                if (student != null)
                {
                    StudentMenuOptions(student);
                }
                else
                {
                    Console.WriteLine("\nAuthentication failed. Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError during student authentication: {ex.Message}");
            }
        }

        private Student AuthenticateStudent(string username, string password)
        {
            Student student = Students.FirstOrDefault(s => s.Username == username && s.Password == password);
            if (student != null)
            {
                if (student.Status.ToLower() == "inactive")
                {
                    Console.WriteLine($"\n✗ Account is inactive. Please contact an administrator.");
                    return null;
                }
                CurrentUser = student;
                Console.WriteLine($"\n✓ Student '{username}' authenticated successfully!");
                return student;
            }
            return null;
        }

        private void StudentMenuOptions(Student student)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n╔════════════════════════════════════════╗");
                    Console.WriteLine($"║   Student Menu - {student.Username,-20} ║");
                    Console.WriteLine("╚════════════════════════════════════════╝");
                    Console.WriteLine("1. Play Quiz");
                    Console.WriteLine("2. View My Results");
                    Console.WriteLine("3. Logout");
                    Console.WriteLine("─────────────────────────────────────────");
                    Console.Write("Select an option (1-3): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            PlayQuiz(student);
                            break;
                        case "2":
                            student.ViewResult();
                            break;
                        case "3":
                            student.Logout();
                            CurrentUser = null;
                            return;
                        default:
                            Console.WriteLine("\nInvalid option. Please select 1-3.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
        }

        // Play quiz
        public void PlayQuiz(Student student)
        {
            try
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║         Select Quiz Category           ║");
                Console.WriteLine("╚════════════════════════════════════════╝");

                for (int i = 0; i < Categories.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Categories[i].Name}");
                    Console.WriteLine($"   {Categories[i].Description}");
                }

                Console.Write("\nSelect category number: ");
                if (!int.TryParse(Console.ReadLine(), out int catIndex) || catIndex < 1 || catIndex > categories.Count)
                {
                    Console.WriteLine("\nInvalid category selection.");
                    return;
                }

                Category selectedCategory = categories[catIndex - 1];

                var categoryQuizzes = Quiz.Where(q => q.Category.CategoryId == selectedCategory.CategoryId).ToList();

                if (categoryQuizzes.Count == 0)
                {
                    Console.WriteLine("\nNo quizzes available in this category.");
                    return;
                }

                Console.WriteLine($"\n╔════════════════════════════════════════╗");
                Console.WriteLine($"║    Quizzes in {selectedCategory.Name}");
                Console.WriteLine($"╚════════════════════════════════════════╝");

                for (int i = 0; i < categoryQuizzes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {categoryQuizzes[i].Title}");
                    Console.WriteLine($"   {categoryQuizzes[i].Description}");
                    Console.WriteLine($"   Questions: {categoryQuizzes[i].Questions.Count}");
                }

                Console.Write("\nSelect quiz number: ");
                if (!int.TryParse(Console.ReadLine(), out int quizIndex) || quizIndex < 1 || quizIndex > categoryQuizzes.Count)
                {
                    Console.WriteLine("\nInvalid quiz selection.");
                    return;
                }

                Quiz selectedQuiz = categoryQuizzes[quizIndex - 1];

                if (selectedQuiz.Questions.Count == 0)
                {
                    Console.WriteLine("\nThis quiz has no questions yet.");
                    return;
                }

                Console.WriteLine($"\n╔════════════════════════════════════════╗");
                Console.WriteLine($"║    Starting: {selectedQuiz.Title}");
                Console.WriteLine($"╚════════════════════════════════════════╝");
                Console.WriteLine($"Total Questions: {selectedQuiz.Questions.Count}");
                Console.WriteLine("Answer by entering the option number (1-4)");
                Console.WriteLine("\nPress Enter to begin...");
                Console.ReadLine();

                var answers = new Dictionary<int, string>();

                for (int i = 0; i < selectedQuiz.Questions.Count; i++)
                {
                    Question q = selectedQuiz.Questions[i];
                    Console.WriteLine($"\n─────────────────────────────────────────");
                    Console.WriteLine($"Question {i + 1} of {selectedQuiz.Questions.Count}");
                    Console.WriteLine($"Difficulty: {q.Difficulty}");
                    Console.WriteLine($"\n{q.Text}");

                    for (int j = 0; j < q.Options.Count; j++)
                    {
                        Console.WriteLine($"{j + 1}. {q.Options[j].Text}");
                    }

                    Console.Write("\nYour answer (1-4): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int optionIndex) &&
                        optionIndex > 0 && optionIndex <= q.Options.Count)
                    {
                        answers[q.QuestionId] = q.Options[optionIndex - 1].Text;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Question skipped.");
                    }
                }

                int score = selectedQuiz.CalculateScore(answers);
                int totalQuestions = selectedQuiz.Questions.Count;
                double percentage = (double)score / totalQuestions * 100;
                bool passed = percentage >= 60;

                //Student tempStudent = new Student(0, "Student", "", "", "active");
                Result result = new Result(new Random().Next(1000, 9999), score, passed,
                    passed ? "Great job! You passed the quiz." : "Keep practicing. You'll do better next time.");
                student.LastResult = result;
                student.ViewResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError during quiz: {ex.Message}");
            }
        }

        private void ViewAllUsers()
        {
            try
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║            All System Users            ║");
                Console.WriteLine("╚════════════════════════════════════════╝");

                // Display Admin Users
                Console.WriteLine("\n=== ADMIN USERS ===");
                if (Admins.Count == 0)
                {
                    Console.WriteLine("No admin users found.");
                }
                else
                {
                    Console.WriteLine($"{"ID",-5} {"Username",-15} {"Email",-30} {"Last Login",-20}");
                    Console.WriteLine(new string('-', 70));
                    foreach (var admin in Admins)
                    {
                        Console.WriteLine($"{admin.UserId,-5} {admin.Username,-15} {admin.Email,-30} {admin.LoginDate.ToString("yyyy-MM-dd HH:mm"),-20}");
                    }
                }

                // Display Student Users
                Console.WriteLine("\n=== STUDENT USERS ===");
                if (Students.Count == 0)
                {
                    Console.WriteLine("No student users found.");
                }
                else
                {
                    Console.WriteLine($"{"ID",-5} {"Username",-15} {"Email",-30} {"Status",-10}");
                    Console.WriteLine(new string('-', 60));
                    foreach (var student in Students)
                    {
                        Console.WriteLine($"{student.UserId,-5} {student.Username,-15} {student.Email,-30} {student.Status,-10}");
                    }
                }

                Console.WriteLine($"\nTotal Users: {Admins.Count + Students.Count} (Admins: {Admins.Count}, Students: {Students.Count})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError displaying users: {ex.Message}");
            }
        }
    }
}

