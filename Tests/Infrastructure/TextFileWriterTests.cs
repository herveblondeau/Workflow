using AwesomeAssertions;
using Infrastructure.Files;

namespace Tests.Infrastructure;

public class TextFileWriterTests
{
    [Fact]
    public async Task Transform_WritesContentAndReturnsPath()
    {
        // Arrange
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".txt");
        var sut = new TextFileWriter(path);
        const string content = "hello world";
        try
        {
            // Act
            var result = await sut.Transform(content);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be(path);
            (await File.ReadAllTextAsync(path)).Should().Be(content);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task Transform_CreatesMissingParentDirectories()
    {
        // Arrange
        var directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var path = Path.Combine(directory, "nested", "output.txt");
        var sut = new TextFileWriter(path);
        try
        {
            // Act
            var result = await sut.Transform("content");

            // Assert
            result.IsSuccess.Should().BeTrue();
            File.Exists(path).Should().BeTrue();
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public async Task Transform_OverwritesExistingFile()
    {
        // Arrange
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".txt");
        await File.WriteAllTextAsync(path, "old content");
        var sut = new TextFileWriter(path);
        try
        {
            // Act
            var result = await sut.Transform("new content");

            // Assert
            result.IsSuccess.Should().BeTrue();
            (await File.ReadAllTextAsync(path)).Should().Be("new content");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task Transform_ReturnsFailWhenPathIsInvalid()
    {
        // Arrange - a directory path cannot be written to as a file
        var directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(directory);
        var sut = new TextFileWriter(directory);
        try
        {
            // Act
            var result = await sut.Transform("content");

            // Assert
            result.IsFailed.Should().BeTrue();
            result.Errors.Should().Contain(e => e.Message.Contains(nameof(TextFileWriter)));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
