using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Easy Knotless Braids", "Ada Styles", 720);
        video1.AddComment(new Comment("Blessing", "This was so easy to follow."));
        video1.AddComment(new Comment("Tolu", "My braids came out neat!"));
        video1.AddComment(new Comment("Grace", "What hair did you use?"));
        videos.Add(video1);

        Video video2 = new Video("C# Classes for Beginners", "Code With Sam", 900);
        video2.AddComment(new Comment("David", "Classes finally make sense."));
        video2.AddComment(new Comment("Mary", "Great examples."));
        video2.AddComment(new Comment("John", "Please make one on inheritance."));
        videos.Add(video2);

        Video video3 = new Video("How to Cook Jollof Rice", "Kemi's Kitchen", 600);
        video3.AddComment(new Comment("Chidi", "I tried it and loved it."));
        video3.AddComment(new Comment("Funmi", "The smoky flavour tip helped."));
        video3.AddComment(new Comment("Peter", "Looks delicious!"));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}