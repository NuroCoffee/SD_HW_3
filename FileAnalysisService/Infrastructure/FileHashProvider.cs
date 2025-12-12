using System.Security.Cryptography;

internal sealed class FileHashProvider : IFileHashProvider
{
    public FileHash GetFileHash(string filePath)
    {
        string path = Path.Combine("uploads", filePath);
        using var sha256 = SHA256.Create();
        using var stream = File.OpenRead(path);
        string hash = BitConverter.ToString(sha256.ComputeHash(stream)).Replace("-","").ToLower();
        return new FileHash(hash);
    }
}