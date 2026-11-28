using System.Diagnostics;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.Initialize;

/// <summary>
/// Starts the docker containers the test databases run in. The container names, images and
/// published ports all come from the shared <see cref="TestEnvironment"/>.
/// </summary>
public sealed class DockerManager
{
    private readonly Action<string> _log;

    public DockerManager(Action<string> log) => _log = log;

    /// <summary>True when the docker CLI is available on this machine.</summary>
    public static bool IsDockerAvailable()
    {
        try
        {
            var exitCode = RunProcess("docker", ["version", "--format", "{{.Server.Version}}"], out _, out _);
            return exitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Creates the container of an engine if it does not exist yet, and starts it.
    /// A container that is already running is left alone.
    /// </summary>
    public void EnsureStarted(DatabaseEngine engine)
    {
        var container = engine.GetContainerName();
        var image = engine.GetImage();
        var port = engine.GetPort();

        if (ContainerExists(container))
        {
            _log($"  container '{container}' already exists");

            if (ContainerIsRunning(container))
            {
                _log($"  container '{container}' is already running");
                return;
            }

            _log($"  starting container '{container}'...");
            RunProcess("docker", ["start", container], out _, out var startError);

            if (!string.IsNullOrWhiteSpace(startError))
            {
                _log($"  docker start reported: {startError.Trim()}");
            }

            return;
        }

        _log($"  creating container '{container}' from '{image}' on port {port}...");

        var arguments = new List<string>
        {
            "run", "-d",
            "--name", container,
            "-p", $"{port}:{GetContainerPort(engine)}",
            "-e", $"TZ=UTC",
        };

        foreach (var (key, value) in engine.GetDockerEnvironment())
        {
            arguments.Add("-e");
            arguments.Add($"{key}={value}");
        }

        arguments.Add(image);

        var exitCode = RunProcess("docker", arguments, out var output, out var error);

        if (exitCode != 0)
        {
            throw new InvalidOperationException(
                $"Could not create the docker container '{container}'. docker said: {error}{output}");
        }

        _log($"  container '{container}' created");
    }

    /// <summary>Removes the container of an engine, if it exists.</summary>
    public void Remove(DatabaseEngine engine)
    {
        var container = engine.GetContainerName();

        if (!ContainerExists(container))
        {
            return;
        }

        _log($"  removing container '{container}'...");
        RunProcess("docker", ["rm", "-f", container], out _, out _);
    }

    /// <summary>
    /// Waits until the database of the engine accepts connections, or the timeout expires.
    /// </summary>
    /// <remarks>
    /// The docker health status is only used when the image declares a health check; the
    /// official MySQL and Oracle images do not, so the database is probed directly.
    /// </remarks>
    public void WaitForReady(DatabaseEngine engine, TimeSpan timeout)
    {
        var container = engine.GetContainerName();
        var deadline = DateTime.UtcNow + timeout;
        var delay = TimeSpan.FromSeconds(3);

        while (DateTime.UtcNow < deadline)
        {
            if (IsUnhealthy(container))
            {
                throw new InvalidOperationException(
                    $"The docker container '{container}' reported the state 'unhealthy'. " +
                    $"Run 'docker logs {container}' to see why it failed to start.");
            }

            if (CanConnect(engine))
            {
                _log($"  the database of '{container}' accepts connections");
                return;
            }

            Thread.Sleep(delay);
        }

        throw new TimeoutException(
            $"The database of the docker container '{container}' did not accept connections " +
            $"within {timeout.TotalSeconds:0} seconds.");
    }

    /// <summary>True when the container is up but its health check reports a failure.</summary>
    private static bool IsUnhealthy(string container)
    {
        var exitCode = RunProcess("docker", ["inspect", "-f", "{{.State.Health.Status}}", container], out var output, out _);

        return exitCode == 0 && output.Trim() == "unhealthy";
    }

    /// <summary>True when the database of the engine accepts a connection right now.</summary>
    /// <remarks>
    /// The server connection string is used, not the test database one: the test database
    /// is created by the initializer itself, so it does not exist yet at this point.
    /// </remarks>
    private static bool CanConnect(DatabaseEngine engine)
    {
        try
        {
            using var connection = DatabaseInitializer.CreateConnection(engine, TestEnvironment.GetServerConnectionString(engine));
            connection.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static int GetContainerPort(DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => 3306,
        DatabaseEngine.MsSql => 1433,
        DatabaseEngine.PostgreSql => 5432,
        DatabaseEngine.Oracle => 1521,
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    private static bool ContainerExists(string container)
    {
        var exitCode = RunProcess("docker", ["ps", "-a", "-q", "-f", $"name=^{container}$"], out var output, out _);
        return exitCode == 0 && output.Trim().Length > 0;
    }

    private static bool ContainerIsRunning(string container)
    {
        var exitCode = RunProcess("docker", ["ps", "-q", "-f", $"name=^{container}$"], out var output, out _);
        return exitCode == 0 && output.Trim().Length > 0;
    }

    private static int RunProcess(string fileName, IReadOnlyList<string> arguments, out string output, out string error)
        => RunProcess(fileName, arguments, null, out output, out error);

    private static int RunProcess(string fileName, IReadOnlyList<string> arguments, string? workingDirectory, out string output, out string error)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        if (!string.IsNullOrWhiteSpace(workingDirectory))
        {
            startInfo.WorkingDirectory = workingDirectory;
        }

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start '{fileName}'. Is it installed and on the PATH?");

        // Both pipes are drained at the same time: reading one of them to the end while
        // the other fills up its buffer would deadlock the child process.
        var outputBuilder = new System.Text.StringBuilder();
        var errorBuilder = new System.Text.StringBuilder();

        var outputTask = Task.Run(() => outputBuilder.Append(process.StandardOutput.ReadToEnd()));
        var errorTask = Task.Run(() => errorBuilder.Append(process.StandardError.ReadToEnd()));

        process.WaitForExit();
        Task.WaitAll(outputTask, errorTask);

        output = outputBuilder.ToString();
        error = errorBuilder.ToString();

        return process.ExitCode;
    }
}
