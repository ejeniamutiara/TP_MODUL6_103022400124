using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            SayaMusicTrack track = new SayaMusicTrack("Lagu Favorit");

            track.IncreasePlayCount(500000);
            track.IncreasePlayCount(600000); // trigger error

            track.PrintTrackDetails();
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}