using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Array
{
    class Program
    {
        static void Main(string[] args)
        {
            Song[,] songs = new Song[2,3];

            //Game Songs Input
            for (int c = 0; c < songs.GetLength(1); c++)
            {
                Console.WriteLine($"\nEnter details for Game Song {c + 1}");
                songs[0, c] = new GameSong("", "", "", "");
                songs[0, c].Input();
            }

            // Band Songs Input
            for (int c = 0; c < songs.GetLength(1) ; c++)
            {
                Console.WriteLine($"\nEnter details for Band Song {c + 1}");
                songs[1, c] = new BandSong("", "", "", "");
                songs[1, c].Input();
            }

            //For Clean Diplay
            Console.Clear();

            //Outer for Loop
            for (int r = 0; r < songs.GetLength(0); r++)
            {
                //For Subclass labels
                if (r == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("----GameSong----");
                    Console.ResetColor();
                }
                else if (r == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("----BandSong----");
                    Console.ResetColor();
                }
                //Inner Loop
                for (int c = 0; c < songs.GetLength(1); c++)
                {
                    songs[r, c].Diplay();
                }
            }

            Console.ReadKey();

        }
    }
}
