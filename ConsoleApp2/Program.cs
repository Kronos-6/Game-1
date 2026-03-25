using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TestGame01
{

    internal class Program
    {
        static char[,,] map = new char[3, 16, 63];
        static char[,,] frameMap = new char[2, 16, 63];
        static string[] lines;

        static Dictionary<char, ConsoleColor> colorMap = new Dictionary<char, ConsoleColor>()
        {
            {'1', ConsoleColor.DarkBlue},
            {'2', ConsoleColor.Blue},
            {'3', ConsoleColor.Green},
            {'4', ConsoleColor.DarkGreen},
            {'5', ConsoleColor.Gray},
            {'6', ConsoleColor.White},
            {'7', ConsoleColor.DarkYellow},
            {'8', ConsoleColor.Yellow},
            {' ', ConsoleColor.Gray},
        };
        static Dictionary<char, ConsoleColor> colorGradient = new Dictionary<char, ConsoleColor>()
        {
            {'1', ConsoleColor.DarkBlue},
            {'2', ConsoleColor.Blue},
            {'3', ConsoleColor.DarkCyan},
            {'4', ConsoleColor.DarkGreen},
            {'5', ConsoleColor.Green},
            {'6', ConsoleColor.DarkYellow},
            {'7', ConsoleColor.Yellow},
            {'8', ConsoleColor.DarkRed},
            {'9', ConsoleColor.Red},
            {'0', ConsoleColor.Magenta},
            {'A', ConsoleColor.DarkMagenta},
            {'B', ConsoleColor.Black},
            {'C', ConsoleColor.White},
            {'D', ConsoleColor.DarkGray},


        };
        static char[] GradienChar = { '4', '5', '8', '9', '0', 'A', };
        static ConsoleColor ForGaraund;
        static ConsoleColor BackgroundColor;

        static ConsoleColor DefoltForGaraund;
        static ConsoleColor DefoltBackgroundColor;

        static Random rnd = new Random();
        static List<int> xMap = new List<int>();
        static List<int> yMap = new List<int>();
        static List<char> charMap = new List<char>();
        static List<int> xColor = new List<int>();
        static List<int> yColor = new List<int>();
        static List<ConsoleColor> Color = new List<ConsoleColor>();

        static ConsoleColor Woter = ConsoleColor.Blue;
        static ConsoleColor DepWoter = ConsoleColor.DarkBlue;

        static int Counter = 0;


        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            DefoltForGaraund = Console.ForegroundColor;
            DefoltBackgroundColor = Console.BackgroundColor;
            bool flag = false;



            Rider();


            for (int x = 0; x < map.GetLength(1); x++)
            {
                for (int y = 0; y < map.GetLength(2); y++)
                {
                    char color = frameMap[1, x, y];
                    Console.ForegroundColor = (colorMap[color]);
                    Console.Write(frameMap[0, x, y]);




                }
                Console.WriteLine();
            }
            while (true)
            {
                if (flag == true)
                {
                    for (int i = 0; i < xColor.Count; i++)
                    {
                        char simbol = frameMap[0, xColor[i], yColor[i]];
                        Console.SetCursorPosition(yColor[i], xColor[i]);
                        Console.ForegroundColor = colorMap['1'];
                        Console.Write('≈');
                        xColor.RemoveAt(i);
                        yColor.RemoveAt(i);
                        Color.RemoveAt(i);

                    }
                }

                for (int x = 0; x < map.GetLength(1); x++)
                {
                    for (int y = 0; y < map.GetLength(2); y++)
                    {

                        RandomWoter(x, y);





                    }
                }
                for (int i = 0; i < xColor.Count; i++)
                {
                    if (colorMap[frameMap[1, xColor[i], xColor[i]]] != Color[i])
                    {
                        char simbol = frameMap[0, xColor[i], yColor[i]];
                        Console.SetCursorPosition(yColor[i], xColor[i]);
                        Console.ForegroundColor = Color[i];
                        Console.Write('≈');
                        flag = true;
                    }

                }
                if (Counter > 10)
                {

                }


                Counter++;
                Thread.Sleep(1000);

            }




        }

        static void Rider()
        {




            ArraRider("map1.txt", 0);
            ArraRider("color_map1.txt", 1);
            ArraRider("bakColor_map.txt", 2);

            for (int i = 0; i < map.GetLength(1); i++)
            {
                for (int j = 0; j < map.GetLength(2); j++)
                {
                    frameMap[0, i, j] = map[0, i, j];

                }
            }
            for (int i = 0; i < map.GetLength(1); i++)
            {
                for (int j = 0; j < map.GetLength(2); j++)
                {
                    frameMap[1, i, j] = map[1, i, j];

                }
            }

        }
        static void ArraRider(string fileName, int sloi)
        {
            lines = System.IO.File.ReadAllLines(fileName);
            for (int i = 0; i < map.GetLength(1); i++)
            {
                for (int j = 0; j < map.GetLength(2); j++)
                {
                    map[sloi, i, j] = lines[i][j];
                }
            }
        }
        static void RandomWoter(int x, int y)
        {
            if (map[0, x, y] == '≈')
            {

                int rand = rnd.Next(0, 4);
                if (rand == 0)
                {
                    xColor.Add(x);
                    yColor.Add(y);
                    Color.Add(Woter);
                }
            }

        }
    }
}
