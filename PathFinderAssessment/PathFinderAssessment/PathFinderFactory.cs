using System;

namespace PathFinderAssessment
{
    internal enum Algorithm
    {
        BreadthFirst,
        DepthFirst,
        HillClimbing
    }

    // Factory for creating path finder objects.
    internal static class PathFinderFactory
    {
        public static IPathFinder CreatePathFinder(Algorithm algorithm)
        {
            switch (algorithm)
            {
                case Algorithm.BreadthFirst:
                    return new BreadthFirst();

                case Algorithm.DepthFirst:
                    return new DepthFirst();

                case Algorithm.HillClimbing:
                    return new HillClimbing();

                default:
                    return new BreadthFirst();
            }
        }
    }
}
