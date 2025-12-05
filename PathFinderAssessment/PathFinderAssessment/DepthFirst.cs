using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Depth-first search with backtracking using a stack.
    internal class DepthFirst : IPathFinder
    {
        public bool FindPath(int[,] map, Coord start, Coord goal, ref LinkedList<Coord> path)
        {
            Stack<SearchNode> openList = new Stack<SearchNode>();
            LinkedList<SearchNode> closedList = new LinkedList<SearchNode>();

            SearchNode startNode = new SearchNode(start, null);
            openList.Push(startNode);

            SearchNode? goalNode = null;

            int rows = map.GetLength(0);
            int columns = map.GetLength(1);
            int depthLimit = rows * columns;

            while (!openList.IsEmpty)
            {
                SearchNode currentNode = openList.Pop();

                if (currentNode.Position.Equals(goal))
                {
                    goalNode = currentNode;
                    break;
                }

                closedList.PushBack(currentNode);

                if (currentNode.Depth >= depthLimit)
                {
                    continue;
                }

                List<Coord> successors = SearchUtilities.GenerateSuccessors(currentNode.Position, map);

                // Add in reverse order so the stack processes N, E, S, W.
                for (int i = successors.Count - 1; i >= 0; i--)
                {
                    Coord nextPosition = successors[i];

                    if (IsVisited(nextPosition, openList, closedList))
                    {
                        continue;
                    }

                    SearchNode childNode = new SearchNode(nextPosition, currentNode);
                    openList.Push(childNode);
                }
            }

            if (goalNode == null)
            {
                return false;
            }

            path = SearchUtilities.BuildPathList(goalNode);
            return true;
        }

        private bool IsVisited(Coord position, Stack<SearchNode> openList, LinkedList<SearchNode> closedList)
        {
            foreach (SearchNode node in openList.Items)
            {
                if (node.Position.Equals(position))
                {
                    return true;
                }
            }

            foreach (SearchNode node in closedList.AsEnumerable())
            {
                if (node.Position.Equals(position))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
