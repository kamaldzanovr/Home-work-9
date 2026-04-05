using System;
using HomeTheater.Facade;
using FileSystem.Composite;

class Program
{
    static void Main()
    {
        //тест фасада
        Console.WriteLine("=== ТЕСТ ПАТТЕРНА ФАСАД ===");
        var facade = new HomeTheaterFacade(new TV(), new AudioSystem(), new DVDPlayer(), new GameConsole());
        facade.WatchMovie();
        facade.PlayGame("The Witcher 3");
        facade.EndMovie();

        //тест компоновшика
        Console.WriteLine("\n=== ТЕСТ ПАТТЕРНА КОМПОНОВЩИК ===");
        var root = new Directory("C:");
        var movies = new Directory("Movies");
        var docs = new Directory("Documents");

        root.Add(movies);
        root.Add(docs);

        movies.Add(new File("Inception.mp4", 2500000));
        movies.Add(new File("Interstellar.mkv", 4000000));
        
        docs.Add(new File("Resume.pdf", 150));
        var projects = new Directory("Projects");
        projects.Add(new File("Source.cs", 20));
        docs.Add(projects);

        root.Display(0);
        Console.WriteLine($"\nОбщий размер диска {root.Name}: {root.GetSize()} KB");

        Console.ReadKey();
    }
}