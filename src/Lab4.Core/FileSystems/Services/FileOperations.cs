using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services;

public class FileOperations
{
    private readonly PathResolver _pathResolver;

    public FileOperations(PathResolver pathResolver)
    {
        _pathResolver = pathResolver;
    }

    public OperationResult Show(string path, IMode mode)
    {
        FilePath fullPath = _pathResolver.ResolveAbsolutePath(new FilePath(path));
        if (!_pathResolver.IsPathWithinConnection(fullPath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        if (!File.Exists(fullPath.Value))
        {
            return new OperationResult.Failure($"File not found: {path}");
        }

        try
        {
            string content = mode.FileShow(fullPath.Value);
            return new OperationResult.FileContent(path, content);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new OperationResult.Failure($"Failed to read: {ex.Message}");
        }
    }

    public OperationResult Move(string source, string destination)
    {
        FilePath sourcePath = _pathResolver.ResolveAbsolutePath(new FilePath(source));
        if (!_pathResolver.IsPathWithinConnection(sourcePath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        FilePath destPath = _pathResolver.ResolveAbsolutePath(new FilePath(destination));
        if (!_pathResolver.IsPathWithinConnection(destPath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        if (!File.Exists(sourcePath.Value))
        {
            return new OperationResult.Failure($"File not found: {source}");
        }

        if (!Directory.Exists(destPath.Value))
        {
            return new OperationResult.Failure($"Directory not found: {destPath.Value}");
        }

        FilePath finalPath = _pathResolver.ResolveFinalDestination(sourcePath, destPath);
        if (!_pathResolver.IsPathWithinConnection(finalPath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        try
        {
            File.Move(sourcePath.Value, finalPath.Value, overwrite: true);
            return new OperationResult.Success($"Successfully moved file to {finalPath.Value}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new OperationResult.Failure($"Failed to move: {ex.Message}");
        }
    }

    public OperationResult Copy(string source, string destination)
    {
        FilePath sourcePath = _pathResolver.ResolveAbsolutePath(new FilePath(source));
        if (!_pathResolver.IsPathWithinConnection(sourcePath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        FilePath destPath = _pathResolver.ResolveAbsolutePath(new FilePath(destination));
        if (!_pathResolver.IsPathWithinConnection(destPath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        if (!File.Exists(sourcePath.Value))
        {
            return new OperationResult.Failure($"File not found: {source}");
        }

        FilePath finalPath = _pathResolver.ResolveFinalDestination(sourcePath, destPath);
        if (!_pathResolver.IsPathWithinConnection(finalPath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        try
        {
            File.Copy(sourcePath.Value, finalPath.Value, overwrite: true);
            return new OperationResult.Success("Successfully copied file");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new OperationResult.Failure($"Failed to copy: {ex.Message}");
        }
    }

    public OperationResult Delete(string path)
    {
        FilePath filePath = _pathResolver.ResolveAbsolutePath(new FilePath(path));
        if (!_pathResolver.IsPathWithinConnection(filePath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        if (!File.Exists(filePath.Value))
        {
            return new OperationResult.Failure($"File not found: {path}");
        }

        try
        {
            File.Delete(filePath.Value);
            return new OperationResult.Success("Successfully deleted file");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new OperationResult.Failure($"Failed to delete: {ex.Message}");
        }
    }

    public OperationResult Rename(string source, FileName name)
    {
        FilePath sourcePath = _pathResolver.ResolveAbsolutePath(new FilePath(source));
        if (!_pathResolver.IsPathWithinConnection(sourcePath))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        if (!File.Exists(sourcePath.Value))
        {
            return new OperationResult.Failure($"File not found: {source}");
        }

        string? directory = Path.GetDirectoryName(sourcePath.Value);
        if (directory is null)
        {
            return new OperationResult.Failure("Invalid file path");
        }

        string newPath = Path.Combine(directory, name.Value);
        if (!_pathResolver.IsPathWithinConnection(new FilePath(newPath)))
            return new OperationResult.Failure("Path outside connection or symbolic link");

        try
        {
            File.Move(sourcePath.Value, newPath);
            return new OperationResult.Success($"Successfully renamed file to {name.Value}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new OperationResult.Failure($"Failed to rename: {ex.Message}");
        }
    }
}