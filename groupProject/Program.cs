using groupProject;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║   Welcome to Online Quiz System        ║");
        Console.WriteLine("║   Ulster University                    ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.WriteLine("\nDefault Admin Login:");
        Console.WriteLine("Username: admin");
        Console.WriteLine("Password: admin123\n");

        QuizSystem system = new QuizSystem();
        system.MainMenu();
    }

}