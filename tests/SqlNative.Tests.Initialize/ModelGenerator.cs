using System.Diagnostics;
using System.Text;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.Initialize;

/// <summary>
/// Runs the <c>sqlnative-gen</c> tool to produce the strongly typed models for an engine.
/// </summary>
/// <remarks>
/// The tool is the <c>SqlNative.ModelGenerator</c> dotnet tool. It is invoked as the
/// <c>sqlnative-gen</c> command, so it has to be installed on the machine:
/// <c>dotnet tool install --global SqlNative.ModelGenerator</c>.
/// </remarks>
public sealed class ModelGenerator
{
    /// <summary>The command of the <c>SqlNative.ModelGenerator</c> dotnet tool.</summary>
    private const string ToolCommand = "sqlnative-gen";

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

        var arguments = new List<string>
        {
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
            FileName = ToolCommand,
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
            ?? throw new InvalidOperationException(
                $"Could not start '{ToolCommand}'. Is it installed and on the PATH? " +
                $"Install it with 'dotnet tool install --global SqlNative.ModelGenerator'.");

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
