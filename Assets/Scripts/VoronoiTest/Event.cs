using UnityEngine;

namespace VoronoiTest
{
    public abstract class Event
    {
        public float y;
        public Vector2 point;
    }

    public class SiteEvent : Event
    {
        public Site site;
        public SiteEvent(Site site)
        {
            this.site = site;
            point = site.position;
            y = site.position.y;
        }
    }

    public class CircleEvent : Event
    {
        public Arc arc;
        public Vector2 center;
        public bool isValid = true;

        public CircleEvent(Arc arc, Vector2 point, float yVal)
        {
            this.arc = arc;
            this.point = point;
            this.y = yVal;
            this.center = point;
        }
    }
}