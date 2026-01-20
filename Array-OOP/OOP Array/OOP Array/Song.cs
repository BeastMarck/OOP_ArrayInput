using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OOP_Array
{
    class Song
    {

        //Tacal,John Jenson
        //REQUIREMENTS:
        //Reuse your Activity 4 code, both your main class and main program.
        //Develop your own user-input method or user-input class, which you will reuse in the main program.
        //Make sure to capture all instances when running your program,
        //but only after you have polished your code.DO NOT CAPTURE YET WHEN YOU ARE STILL TESTING YOUR PROGRAM.

        //Variables
        public string Title { get; set; }
        public string Composer { get; set; }
        public string ReleaseDate { get; set; }
        //Constructor
        public Song(string title, string composer, string releasedate)
        {
            Title = title;
            Composer = composer;
            ReleaseDate = releasedate;
        }
        //Method
        public virtual void Diplay()
        {
           
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Composer: {Composer}");
            Console.WriteLine($"Release Date {ReleaseDate}\n");
        }
        //Input Method
        public virtual void Input()
        {
            Console.Write("Enter Title: ");
            Title = Console.ReadLine();

            Console.Write("Enter Composer: ");
            Composer = Console.ReadLine();

            Console.Write("Enter Release Date: ");
            ReleaseDate = Console.ReadLine();
        }
    }

    class GameSong : Song //child class
    {
        //Variable
        public string Game { get; set; }
        //Constructor
        public GameSong(string title, string composer, string releasedate, string game) : base(title, composer, releasedate)
        {
            Game = game;
        }
        //Method
        public override void Diplay()
        {
            Console.WriteLine("--Song--");
            Console.WriteLine($"Game: {Game}");
            base.Diplay();
        }
        //Override Input Method
        public override void Input()
        {
            Console.Write("Enter Game: ");
            Game = Console.ReadLine();
            base.Input();
        }
    }

    class BandSong : Song //child class
    {
        //Variable
        public string Language { get; set; }
        //Constructor
        public BandSong(string title, string composer, string releasedate, string language) : base(title, composer, releasedate)
        {
            Language = language;
        }
        //Method
        public override void Diplay()
        {
            Console.WriteLine("--Song--");
            Console.WriteLine($"Language: {Language}");
            base.Diplay();
        }
        //Override Input Method
        public override void Input()
        {
            Console.Write("Enter Language: ");
            Language = Console.ReadLine();
            base.Input();
        }
    }
}
