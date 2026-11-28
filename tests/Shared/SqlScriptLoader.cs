namespace SqlNative.Tests.Shared;

/// <summary>
/// Loads the DDL and seed scripts that live next to this file in the shared folder.
/// </summary>
/// <remarks>
/// The scripts are linked into every project as embedded resources, so they are always
/// read from the assembly itself. That keeps the loader independent of the working
/// directory and immune to a stale copy in the output folder.
/// </remarks>
public static class SqlScriptLoader
{
    /// <summary>The folder the .sql files live in, relative to the assembly.</summary>
    public const string ScriptFolder = "Sql";

    /// <summary>
    /// Reads a script from the shared <c>Sql</c> folder.
    /// </summary>
    /// <param name="fileName">The file name, e.g. <c>structure.mysql.sql</c>.</param>
    public static string Load(string fileName)
    {
        var resourceName = FindResourceName(fileName);

        if (resourceName is null)
        {
            throw new FileNotFoundException(
                $"The SQL script '{fileName}' is not embedded in the assembly. " +
                "Make sure the shared 'Sql' folder is linked as an embedded resource.");
        }

        using var stream = typeof(SqlScriptLoader).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"The embedded resource '{resourceName}' could not be read.");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>
    /// Loads a script and splits it into the individual statements it contains.
    /// Comments are dropped, and the statements are separated by a semicolon at the end of a
    /// line, so a statement may safely span several lines.
    /// </summary>
    public static IReadOnlyList<string> LoadStatements(string fileName)
    {
        var sql = Load(fileName);
        return SplitStatements(sql);
    }

    /// <summary>
    /// Finds the embedded resource that holds a script. The resource name is prefixed with
    /// the default namespace of the project, so the file name is matched on its last part.
    /// </summary>
    private static string? FindResourceName(string fileName)
    {
        var assembly = typeof(SqlScriptLoader).Assembly;

        foreach (var name in assembly.GetManifestResourceNames())
        {
            if (name.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase)
                || name.EndsWith("." + fileName.Replace('.', '_'), StringComparison.OrdinalIgnoreCase))
            {
                return name;
            }
        }

        return null;
    }

    /// <summary>
    /// Splits a SQL script into executable statements. Line comments and block comments are
    /// removed, and a statement runs from one semicolon to the next, so a statement may
    /// safely span several lines.
    /// </summary>
    /// <remarks>
    /// A PL/SQL block is kept whole: the semicolons inside it belong to the block, not to
    /// the script. The block ends at the "/" that follows it on a line of its own.
    /// </remarks>
    public static IReadOnlyList<string> SplitStatements(string sql)
    {
        var statements = new List<string>();
        var builder = new System.Text.StringBuilder();
        var inBlockComment = false;
        var inPlSqlBlock = false;

        foreach (var rawLine in sql.Split('\n'))
        {
            var line = rawLine.TrimEnd('\r');

            // Strip a trailing line comment, unless it is inside a string literal.
            line = StripLineComment(line);

            if (inBlockComment)
            {
                var end = line.IndexOf("*/", StringComparison.Ordinal);
                if (end < 0)
                {
                    continue;
                }

                line = line[(end + 2)..];
                inBlockComment = false;
            }

            var blockStart = line.IndexOf("/*", StringComparison.Ordinal);
            while (blockStart >= 0)
            {
                var blockEnd = line.IndexOf("*/", blockStart + 2, StringComparison.Ordinal);
                if (blockEnd < 0)
                {
                    line = line[..blockStart];
                    inBlockComment = true;
                    break;
                }

                line = line[..blockStart] + " " + line[(blockEnd + 2)..];
                blockStart = line.IndexOf("/*", StringComparison.Ordinal);
            }

            var trimmedLine = line.Trim();

            // A lone "/" closes a PL/SQL block. It is a terminator for the client, not
            // part of the statement, so it is dropped. The semicolon that closes the
            // "END" of the block stays, because PL/SQL needs it.
            if (inPlSqlBlock && trimmedLine == "/")
            {
                statements.Add(builder.ToString().Trim());
                builder.Clear();
                inPlSqlBlock = false;
                continue;
            }

            // A PL/SQL block starts with "DECLARE" or "BEGIN" and is closed by its own
            // "END;" — the semicolons inside it are not statement separators.
            if (!inPlSqlBlock && (trimmedLine.StartsWith("DECLARE", StringComparison.OrdinalIgnoreCase)
                                  || trimmedLine.StartsWith("BEGIN", StringComparison.OrdinalIgnoreCase)))
            {
                inPlSqlBlock = true;
                builder.Append(line);
                builder.Append('\n');
                continue;
            }

            if (inPlSqlBlock)
            {
                builder.Append(line);
                builder.Append('\n');
                continue;
            }

            // A semicolon inside a string literal does not end the statement, so the line
            // is scanned character by character instead of being split on ';'.
            foreach (var part in SplitOnStatementEnd(line))
            {
                if (part.Length == 0)
                {
                    continue;
                }

                builder.Append(part);
                builder.Append('\n');
            }

            if (builder.Length > 0 && EndsStatement(builder))
            {
                statements.Add(builder.ToString().Trim());
                builder.Clear();
            }
        }

        var remaining = builder.ToString().Trim();
        if (remaining.Length > 0)
        {
            statements.Add(remaining);
        }

        return statements;
    }

    /// <summary>
    /// Removes the semicolon that closes a PL/SQL block.
    /// </summary>
    private static string TrimTrailingSemicolon(string text)
    {
        var trimmed = text.TrimEnd();

        return trimmed.EndsWith(";", StringComparison.Ordinal)
            ? trimmed[..^1].TrimEnd()
            : trimmed;
    }

    /// <summary>
    /// Splits a line at the semicolons that end a statement. A semicolon inside a quoted
    /// string or inside a quoted identifier does not count.
    /// </summary>
    private static IEnumerable<string> SplitOnStatementEnd(string line)
    {
        var inSingleQuote = false;
        var inDoubleQuote = false;
        var start = 0;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (c == '\'' && !inDoubleQuote)
            {
                inSingleQuote = !inSingleQuote;
                continue;
            }

            if (c == '"' && !inSingleQuote)
            {
                inDoubleQuote = !inDoubleQuote;
                continue;
            }

            if (c == ';' && !inSingleQuote && !inDoubleQuote)
            {
                // The separator is kept, so the caller can tell a complete statement
                // from a fragment that continues on the next line.
                yield return line[start..(i + 1)];
                start = i + 1;
            }
        }

        yield return line[start..];
    }

    /// <summary>
    /// True when the text built so far ends with a statement separator, which means the
    /// statement is complete.
    /// </summary>
    private static bool EndsStatement(System.Text.StringBuilder builder)
    {
        var text = builder.ToString().TrimEnd();

        if (text.Length == 0)
        {
            return true;
        }

        // The separator is the last semicolon that is not inside a literal.
        var inSingleQuote = false;
        var inDoubleQuote = false;
        var lastSeparator = -1;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (c == '\'' && !inDoubleQuote)
            {
                inSingleQuote = !inSingleQuote;
                continue;
            }

            if (c == '"' && !inSingleQuote)
            {
                inDoubleQuote = !inDoubleQuote;
                continue;
            }

            if (c == ';' && !inSingleQuote && !inDoubleQuote)
            {
                lastSeparator = i;
            }
        }

        if (lastSeparator < 0)
        {
            return false;
        }

        // Everything after the last separator must be whitespace only.
        return text[(lastSeparator + 1)..].Trim().Length == 0;
    }

    private static string StripLineComment(string line)
    {
        var inSingleQuote = false;
        var inDoubleQuote = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (c == '\'' && !inDoubleQuote)
            {
                inSingleQuote = !inSingleQuote;
                continue;
            }

            if (c == '"' && !inSingleQuote)
            {
                inDoubleQuote = !inDoubleQuote;
                continue;
            }

            if (!inSingleQuote && !inDoubleQuote && c == '-' && i + 1 < line.Length && line[i + 1] == '-')
            {
                return line[..i];
            }
        }

        return line;
    }
}
