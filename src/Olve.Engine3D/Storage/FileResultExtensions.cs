using Olve.Paths;

namespace Olve.Engine3D.Storage;

public static class FileResultExtensions
{
    public static Result<byte[]> ReadAllBytes(this IPath file)
    {
        try
        {
            return File.ReadAllBytes(file.Path);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return new NotFoundProblem("There's no file at '{0}'", file.Path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new ResultProblem(exception, "Failed to read '{0}'", file.Path);
        }
    }

    public static async Task<Result<byte[]>> ReadAllBytesAsync(this IPath file, CancellationToken cancellationToken)
    {
        try
        {
            return await File.ReadAllBytesAsync(file.Path, cancellationToken);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return new NotFoundProblem("There's no file at '{0}'", file.Path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new ResultProblem(exception, "Failed to read '{0}'", file.Path);
        }
    }

    public static Result WriteAllBytes(this IPath file, ReadOnlySpan<byte> bytes)
    {
        try
        {
            File.WriteAllBytes(file.Path, bytes);
            return Result.Success();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new ResultProblem(exception, "Failed to write '{0}'", file.Path);
        }
    }
}
