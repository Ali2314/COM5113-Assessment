using System;
using System.Collections.Generic;
using System.IO;

namespace PathFinderAssessment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("COM5113 Path Finder");
            Console.WriteLine("===================");

            Console.Write("Enter map name (without 'Map.txt', e.g. test1): ");
            string? mapName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(mapName))
            {
                Console.WriteLine("No map name entered.");
                return;
            }

            string mapFileName = mapName + "Map.txt";

            if (!TryLoadMap(mapFileName, out int[,] map, out Coord start, out Coord goal))
            {
                Console.WriteLine("Failed to load map from file: " + mapFileName);
                return;
            }

            Algorithm algorithm = AskUserForAlgorithm();
            IPathFinder pathFinder = PathFinderFactory.CreatePathFinder(algorithm);

            LinkedList<Coord> path = new LinkedList<Coord>();

            bool success = pathFinder.FindPath(map, start, goal, ref path);

            if (!success)
            {
                Console.WriteLine("No path found by " + algorithm + " search.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Path coordinates (row column):");

            List<Coord> pathSteps = new List<Coord>();
            foreach (Coord step in path.AsEnumerable())
            {
                Console.WriteLine(step.Row + " " + step.Column);
                pathSteps.Add(step);
            }

            string algorithmSuffix = GetAlgorithmFileSuffix(algorithm);
            string outputFileName = mapName + "Path_" + algorithmSuffix + ".txt";

            WritePathToFile(outputFileName, pathSteps);

            Console.WriteLine();
            Console.WriteLine("Path written to: " + outputFileName);

            Console.WriteLine();
            Console.WriteLine("Map with path overlay:");
            Console.WriteLine();

            PrintMapWithPath(map, start, goal, pathSteps);

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }

        // Load the map, start and goal from a text file.
        private static bool TryLoadMap(string fileName, out int[,] map, out Coord start, out Coord goal)
        {
            map = new int[0, 0];
            start = new Coord(0, 0);
            goal = new Coord(0, 0);

            if (!File.Exists(fileName))
            {
                Console.WriteLine("Map file not found: " + fileName);
                return false;
            }

            string[] lines = File.ReadAllLines(fileName);

            if (lines.Length < 3)
            {
                Console.WriteLine("Map file format is invalid.");
                return false;
            }

            // Line 1: rows columns.
            string[] sizeParts = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (sizeParts.Length < 2)
            {
                Console.WriteLine("First line must contain rows and columns.");
                return false;
            }

            int rows = int.Parse(sizeParts[0]);
            int columns = int.Parse(sizeParts[1]);

            // Line 2: start row column.
            string[] startParts = lines[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (startParts.Length < 2)
            {
                Console.WriteLine("Second line must contain start row and column.");
                return false;
            }

            start = new Coord(int.Parse(startParts[0]), int.Parse(startParts[1]));

            // Line 3: goal row column.
            string[] goalParts = lines[2].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (goalParts.Length < 2)
            {
                Console.WriteLine("Third line must contain goal row and column.");
                return false;
            }

            goal = new Coord(int.Parse(goalParts[0]), int.Parse(goalParts[1]));

            // Remaining lines: terrain grid.
            if (lines.Length < 3 + rows)
            {
                Console.WriteLine("Not enough rows in terrain grid.");
                return false;
            }

            map = new int[rows, columns];

            for (int row = 0; row < rows; row++)
            {
                string[] rowParts = lines[3 + row].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (rowParts.Length < columns)
                {
                    Console.WriteLine("Not enough columns in terrain grid row " + row + ".");
                    return false;
                }

                for (int column = 0; column < columns; column++)
                {
                    map[row, column] = int.Parse(rowParts[column]);
                }
            }

            return true;
        }

        // Ask the user which search algorithm to run.
        private static Algorithm AskUserForAlgorithm()
        {
            Console.WriteLine();
            Console.WriteLine("Choose algorithm:");
            Console.WriteLine("1) Breadth-First Search");
            Console.WriteLine("2) Depth-First Search (with backtracking)");
            Console.WriteLine("3) Hill-Climbing (with backtracking)");
            Console.Write("Enter choice (1-3): ");

            string? input = Console.ReadLine();

            if (input == "2")
            {
                return Algorithm.DepthFirst;
            }

            if (input == "3")
            {
                return Algorithm.HillClimbing;
            }

            return Algorithm.BreadthFirst;
        }

        // Get the file suffix used for the output path file.
        private static string GetAlgorithmFileSuffix(Algorithm algorithm)
        {
            switch (algorithm)
            {
                case Algorithm.BreadthFirst:
                    return "breadthFirst";

                case Algorithm.DepthFirst:
                    return "depthFirst";

                case Algorithm.HillClimbing:
                    return "hillClimbing";

                default:
                    return "breadthFirst";
            }
        }

        // Write the path coordinates to a text file.
        private static void WritePathToFile(string fileName, List<Coord> path)
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (Coord step in path)
                {
                    writer.WriteLine(step.Row + " " + step.Column);
                }
            }
        }

        // Print the terrain map with the path drawn on top.
        private static void PrintMapWithPath(int[,] map, Coord start, Coord goal, List<Coord> path)
        {
            int rows = map.GetLength(0);
            int columns = map.GetLength(1);

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    Coord current = new Coord(row, column);
                    char symbol;

                    if (current.Equals(start))
                    {
                        symbol = 'S';
                    }
                    else if (current.Equals(goal))
                    {
                        symbol = 'G';
                    }
                    else if (IsCoordinateInPath(path, current))
                    {
                        symbol = '*';
                    }
                    else
                    {
                        int terrain = map[row, column];

                        if (terrain == 0)
                        {
                            symbol = '#'; // wall
                        }
                        else if (terrain == 1)
                        {
                            symbol = '.'; // open ground
                        }
                        else if (terrain == 2)
                        {
                            symbol = 'W'; // wood
                        }
                        else if (terrain == 3)
                        {
                            symbol = '~'; // water
                        }
                        else
                        {
                            symbol = '?';
                        }
                    }

                    Console.Write(symbol);
                }

                Console.WriteLine();
            }
        }

        // Check if a coordinate lies on the path.
        private static bool IsCoordinateInPath(List<Coord> path, Coord coordinate)
        {
            foreach (Coord step in path)
            {
                if (step.Equals(coordinate))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
