using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the YouTubeVideos Project.");
        Console.WriteLine();

        // First Video
        Video video1 = new Video("Best Landscapes", "Luisito Comunica", 3600);
        Comment comment1V1 = new Comment("Maria Monserrat", "I wish I could travel there");
        Comment comment2V1 = new Comment("Huge Jackman", "I went there once, it's so beautiful!");
        Comment comment3V1 = new Comment("Sammy Vieyra", "I live there, if anyone comes visit welcome to my restaurant!");
        video1.AddComment(comment1V1);
        video1.AddComment(comment2V1);
        video1.AddComment(comment3V1);

        // Second Video
        Video video2 = new Video("Restoring a Ford Mustang", "Restored", 1200);
        Comment comment1V2 = new Comment("Robert Mattson", "Old cars are always the best!");
        Comment comment2V2 = new Comment("Samuel Brittes", "You guys are the best restoring cars!");
        Comment comment3V2 = new Comment("Matthew Conner", "Is the car for sale by chance?");
        video2.AddComment(comment1V2);
        video2.AddComment(comment2V2);
        video2.AddComment(comment3V2);

        // Third Video
        Video video3 = new Video("The Maker, Stop Motion", "Zealous Creative", 300);
        Comment comment1V3 = new Comment("Sandra Bliss", "Awww what a beautiful animation");
        Comment comment2V3 = new Comment("Anthony Tundidor", "You could do a collaboration with Tim Burton");
        Comment comment3V3 = new Comment("Brooke Sanders", "I cried with the story, simply amazing");
        Comment comment4V3 = new Comment("Max Benson", "I can't wait for your next video!");
        video3.AddComment(comment1V3);
        video3.AddComment(comment2V3);
        video3.AddComment(comment3V3);
        video3.AddComment(comment4V3);

        // Fourth Video
        Video video4 = new Video("Cold porcelain Humpback Whale", "Crafts", 900);
        Comment comment1V4 = new Comment("Benjamin Altez", "You make it look so easy, I tried but it doesn't look like a whale yet");
        Comment comment2V4 = new Comment("Bernard Morgan", "What a good tutorial!");
        Comment comment3V4 = new Comment("Alina Guzman", "You have a great talent on this!");
        video4.AddComment(comment1V4);
        video4.AddComment(comment2V4);
        video4.AddComment(comment3V4);


        List<Video> videosList = new List<Video>();
        videosList.Add(video1);
        videosList.Add(video2);
        videosList.Add(video3);
        videosList.Add(video4);

        string title = "";
        string author = "";
        int videoLenght = 0;
        int commentsCount = 0;

        foreach (Video video in videosList)
        {
            title = video.GetTitle();
            author = video.GetAuthorName();
            videoLenght = video.GetVideoLength();
            commentsCount = video.CountComments();
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Duration: {videoLenght}");
            Console.WriteLine($"Comments: {commentsCount}\n");
        }
    }
}
