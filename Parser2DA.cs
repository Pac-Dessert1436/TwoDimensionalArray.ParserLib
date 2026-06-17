using System.Collections.ObjectModel;

namespace TwoDimensionalArray.ParserLib;

/// <summary>
/// Represents a parsed 2DA (Two-Dimensional Array) data file and its content.
/// </summary>
/// <param name="Version">The version string from the 2DA file header (e.g., "2DA V2.0").</param>
/// <param name="Columns">The list of column names defined in the header row.</param>
/// <param name="Rows">The collection of data rows, where each row is a dictionary mapping column names to values.</param>
public record Data2DA(
    string Version,
    IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, string>> Rows
);

/// <summary>
/// Provides parsing functionality for 2DA (Two-Dimensional Array) files, or from string content.
/// </summary>
public static class Parser2DA
{
    /// <summary>
    /// Parses a 2DA file from the specified file path.
    /// </summary>
    /// <param name="filePath">The path to the 2DA file to parse.</param>
    /// <returns>A <see cref="Data2DA"/> object containing the parsed version, columns, and rows.</returns>
    /// <exception cref="InvalidDataException">Thrown when the file is empty, contains only comments, or has an invalid header.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the specified file path does not exist.</exception>
    public static Data2DA ParseFile(string filePath)
    {
        return ParseAllLines(File.ReadAllLines(filePath));
    }

    /// <summary>
    /// Parses 2DA content from the string content.
    /// </summary>
    /// <param name="content">The string content containing the 2DA data.</param>
    /// <returns>A <see cref="Data2DA"/> object containing the parsed version, columns, and rows.</returns>
    /// <exception cref="InvalidDataException">Thrown when the content is empty, contains only comments, or has an invalid header.</exception>
    public static Data2DA ParseContent(string content)
    {
        return ParseAllLines(content.Split('\n'));
    }

    /// <summary>
    /// Internal helper method that parses 2DA data from an array of lines.
    /// </summary>
    /// <param name="allLines">An array of strings representing the lines of the 2DA file.</param>
    /// <returns>A <see cref="Data2DA"/> object containing the parsed version, columns, and rows.</returns>
    /// <exception cref="InvalidDataException">Thrown when the content is empty, contains only comments, or has an invalid header.</exception>
    private static Data2DA ParseAllLines(string[] allLines)
    {
        List<string> lines = [];
        foreach (string line in allLines)
        {
            string trimmed = line.Trim();
            if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("//"))
                lines.Add(line);
        }

        if (lines.Count == 0)
            throw new InvalidDataException("2DA file is empty or contains only comments");

        if (!lines[0].Trim().StartsWith("2DA"))
            throw new InvalidDataException("Invalid 2DA header; must start with '2DA'");

        string version = lines[0].Trim();
        string headerLine = lines[1];
        List<string> columnNames = [];
        List<int> columnPositions = [];

        int i = 0;
        while (i < headerLine.Length)
        {
            while (i < headerLine.Length && char.IsWhiteSpace(headerLine[i]))
                i++;

            if (i >= headerLine.Length)
                break;

            columnPositions.Add(i);
            int start = i;
            while (i < headerLine.Length && !char.IsWhiteSpace(headerLine[i]))
                i++;

            columnNames.Add(headerLine[start..i]);
        }

        List<IReadOnlyDictionary<string, string>> rows = [];
        for (int rowIdx = 2; rowIdx < lines.Count; rowIdx++)
        {
            string line = lines[rowIdx];
            Dictionary<string, string> row = [];

            for (int colIdx = 0; colIdx < columnNames.Count; colIdx++)
            {
                int startPos = columnPositions[colIdx];
                int endPos = colIdx < columnNames.Count - 1
                    ? columnPositions[colIdx + 1]
                    : line.Length;

                string value = string.Empty;
                if (startPos < line.Length)
                {
                    int length = Math.Min(endPos - startPos, line.Length - startPos);
                    value = line.Substring(startPos, length).Trim();
                }
                row[columnNames[colIdx]] = value;
            }
            rows.Add(new ReadOnlyDictionary<string, string>(row));
        }

        return new Data2DA(
            version,
            new ReadOnlyCollection<string>(columnNames),
            new ReadOnlyCollection<IReadOnlyDictionary<string, string>>(rows));
    }

    /// <summary>
    /// Retrieves a value from the specified row and column in the parsed 2DA data.
    /// </summary>
    /// <param name="data">The parsed <see cref="Data2DA"/> object.</param>
    /// <param name="rowIndex">The zero-based index of the row.</param>
    /// <param name="columnName">The name of the column.</param>
    /// <returns>The value at the specified row and column, or an empty string if the cell is empty.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown when the row index is out of range.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when the column name is not found in the row.</exception>
    public static string GetValue(this Data2DA data, int rowIndex, string columnName)
    {
        if (rowIndex < 0 || rowIndex >= data.Rows.Count)
            throw new IndexOutOfRangeException("Row index is out of range");

        return data.Rows[rowIndex].TryGetValue(columnName, out var value) ? value :
            throw new KeyNotFoundException($"Column {columnName} not found in row {rowIndex}");
    }
}