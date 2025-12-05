using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Breadth-first search using a queue.
    internal class BreadthFirst : IPathFinder
    {
        public bool FindPath(int[,] map, Coord start, Coord goal, ref LinkedList<Coord> path)
        {
            // The open list stores nodes to explore
            Queue<SearchNode> openList = new Queue<SearchNode>();
            // The closed list stores the explored nodes
            LinkedList<SearchNode> closedList = new LinkedList<SearchNode>();

            SearchNode startNode = new SearchNode(start, null);
            openList.Enqueue(startNode);

            SearchNode? goalNode = null;

            // It continues until there's no nodes left to explore
            while (!openList.IsEmpty)
            {
                // Get's the next node in the queue
                SearchNode currentNode = openList.Dequeue();

                // Stops if you've reached the goal
                if (currentNode.Position.Equals(goal))
                {
                    goalNode = currentNode;
                    break;
                }

                // Marks the current node as explored
                closedList.PushBack(currentNode);

                // Gets walkable neighbours
                List<Coord> successors = SearchUtilities.GenerateSuccessors(currentNode.Position, map);

                // Checks the neighbours
                foreach (Coord nextPosition in successors)
                {
                    // Skips if already been visited
                    if (IsVisited(nextPosition, openList, closedList))
                    {
                        continue;
                    }

                    // Creates new node and adds to queue
                    SearchNode childNode = new SearchNode(nextPosition, currentNode);
                    openList.Enqueue(childNode);
                }
            }

            // Search fails if no goal
            if (goalNode == null)
            {
                return false;
            }

            // Builds the final path list to goal
            path = SearchUtilities.BuildPathList(goalNode);
            return true;
        }

        private bool IsVisited(Coord position, Queue<SearchNode> openList, LinkedList<SearchNode> closedList)
        {
            // Checks the open list
            foreach (SearchNode node in openList.Items)
            {
                if (node.Position.Equals(position))
                {
                    return true;
                }
            }

            // Checks the closed list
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
