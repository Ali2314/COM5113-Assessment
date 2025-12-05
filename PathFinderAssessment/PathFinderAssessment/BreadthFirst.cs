using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Breadth-first search using a queue (COM5113 path finding handout).
    internal class BreadthFirst : IPathFinder
    {
        public bool FindPath(int[,] map, Coord start, Coord goal, ref LinkedList<Coord> path)
        {
            Queue<SearchNode> openList = new Queue<SearchNode>();
            LinkedList<SearchNode> closedList = new LinkedList<SearchNode>();

            SearchNode startNode = new SearchNode(start, null);
            openList.Enqueue(startNode);

            SearchNode? goalNode = null;

            while (!openList.IsEmpty)
            {
                SearchNode currentNode = openList.Dequeue();

                if (currentNode.Position.Equals(goal))
                {
                    goalNode = currentNode;
                    break;
                }

                closedList.PushBack(currentNode);

                List<Coord> successors = SearchUtilities.GenerateSuccessors(currentNode.Position, map);

                foreach (Coord nextPosition in successors)
                {
                    if (IsVisited(nextPosition, openList, closedList))
                    {
                        continue;
                    }

                    SearchNode childNode = new SearchNode(nextPosition, currentNode);
                    openList.Enqueue(childNode);
                }
            }

            if (goalNode == null)
            {
                return false;
            }

            path = SearchUtilities.BuildPathList(goalNode);
            return true;
        }

        private bool IsVisited(Coord position, Queue<SearchNode> openList, LinkedList<SearchNode> closedList)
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
