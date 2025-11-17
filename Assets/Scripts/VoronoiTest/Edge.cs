using UnityEngine;

namespace VoronoiTest
{
    public class Edge
    {
        public Vector2 start;
        public Vector2 end;
        public Site leftSite;
        public Site rightSite;

        public Edge(Site left, Site right, Vector2 startPoint)
        {
            leftSite = left;
            rightSite = right;
            start = startPoint;
        }
    }
}
