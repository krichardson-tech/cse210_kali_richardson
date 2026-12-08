using System;

class Program
{
    static void Main(string[] args)
    {
    //making the videos
        List<Video> myVideo = new List<Video>();

        Video video1 = new Video("\"How to write a letter\"", "Mr.Write", 300);
        myVideo.Add(video1);
        Video video2 = new Video("\"Funny Pets\"", "PetStalker", 700);
        myVideo.Add(video2);
        Video video3 = new Video("\"Bush Pranking\"", "The Prankster", 500);
        myVideo.Add(video3);


        // comments for video1
        Comment comment1 = new Comment("Tr4vl3T0", "texts are nice but letters are what fun when traveling");
        video1.StoreComments(comment1);
        Comment comment2 = new Comment("d0wn3r_56", "letters are lame");
        video1.StoreComments(comment2);
        Comment comment3 = new Comment("Upp!ty87", "letters are so fun to get!");
        video1.StoreComments(comment3);

        // comments for video2
        Comment comment4 = new Comment("P3t<3L0v3r", "awwww, theyre sooooo cute!");
        video2.StoreComments(comment4);
        Comment comment5 = new Comment("l0$3rK!ng13", "oof, i hope that dogs ok");
        video2.StoreComments(comment5);
        Comment comment6 = new Comment("$p4cy$t3c", "hahahahahahahahaha that parrot is a riot!");
        video2.StoreComments(comment6);

        // comments for video3
        Comment comment7 = new Comment("P30pl3W4tch3r", "lol, that mans reaction cracked me up");
        video3.StoreComments(comment7);
        Comment comment8 = new Comment("IL0veB4g3ls", "not me getting jumpdcared by the one that got jumpscared");
        video3.StoreComments(comment8);
        Comment comment10 = new Comment("m!n!m3l!$tF3110w", "#ascendingfromfright");
        video3.StoreComments(comment10);

    // displaying the video, its info, and amount of comments for each
        Console.WriteLine("~~~");
        foreach (Video video in myVideo)
        {
            Console.WriteLine(video.GetVideoInfo());

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine(comment.GetComment());
            }

            Console.WriteLine();
        }
        Console.WriteLine("~~~");

    }
}