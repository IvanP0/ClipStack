using System;
using System.IO;
using System.Security.Cryptography;
using Avalonia.Media.Imaging;

namespace ClipboardApp.Services;

public class ImageStore
{
    private readonly string _folder;

    public ImageStore()
    {
        _folder = Path.Combine(Path.GetTempPath(), "ClipboardApp", "images");
        DeleteAll();
        Directory.CreateDirectory(_folder);
    }

    public (byte[] Bytes, string Hash) Encode(Bitmap bitmap)
    {
        using var stream = new MemoryStream();
        bitmap.Save(stream);
        var bytes = stream.ToArray();
        var hash = Convert.ToHexString(SHA256.HashData(bytes));
        return (bytes, hash);
    }

    public string Save(byte[] bytes, string hash)
    {
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, $"{hash}.png");
        if (!File.Exists(path))
        {
            File.WriteAllBytes(path, bytes);
        }
        return path;
    }

    public void DeleteAll()
    {
        try
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine($"There was an error deleting the folder: {ex.Message}");
        }
    }
}