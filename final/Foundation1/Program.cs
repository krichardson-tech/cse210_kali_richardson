using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> myVideo = new List<Video>();

        Video video1 = new Video("How to write a letter", "Mr.Write", 300);
        myVideo.Add(video1);
        Video video2 = new Video("Funny Pets", "PetStalker", 700);
        myVideo.Add(video2);
        Video video3 = new Video("Bush Pranking", "The Prankster", 500);
        myVideo.Add(video3);


        
    }
}