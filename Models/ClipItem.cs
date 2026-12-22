namespace ClipboardApp.Models;

public record ClipItem(string? Text, string? ImagePath)
{
    public bool IsImage => ImagePath is not null;
    public static ClipItem FromText(string text) => new ClipItem(text, null);
    public static ClipItem FromImage(string imagePath) => new ClipItem(null, imagePath);
}