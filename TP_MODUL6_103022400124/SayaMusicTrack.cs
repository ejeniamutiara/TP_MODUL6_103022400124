using System;
using System.Collections.Generic;
using System.Text;

public class SayaMusicTrack
{
    private string title;
    private int playCount;

    public SayaMusicTrack(string title)
    {
        if (string.IsNullOrEmpty(title) || title.Length > 100)
            throw new ArgumentException("Title tidak valid!");

        this.title = title;
        this.playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        if (count <= 0)
            throw new ArgumentException("Play count harus > 0");

        if (playCount + count > 1000000)
            throw new ArgumentException("Melebihi batas maksimum");

        playCount += count;
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Play Count: " + playCount);
    }
}