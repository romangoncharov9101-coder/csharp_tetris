using System;
using System.Collections.Generic;
using System.Text;
/*
 1 -    [][]
        [][]

 2 -    [][][][]

 3 -    [][][]
        []

 4 -    [][][]
            []

 5 -    [][][]
          []

 7 -    [][]
          [][]

 6 -      [][]
        [][]
 */
namespace Tetris
{
    public struct Point
    {
        public int X;
        public int Y;
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
    public class Tetramino
    {
        public char Id {  get; set; }
        public List<Point[]> Rotations { get; set; } = new List<Point[]>();

        public Tetramino(char id, List<Point[]> rotations)
        {
            Id = id;
            Rotations = rotations;
        }
    }

    public static class GameSetup
    {
        private static readonly Dictionary<char, List<Point[]>> Templates = new()
        {
            { 'O', new List<Point[]>
                {
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(1, 0), new Point(1, 1) }
                }
            },

            { 'I', new List<Point[]>
                {
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(0, 2), new Point(0, 3) },
                    new Point[]{ new Point(0, 0), new Point(1, 0), new Point(2, 0), new Point(3, 0) }
                }
            },

            { 'L', new List<Point[]>
                {
                    new Point[]{ new Point(0, 0), new Point(1, 0), new Point(2, 0), new Point(2, 1) },
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(0, 2), new Point(1, 0) },
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(1, 1), new Point(2, 1) },
                    new Point[]{ new Point(0, 2), new Point(1, 0), new Point(1, 1), new Point(1, 2) }
                }
            },

            { 'J', new List<Point[]>
                {
                    new Point[]{ new Point(0, 1), new Point(1, 1), new Point(2, 0), new Point(2, 1) },
                    new Point[]{ new Point(0, 0), new Point(1, 0), new Point(1, 1), new Point(1, 2) },
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(1, 0), new Point(2, 0) },
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(0, 2), new Point(1, 2) }
                }
            },

            { 'T', new List<Point[]>
                {
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(0, 2), new Point(1, 1) },
                    new Point[]{ new Point(0, 1), new Point(1, 0), new Point(1, 1), new Point(2, 1) },
                    new Point[]{ new Point(0, 1), new Point(1, 0), new Point(1, 1), new Point(1, 2) },
                    new Point[]{ new Point(0, 0), new Point(1, 0), new Point(1, 1), new Point(2, 0) }
                }
            },

            { 'Z', new List<Point[]>
                {
                    new Point[]{ new Point(0, 0), new Point(0, 1), new Point(1, 1), new Point(1, 2) },
                    new Point[]{ new Point(0, 1), new Point(1, 0), new Point(1, 1), new Point(2, 0) }
                }
            },

            { 'S', new List<Point[]>
                {
                    new Point[]{ new Point(0, 1), new Point(0, 2), new Point(1, 0), new Point(1, 1) },
                    new Point[]{ new Point(0, 0), new Point(1, 0), new Point(1, 1), new Point(2, 1) }
                }
            }
        };

        public static List<Tetramino> PrepareFigure(List<char> figureId)
        {
            List<Tetramino> avalibleTetramino = new List<Tetramino>();

            char uniqueId = 'A';

            foreach (char id in figureId)
            {
                if (Templates.ContainsKey(id))
                {
                    List<Point[]> avalipleRotate = Templates[id];

                    avalibleTetramino.Add(new Tetramino(uniqueId, avalipleRotate));

                    uniqueId++;
                }
            }

            return avalibleTetramino;
        }
    }
}
