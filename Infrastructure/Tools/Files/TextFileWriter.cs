using Core;
using FluentResults;

namespace Infrastructure.Files;

public class TextFileWriter : ITool<string, string>
{
    private readonly string _filePath;

    public TextFileWriter(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<Result<string>> Transform(string input, CancellationToken cancellationToken = default)
    {
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(_filePath, input, cancellationToken);

            return Result.Ok(_filePath);
        }
        catch (Exception ex)
        {
            return Result.Fail(new Error($"{nameof(TextFileWriter)}: cannot write to file '{_filePath}'").CausedBy(ex));
        }
    }
}
