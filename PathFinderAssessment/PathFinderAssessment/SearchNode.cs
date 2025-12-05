using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Coordinate on the grid (row, column).
    internal struct Coord
    {
        public int Row { get; }

        public int Column { get; }

        public Coord(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public override string ToString()
        {
            return Row + " " + Column;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Coord other)
            {
                return Row == other.Row && Column == other.Column;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Column);
        }
    }

    // Node used by the search algorithms to build paths.
    internal class SearchNode
    {
        public Coord Position { get; }

        public SearchNode? Predecessor { get; }

        public int Depth { get; }

        public SearchNode(Coord position, SearchNode? predecessor)
        {
            Position = position;
            Predecessor = predecessor;

            if (predecessor == null)
            {
                Depth = 0;
            }
            else
            {
                Depth = predecessor.Depth + 1;
            }
        }
    }

    // Static helpers for path construction, heuristics and movement rules.
    internal static class SearchUtilities
    {
        // Build a list of coordinates from the goal node back to the start.
        public static LinkedList<Coord> BuildPathList(SearchNode goalNode)
        {
            LinkedList<Coord> path = new LinkedList<Coord>();

            SearchNode? currentNode = goalNode;
            while (currentNode != null)
            {
                path.PushFront(currentNode.Position);
                currentNode = currentNode.Predecessor;
            }

            return path;
        }

        // Manhattan distance between two coordinates.
        public static int CalculateManhattanDistance(Coord from, Coord to)
        {
            int rowDistance = Math.Abs(from.Row - to.Row);
            int columnDistance = Math.Abs(from.Column - to.Column);

            return rowDistance + columnDistance;
        }

        // Generate valid successor coordinates in N, E, S, W order.
        public static List<Coord> GenerateSuccessors(Coord current, int[,] map)
        {
            List<Coord> successors = new List<Coord>();

            int rows = map.GetLength(0);
            int columns = map.GetLength(1);

            int row = current.Row;
            int column = current.Column;

            // North
            int northRow = row - 1;
            if (northRow >= 0 && map[northRow, column] != 0)
            {
                successors.Add(new Coord(northRow, column));
            }

            // East
            int eastColumn = column + 1;
            if (eastColumn < columns && map[row, eastColumn] != 0)
            {
                successors.Add(new Coord(row, eastColumn));
            }

            // South
            int southRow = row + 1;
            if (southRow < rows && map[southRow, column] != 0)
            {
                successors.Add(new Coord(southRow, column));
            }

            // West
            int westColumn = column - 1;
            if (westColumn >= 0 && map[row, westColumn] != 0)
            {
                successors.Add(new Coord(row, westColumn));
            }

            return successors;
        }
    }
}
