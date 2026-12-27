using System;

namespace ClipboardApp.Models;

public record ClipItem(string? Text, string? ImagePath)
{
    public bool IsImage => ImagePath is not null;
    public bool IsPinned { get; init; }
    public static ClipItem FromText(string text) => new ClipItem(text, null);
    public static ClipItem FromImage(string imagePath) => new ClipItem(null, imagePath);

    public virtual bool Equals(ClipItem? other) =>
        other is not null && Text == other.Text && ImagePath == other.ImagePath;

    public override int GetHashCode() => HashCode.Combine(Text, ImagePath);
}