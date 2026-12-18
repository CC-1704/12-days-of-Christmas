

using System.Threading.Tasks.Sources;

namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //For a given input n, output the gift given on that day
            //For a given input n, output all the gifts for a given day
            //E.g.
            //on the 3rd day of Christmas my true love sent to me
            //3 French Hens
            //2 Turtle Doves
            //And a partridge in a pear tree
            //Create the full lyrics from the 1st day to the 12th and output them on screen

            //string[] gifts = { "partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
            //Console.WriteLine("Give a day");
            //int day = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"On the {day}rd day of Christmas my true love sent to me {day} {gifts[day - 1]}");
            //for (int i = day; i > 0; i--)
            //{
            //    Console.WriteLine($"{i} {gifts[i - 1]}");
            //}
            //Console.WriteLine();
            //int ChristmasDay = Convert.ToInt32(1);
            //Console.WriteLine("Now for the full song!!");
            //Console.WriteLine();
            //for (int i = 12; i > 0; i--)
            //{
            //    Console.WriteLine("On the, " + ChristmasDay + " day of christmas my true love sent to me:");
            //    for (int j = ChristmasDay; j > 0; j--)
            //    {
            //        Console.WriteLine($"{j} {gifts[j-1]}");
            //    }
            //    Console.WriteLine();
            //    ChristmasDay = ChristmasDay + 1;
            //}




            // Extension
            //Create a game so that the program asks the user which day a given gift is from and keep going until all the correct presents have been guessed
            //Create a scoring system so that if the person guesses all right first time, they get a perfect score, but it penalises them each time they get a guess wrong
            //Adapt your program so that the user has a choice at the start of which task they would like to do

            int score = 0;
            Random rnd = new Random();
            string[] giftday = { "day1", "day2", "day3", "day4", "day5", "day6", "day7", "day8", "day9", "day10", "day11", "day12" };
            string randomgifts = giftday[rnd.Next(0, giftday.Length - 1)];
            Console.WriteLine(randomgifts);
            Console.WriteLine("What gift do you get?");
            Console.WriteLine("if you get it right first time you get 100 points. 10 points are deducted each wrong answer");
            string Christmasgift = Console.ReadLine();
            while (Christmasgift != randomgifts)
            {
                if (Christmasgift == randomgifts)
                {
                    score = 100;
                    Console.WriteLine(score);
                }
                else
                {
                    score = score - 10;
                }
                Console.WriteLine("What gift do you get?");
            }
         

        }
    }
}
