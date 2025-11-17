namespace VoronoiTest
{
    public class Arc
    {
        public Site site;
        public Arc previous;
        public Arc next;
        public CircleEvent circleEvent;
        public Edge leftEdge;
        public Edge rightEdge;

        public Arc(Site site)
        {
            this.site = site;
        }
    }
}
