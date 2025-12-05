using System;

namespace PathFinderAssessment
{
    internal interface IPathFinder
    {
        // Find a path from start to goal on the given map.
        // Returns true if a path is found and fills the path list with coordinates.
        bool FindPath(int[,] map, Coord start, Coord goal, ref LinkedList<Coord> path);
    }
}
