using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Delaunay
{
    public struct Edge2D : IEquatable<Edge2D>
    {
        public Vector2 p1;
        public Vector2 p2;
        public Vector2[] points => new Vector2[2] { p1, p2 };

        public Edge2D(Vector2 p1, Vector2 p2)
        {
            this.p1 = p1;
            this.p2 = p2;
        }

        public bool GetIntersection(Edge2D other, out Vector2 intersection)
        {
            intersection = Vector2.zero;
            float dx1 = p2.x - p1.x;
            float dy1 = p2.y - p1.y;
            float dx2 = other.p2.x - other.p1.x;
            float dy2 = other.p2.y - other.p1.y;

            float denom = dx2 * dy1 - dy2 * dx1;

            if (Mathf.Abs(denom) < Mathf.Epsilon)
                return false; 

            float t = ((dx2) * (other.p1.y - p1.y) - (dy2) * (other.p1.x - p1.x)) / denom;
            float u = ((dx1) * (other.p1.y - p1.y) - (dy1) * (other.p1.x - p1.x)) / denom;

            if (t < 0 || t > 1 || u < 0 || u > 1)
                return false; 

            intersection = new Vector2(
                p1.x + t * dx1,
                p1.y + t * dy1
            );
            return true;
        }

        public bool Equals(Edge2D other)
        {
            return (p1 == other.p1 && p2 == other.p2) || (p1 == other.p2 && p2 == other.p1);
        }

        public override bool Equals(object obj)
        {
            return obj is Edge2D other && Equals(other);
        }

        public override int GetHashCode()
        {
            int hash1 = p1.GetHashCode();
            int hash2 = p2.GetHashCode();
            return hash1 ^ hash2;
        }
        

        public bool IsInside(Polygon2D polygon)
        {
            return polygon.IsPointInside(p1) && polygon.IsPointInside(p2);
        }
      
    }

    [System.Serializable]
    public class Triangle2D
    {
        public Vector2 a;
        public Vector2 b;
        public Vector2 c;
        public Vector2[] points => new[] { a, b, c };

        public Vector3[] vertices => new[]
            { new Vector3(a.x, 0, a.y), new Vector3(b.x, 0, b.y), new Vector3(c.x, 0, c.y) };

        public Edge2D[] edges => new[] { new Edge2D(a, b), new Edge2D(b, c), new Edge2D(c, a) };

        public Triangle2D(Vector2 a, Vector2 b, Vector2 c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public Triangle2D(Edge2D edge2D, Vector2 point)
        {
            this.a = edge2D.p1;
            this.b = edge2D.p2;
            this.c = point;
        }


        public void DrawGizmos()
        {
            Gizmos.DrawLine(a, b);
            Gizmos.DrawLine(b, c);
            Gizmos.DrawLine(c, a);
        }

        public bool IsInTriangle(Vector2 point)
        {
            Vector2 aPoint = a - point;
            Vector2 bPoint = b - point;
            Vector2 cPoint = c - point;
            Vector2 ab = a - b;
            Vector2 bc = b - point;
            Vector2 ca = c - a;

            float firstCross = Cross(aPoint, ab);
            float secondCross = Cross(bPoint, bc);
            float thirdCross = Cross(cPoint, ca);

            return (firstCross < 0 && secondCross < 0 && thirdCross < 0) ||
                   (firstCross >= 0 && secondCross >= 0 && thirdCross >= 0);
        }

        public bool HasPoint(Vector2 point)
        {
            return a == point || b == point || c == point;
        }

        public bool HasPoint(Triangle2D other)
        {
            return a == other.a || a == other.b || a == other.c
                   || b == other.a || b == other.b || b == other.c
                   || c == other.a || c == other.b || c == other.c;
            ;
        }

        public Vector2 GetCircumcenter()
        {
            float d = 2 * (a.x * (b.y - c.y) +
                           b.x * (c.y - a.y) +
                           c.x * (a.y - b.y));

            float ux = ((a.sqrMagnitude * (b.y - c.y) +
                         b.sqrMagnitude * (c.y - a.y) +
                         c.sqrMagnitude * (a.y - b.y)) / d);

            float uy = ((a.sqrMagnitude * (c.x - b.x) +
                         b.sqrMagnitude * (a.x - c.x) +
                         c.sqrMagnitude * (b.x - a.x)) / d);

            return new Vector2(ux, uy);
        }

        public bool IsPointInCircumcircle(Vector2 point)
        {
            float x1 = a.x, y1 = a.y;
            float x2 = b.x, y2 = b.y;
            float x3 = c.x, y3 = c.y;
            float x = point.x, y = point.y;

            float a11 = x1 - x;
            float a12 = y1 - y;
            float a13 = (x1 - x) * (x1 - x) + (y1 - y) * (y1 - y);

            float a21 = x2 - x;
            float a22 = y2 - y;
            float a23 = (x2 - x) * (x2 - x) + (y2 - y) * (y2 - y);

            float a31 = x3 - x;
            float a32 = y3 - y;
            float a33 = (x3 - x) * (x3 - x) + (y3 - y) * (y3 - y);

            float det =
                a11 * (a22 * a33 - a23 * a32) -
                a12 * (a21 * a33 - a23 * a31) +
                a13 * (a21 * a32 - a22 * a31);

            return det > 0f;
        }

        private static float Cross(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        public bool ShareOneEdge(Triangle2D triangle2D)
        {
            int count = 0;
            foreach (Edge2D e in edges)
            {
                foreach (Edge2D eOther in triangle2D.edges)
                {
                    if (e.Equals(eOther))
                    {
                        ++count;
                    }
                }
            }

            return count == 1;
        }
    }

    public struct VoronoiCell2D
    {
        public Vector2 center;
        public List<Edge2D> edges;
        public List<Vector2> points => edges.Select(e => e.p1).ToList();

        public VoronoiCell2D(Vector2 center, List<Edge2D> edges)
        {
            this.center = center;
            this.edges = edges;
        }

        public void DrawGizmos()
        {
            Gizmos.DrawWireSphere(center, 0.1f);
            foreach (Edge2D edge in edges)
            {
                Gizmos.DrawLine(edge.p1, edge.p2);
            }
        }
        
        public bool IsInside(Polygon2D polygon)
        {
            return polygon.IsPointInside(center) &&
                   edges.All(edge => edge.IsInside(polygon));
        }
    }

    [System.Serializable]
    public struct Polygon2D
    {
        public List<Vector2> points;
        public List<Triangle2D> triangles;

        public Polygon2D(List<Vector2> points)
        {
            this.points = points;
            triangles = new List<Triangle2D>();
        }
        
        public void DrawGizmos()
        {
            if (points.Count < 3) return;

            Gizmos.color = Color.green;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 p1 = points[i];
                Vector2 p2 = points[(i + 1) % points.Count];
                Gizmos.DrawLine(p1, p2);
            }
        }

        public bool IsPointInside(Vector2 point)
        {
            int intersections = 0;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 p1 = points[i];
                Vector2 p2 = points[(i + 1) % points.Count];

                if ((p1.y > point.y) != (p2.y > point.y) &&
                    (point.x < (p2.x - p1.x) * (point.y - p1.y) / (p2.y - p1.y) + p1.x))
                {
                    intersections++;
                }
            }

            return intersections % 2 == 1;
        }
    }
}