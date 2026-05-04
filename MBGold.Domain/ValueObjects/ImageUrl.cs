using System;

namespace MBGold.Domain.ValueObjects;

public class ImageUrl
{
    public string Url { get; }

    public ImageUrl(string url)
    {
        Url = url;
    }

    // Override Equals and GetHashCode for value equality
    public override bool Equals(object? obj)
    {
        if (obj is not ImageUrl other) return false;
        return Url == other.Url;
    }

    public override int GetHashCode()
    {
        return Url.GetHashCode();
    }
}