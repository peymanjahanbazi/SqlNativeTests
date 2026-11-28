using SqlNative.Tests.Shared;

namespace SqlNative.Tests.Initialize;

/// <summary>
/// The console application that brings the test databases up:
/// it starts the docker containers, (re-)creates the databases, applies the table
/// structure, inserts the seed data and generates the models with <c>sqlnative-gen</c>.
/// </summary>
internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        Console.WriteLine();
        Console.WriteLine("==============================================");
        Console.WriteLine(" SqlNative test environment initializer");
        Console.WriteLine("==============================================");
        Console.WriteLine();

        var engines = AskForEngines();

        if (engines.Count == 0)
        {
            Console.WriteLine("Nothing selected. Bye.");
            return 0;
        }

        if (!DockerManager.IsDockerAvailable())
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine("Docker is not available on this machine.");
            Console.Error.WriteLine("Start Docker Desktop (or the docker daemon) and run this program again.");
            return 1;
        }

        var repositoryRoot = FindRepositoryRoot();
        var docker = new DockerManager(WriteLine);
        var initializer = new DatabaseInitializer(WriteLine);
        var generator = new ModelGenerator(WriteLine, repositoryRoot);

        var failed = false;

        foreach (var engine in engines)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {engine} " + new string('-', Math.Max(0, 60 - engine.ToString().Length)));

            try
            {
                WriteLine($"initializing {engine} on port {engine.GetPort()}...");

                docker.EnsureStarted(engine);
                docker.WaitForReady(engine, TimeSpan.FromMinutes(10));

                await initializer.InitializeAsync(engine);

                generator.Generate(engine);

                WriteLine($"{engine} is ready.");
            }
            catch (Exception ex)
            {
                failed = true;
                Console.Error.WriteLine();
                Console.Error.WriteLine($"  {engine} failed: {ex.Message}");
                Console.Error.WriteLine();
            }
        }

        Console.WriteLine();

        if (failed)
        {
            Console.Error.WriteLine("One or more engines failed to initialize.");
            return 1;
        }

        Console.WriteLine("All selected engines are ready. Run the test projects now.");
        return 0;
    }

    /// <summary>
    /// Asks which engines should be initialized. The question is asked at runtime, not
    /// through a command line parameter, and the answer is a number, a name or "all".
    /// </summary>
    private static List<DatabaseEngine> AskForEngines()
    {
        while (true)
        {
            Console.WriteLine("Which database engine(s) should be initialized?");
            Console.WriteLine("  1) MySQL");
            Console.WriteLine("  2) SQL Server");
            Console.WriteLine("  3) PostgreSQL");
            Console.WriteLine("  4) Oracle");
            Console.WriteLine("  0) all");
            Console.Write("Your choice (1-4, 0 for all, default 1): ");

            var answer = Console.ReadLine();

            if (answer is null)
            {
                // The input was closed (piped input ran out): fall back to "all".
                return [.. DatabaseEngines.All];
            }

            if (string.IsNullOrWhiteSpace(answer))
            {
                return [DatabaseEngine.MySql];
            }

            if (answer.Trim().Equals("0", StringComparison.Ordinal))
            {
                return [.. DatabaseEngines.All];
            }

            if (DatabaseEngines.TryParse(answer, out var engine))
            {
                return [engine];
            }

            Console.WriteLine($"'{answer}' is not a valid choice. Try again.");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Walks up from the assembly until the folder that holds the solution file is found,
    /// so the generated models land in the right place no matter where the app runs from.
    /// </summary>
    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("*.slnx").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        // Fall back to the current directory when the app runs from the repository root.
        return Directory.GetCurrentDirectory();
    }

    private static void WriteLine(string message) => Console.WriteLine(message);
}
