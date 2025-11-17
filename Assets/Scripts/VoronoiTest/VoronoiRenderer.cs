using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace VoronoiTest
{
    public class VoronoiRenderer : MonoBehaviour
    {
        private Voronoi voronoi;
        public int numberOfPoints = 10;
        public Material lineMaterial;
        public float lineWidth = 0.1f;

        private void Awake()
        {
            Vector2[] points = new Vector2[numberOfPoints];
            for (int i = 0; i < numberOfPoints; i++)
            {
                Vector2 randomPoint = new Vector2(Random.Range(-10f, 10f), Random.Range(-10f, 10f));
                points[i] = randomPoint;
            }

            voronoi = new Voronoi(points.ToList());
        }

        private void OnGUI()
        {
            if (GUI.Button(new Rect(20, 20, 100, 200), new GUIContent("Compute Voronoi")))
            {
                List<Edge> edges = voronoi.Compute();
                DrawEdges(edges);
            }
        }

        private void OnDrawGizmos()
        {
            if (voronoi == null)
                return;
        
            Gizmos.color = Color.yellow;
            foreach (Vector2 point in voronoi.GetPoints())
                Gizmos.DrawSphere(point, 0.25f);
        }

        private void DrawEdges(List<Edge> edges)
        {
            int count = 0;

            foreach (Edge edge in edges)
            {
                // Ne pas afficher si pas de point de fin
                if (edge.end == null) continue;

                GameObject lineObj = new GameObject("Edge_" + count);
                lineObj.transform.parent = this.transform;

                LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                lr.material = lineMaterial != null ? lineMaterial : new Material(Shader.Find("Sprites/Default"));
                lr.widthMultiplier = lineWidth;
                lr.positionCount = 2;

                lr.useWorldSpace = true;
                lr.SetPosition(0, new Vector3(edge.start.x, edge.start.y, 0));
                lr.SetPosition(1, new Vector3(edge.end.x, edge.end.y, 0));
                lr.numCapVertices = 4;

                count++;
            }
        }
    }

    public class Voronoi
    {
        private PriorityQueue<Event> events = new();
        private List<Site> sites;
        private Arc root = null;
        private List<Edge> edges = new();
        private float sweepY;

        public Voronoi(List<Vector2> points)
        {
            sites = new List<Site>();
            foreach (Vector2 point in points)
            {
                sites.Add(new Site(point));
            }

            foreach (Site site in sites)
            {
                events.Enqueue(new SiteEvent(site), -site.position.y);
            }
        }

        public Vector2[] GetPoints()
        {
            Vector2[] points = new Vector2[sites.Count];
            for (int i = 0; i < points.Length; ++i)
            {
                points[i] = sites[i].position;
            }

            return points;
        }

        public List<Edge> Compute()
        {
            while (events.Count > 0)
            {
                var e = events.Dequeue();
                sweepY = e.y;
                if (e is SiteEvent siteEvent)
                {
                    HandleSiteEvent(siteEvent);
                }
                else if (e is CircleEvent circleEvent)
                {
                    HandleCircleEvent(circleEvent);
                }
            }

            return edges;
        }

        private void HandleSiteEvent(SiteEvent siteEvent)
        {
            Site site = siteEvent.site;

            if (root is null)
            {
                root = new Arc(site);
                return;
            }

            Arc arcAbove = GetArcAbove(site.position.x, site.position.y);
            if (arcAbove.circleEvent != null)
            {
                arcAbove.circleEvent.isValid = false;
                arcAbove.circleEvent = null;
            }

            Arc centerArc = new Arc(site);
            Arc leftArc = new Arc(arcAbove.site);
            Arc rightArc = new Arc(arcAbove.site);

            leftArc.previous = arcAbove.previous;
            if (leftArc.previous != null)
                leftArc.previous.next = leftArc;

            leftArc.next = centerArc;
            centerArc.previous = leftArc;
            centerArc.next = rightArc;

            rightArc.previous = centerArc;
            rightArc.next = arcAbove.next;
            if (rightArc.next != null)
                rightArc.next.previous = rightArc;

            if (arcAbove == root)
                root = leftArc;

            Vector2 start = new Vector2(site.position.x, site.position.y);
            Edge edgeLeft = new Edge(arcAbove.site, site, start);
            Edge edgeRight = new Edge(site, arcAbove.site, start);
            edges.Add(edgeLeft);
            edges.Add(edgeRight);

            leftArc.rightEdge = edgeLeft;
            rightArc.leftEdge = edgeRight;

            CheckCircleEvent(leftArc);
            CheckCircleEvent(rightArc);
        }

        private void CheckCircleEvent(Arc arc)
        {
            if (arc == null || arc.previous == null || arc.next == null)
                return;

            Vector2 a = arc.previous.site.position;
            Vector2 b = arc.site.position;
            Vector2 c = arc.next.site.position;

            // Orientation : si non horaire, il ne peut pas y avoir de cercle "vers le bas"
            if (Cross(b - a, c - b) >= 0)
                return;

            // Calcul du cercle passant par a, b, c
            if (!Circumcircle(a, b, c, out Vector2 center, out float radius))
                return;

            float y = center.y - radius;

            if (y >= sweepY) // Le cercle est en dessous de la ligne
                return;

            Vector2 eventPoint = new Vector2(center.x, y);

            // Cr�er un nouvel �v�nement de cercle
            CircleEvent ce = new CircleEvent(arc, eventPoint, y);
            arc.circleEvent = ce;
            events.Enqueue(ce, -y); // plus petit y = plus prioritaire (ligne descend)
        }

        private void HandleCircleEvent(CircleEvent circleEvent)
        {
            Arc arc = circleEvent.arc;

            Vector2 vertex = circleEvent.center;

            if (arc.previous != null)
            {
                arc.previous.next = arc.next;
            }

            if (arc.next != null)
            {
                arc.next.previous = arc.previous;
            }

            if (arc.next is { leftEdge: not null })
            {
                arc.next.leftEdge.end = vertex;
            }

            if (arc.previous is { rightEdge : not null })
            {
                arc.previous.rightEdge.end = vertex;
            }

            Edge newEdge = new Edge(arc.previous.site, arc.next.site, vertex);
            edges.Add(newEdge);
            arc.previous.rightEdge = newEdge;
            arc.next.leftEdge = newEdge;

            CheckCircleEvent(arc.previous);
            CheckCircleEvent(arc.next);
        }

        private bool Circumcircle(Vector2 a, Vector2 b, Vector2 c, out Vector2 center, out float radius)
        {
            float A = b.x - a.x;
            float B = b.y - a.y;
            float C = c.x - a.x;
            float D = c.y - a.y;

            float E = A * (a.x + b.x) + B * (a.y + b.y);
            float F = C * (a.x + c.x) + D * (a.y + c.y);
            float G = 2.0f * (A * (c.y - b.y) - B * (c.x - b.x));

            if (Mathf.Approximately(G, 0))
            {
                center = Vector2.zero;
                radius = 0;
                return false; // les points sont colin�aires
            }

            center = new Vector2(
                (D * E - B * F) / G,
                (A * F - C * E) / G
            );
            radius = Vector2.Distance(center, a);
            return true;
        }

        private float Cross(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        private Arc GetArcAbove(float x, float sweepY)
        {
            Arc arc = root;

            while (arc != null)
            {
                float left = GetLeftBreakPoint(arc, sweepY);
                float right = GetRightBreakPoint(arc, sweepY);

                if (x >= left && x <= right)
                {
                    return arc;
                }

                arc = arc.next;
            }

            return null;
        }

        private float GetLeftBreakPoint(Arc arc, float sweepY)
        {
            if (arc.previous == null)
            {
                return float.NegativeInfinity;
            }

            return GetParabolaIntersectionX(arc.previous.site.position, arc.site.position, sweepY);
        }

        private float GetRightBreakPoint(Arc arc, float sweepY)
        {
            if (arc.next == null)
            {
                return float.PositiveInfinity;
            }

            return GetParabolaIntersectionX(arc.site.position, arc.next.site.position, sweepY);
        }

        private float GetParabolaIntersectionX(Vector2 p1, Vector2 p2, float sweepY)
        {
            float dp1 = 2.0f * (p1.y - sweepY);
            float dp2 = 2.0f * (p2.y - sweepY);

            if (Mathf.Approximately(p1.y, p2.y))
            {
                return (p1.x + p2.x) / 2;
            }

            float a = 1 / dp1 - 1 / dp2;
            float b = -2 * (p1.x / dp1 - p2.x / dp2);
            float c = (p1.x * p1.x + p1.y * p1.y - sweepY * sweepY) / dp1
                      - (p2.x * p2.x + p2.y * p2.y - sweepY * sweepY) / dp2;

            // R�soudre a*x + b = -c
            float discriminant = b * b - 4 * a * c;
            if (discriminant < 0)
                return (p1.x + p2.x) / 2;

            float x1 = (-b + Mathf.Sqrt(discriminant)) / (2 * a);
            float x2 = (-b - Mathf.Sqrt(discriminant)) / (2 * a);

            // Choisir le bon point selon la position des points
            return p1.y < p2.y ? Mathf.Max(x1, x2) : Mathf.Min(x1, x2);
        }
    }

    public struct Site
    {
        public Vector2 position;

        public Site(Vector2 pos)
        {
            position = pos;
        }
    }

    public struct Vertex
    {
        public Vector2 position;

        public Vertex(Vector2 pos)
        {
            position = pos;
        }
    }
}