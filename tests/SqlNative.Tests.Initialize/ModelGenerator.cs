using System.Diagnostics;
using System.Text;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.Initialize;

/// <summary>
/// Runs the <c>sqlnative-gen</c> tool to produce the strongly typed models for an engine.
/// </summary>
/// <remarks>
/// The tool is the <c>SqlNative.ModelGenerator</c> project of this repository. It is invoked
/// through <c>dotnet run --project</c> so the generator always matches the source in this
/// repository, without requiring the dotnet tool to be installed globally.
/// </remarks>
public sealed class ModelGenerator
{
    private readonly Action<string> _log;
    private readonly string _repositoryRoot;

    public ModelGenerator(Action<string> log, string repositoryRoot)
    {
        _log = log;
        _repositoryRoot = repositoryRoot;
    }

    /// <summary>
    /// Generates the models of an engine into <c>tests/SqlNative.Tests.&lt;Engine&gt;/Models</c>.
    /// </summary>
    /// <returns>The folder the models were written to.</returns>
    public string Generate(DatabaseEngine engine)
    {
        var outputFolder = Path.Combine(_repositoryRoot, engine.GetModelOutputFolder());
        Directory.CreateDirectory(outputFolder);

        var generatorProject = Path.Combine(_repositoryRoot, "src", "SqlNative.ModelGenerator", "SqlNative.ModelGenerator.csproj");
        var arguments = new List<string>
        {
            "run",
            "--project", generatorProject,
            "-f", "net10.0",
            "--no-launch-profile",
            "--",
            "--cs", TestEnvironment.GetConnectionString(engine),
            "--engine", engine.ToGeneratorName(),
            "--folder", outputFolder,
            "--package", engine.GetModelNamespace(),
            "--context", engine.GetContextName(),
        };

        _log($"  running sqlnative-gen (--engine {engine.ToGeneratorName()})...");

        var (exitCode, output, error) = Run(arguments);

        foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            _log("    " + line.TrimEnd());
        }

        if (exitCode != 0)
        {
            throw new InvalidOperationException(
                $"sqlnative-gen failed for {engine} (exit code {exitCode}).{Environment.NewLine}{error}{Environment.NewLine}{output}");
        }

        _log($"  models written to {outputFolder}");
        return outputFolder;
    }

    private (int ExitCode, string Output, string Error) Run(IReadOnlyList<string> arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = _repositoryRoot,
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start 'dotnet'. Is the .NET SDK installed?");

        // The generator writes to both streams; reading them one after the other can deadlock
        // when the child fills the pipe buffer, so both are drained at the same time.
        var outputBuilder = new StringBuilder();
        var errorBuilder = new StringBuilder();

        var outputTask = Task.Run(() => outputBuilder.Append(process.StandardOutput.ReadToEnd()));
        var errorTask = Task.Run(() => errorBuilder.Append(process.StandardError.ReadToEnd()));

        process.WaitForExit();
        Task.WaitAll(outputTask, errorTask);

        return (process.ExitCode, outputBuilder.ToString(), errorBuilder.ToString());
    }
}
