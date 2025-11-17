using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GK;
using Utils;
using UnityEngine;

namespace Delaunay
{
    [Serializable]
    public struct Edge3D : IEquatable<Edge3D>
    {
        public Vector3 p1;
        public Vector3 p2;
        public Vector3[] points => new[] { p1, p2 };

        public Edge3D(Vector3 p1, Vector3 p2)
        {
            this.p1 = p1;
            this.p2 = p2;
        }

        public bool Equals(Edge3D other)
        {
            return (p1 == other.p1 && p2 == other.p2) || (p1 == other.p2 && p2 == other.p1);
        }

        public override bool Equals(object obj)
        {
            return obj is Edge3D other && Equals(other);
        }

        public override int GetHashCode()
        {
            int hash1 = p1.GetHashCode();
            int hash2 = p2.GetHashCode();
           
            return hash1 ^ hash2;        
        }
    }


    public struct Tetrahedron : IEquatable<Tetrahedron>
    {
        public Vector3 a;
        public Vector3 b;
        public Vector3 c;
        public Vector3 d;
        public List<Tetrahedron> neighbors;

        public Vector3[] vertices => new[] { a, b, c, d };

        public Triangle3D[] triangles => new[]
        {
            new Triangle3D(a, b, c),
            new Triangle3D(a, b, d),
            new Triangle3D(a, c, d),
            new Triangle3D(d, b, c)
        };

        public List<Edge3D> edges
        {
            get
            {
                List<Edge3D> newEdges = new();
                newEdges.AddRange(triangles[0].edges);
                newEdges.AddRange(triangles[1].edges);
                newEdges.AddRange(triangles[2].edges);
                newEdges.AddRange(triangles[3].edges);
                newEdges = newEdges.Distinct().ToList();
                return newEdges;
            }
        }

        public Tetrahedron(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4)
        {
            this.a = p1;
            this.b = p2;
            this.c = p3;
            this.d = p4;
            this.neighbors = new List<Tetrahedron>();
        }
        

        private bool ContainTriangle(Triangle3D triangle)
        {
            foreach (Triangle3D tri in triangles)
            {
                if (tri.Equals(triangle))
                {
                    return true;
                }
            }
            return false;
        }

        public bool ContainsVertex(Vector3 point, float epsilon = 1e-6f)
        {
            float epsSqr = epsilon * epsilon;
            return (a - point).sqrMagnitude < epsSqr ||
                   (b - point).sqrMagnitude < epsSqr ||
                   (c - point).sqrMagnitude < epsSqr ||
                   (d - point).sqrMagnitude < epsSqr;
        }

        public void DrawGizmos()
        {
            foreach (var triangle in triangles)
            {
                triangle.DrawGizmos();
            }
        }

        public bool IsPointInCircumsphere(Vector3 point)
        {
            Vector3 center = GetCircumcenter();
            float radiusSquared = (center - a).sqrMagnitude;
            float distSquared = (center - point).sqrMagnitude;
            return distSquared < radiusSquared;
        }

        public Vector3 GetCircumcenter()
        {
            Vector3 ba = b - a;
            Vector3 ca = c - a;
            Vector3 da = d - a;

            float balength = ba.sqrMagnitude;
            float calength = ca.sqrMagnitude;
            float dalength = da.sqrMagnitude;

            Vector3 crossCD = Vector3.Cross(ca, da);
            Vector3 crossDB = Vector3.Cross(da, ba);
            Vector3 crossBC = Vector3.Cross(ba, ca);

            Vector3 numerator = (balength * crossCD) + (calength * crossDB) + (dalength * crossBC);
            float denominator = 2f * Vector3.Dot(ba, Vector3.Cross(ca, da));

            if (Mathf.Abs(denominator) < 1e-6f)
                return a;

            return a + (numerator / denominator);
        }
        

        public bool Equals(Tetrahedron other)
        {
            var thisVertices = new HashSet<Vector3>(vertices);
            var otherVertices = new HashSet<Vector3>(other.vertices);
            return thisVertices.SetEquals(otherVertices);
        }

        public override bool Equals(object obj)
        {
            return obj is Tetrahedron other && Equals(other);
        }

        public override int GetHashCode()
        {
            return a.GetHashCode() ^ b.GetHashCode() ^ c.GetHashCode() ^ d.GetHashCode();        
        }
    }

    [Serializable]
    public struct Triangle3D : IEquatable<Triangle3D>
    {
        public Vector3 a;
        public Vector3 b;
        public Vector3 c;
        public Vector3[] vertices => new[] { a, b, c };

        public Edge3D[] edges => new Edge3D[]
        {
            new(a, b),
            new(a, c),
            new(b, c),
        };

        public Triangle3D(Vector3 a, Vector3 b, Vector3 c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public override string ToString()
        {
            return "(" + a + ", " + b + ", " + c + ")";
        }

        public void DrawGizmos()
        {
            foreach (var e in edges)
            {
                Gizmos.DrawLine(e.p1, e.p2);
            }
        }

        public bool Equals(Triangle3D other)
        {
            var vertsThis = new HashSet<Vector3>(vertices);
            var vertsOther = new HashSet<Vector3>(other.vertices);
            return vertsThis.SetEquals(vertsOther);
        }

        public override bool Equals(object obj)
        {
            return obj is Triangle3D other && Equals(other);
        }

        public override int GetHashCode()
        {
            var ordered = vertices.OrderBy(v => v.x).ThenBy(v => v.y).ThenBy(v => v.z).ToArray();
            return HashCode.Combine(ordered[0], ordered[1], ordered[2]);
        }

        public Vector3 GetNormal()
        {
            Vector3 ab = b - a;
            Vector3 ac = c - a;
            Vector3 normal = Vector3.Cross(ab, ac);
            return normal.normalized;
        }

        public bool HasPointOnePoint(List<Vector3> cellVertices)
        {
            foreach (Vector3 v in cellVertices)
            {
                if (Mathf.Approximately(v.x, a.x) || Mathf.Approximately(v.y, a.y) || Mathf.Approximately(v.z, a.z))
                {
                    return true;
                }
            }

            return false;
        }

        public bool Contains(Vector3 point)
        {
            return point == a || point == b || point == c;
        }
    }

    public struct Triangle3DUnique : IEquatable<Triangle3DUnique>
    {
        public Vector3 a;
        public Vector3 b;
        public Vector3 c;

        public Triangle3DUnique(Vector3 a, Vector3 b, Vector3 c)
        {
            List<Vector3> points = new() { a, b, c };
            points.Sort((v1, v2) =>
            {
                if (!Mathf.Approximately(v1.x, v2.x)) return v1.x.CompareTo(v2.x);
                if (!Mathf.Approximately(v1.y, v2.y)) return v1.y.CompareTo(v2.y);
                return v1.z.CompareTo(v2.z);
            });
            this.a = points[0];
            this.b = points[1];
            this.c = points[2];
        }

        public bool Equals(Triangle3DUnique other)
        {
            return a == other.a && b == other.b && c == other.c;
        }

        public override bool Equals(object obj)
        {
            return obj is Triangle3DUnique other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(a, b, c);
        }
    }

    public struct VoronoiCell
    {
        public List<Vector3> vertices;
        public List<int> triangles;
        public List<Vector3> normals;
        
        public VoronoiCell(List<Vector3> points)
        {
            vertices = new List<Vector3>();
            triangles = new List<int>();
            normals = new List<Vector3>();
            GK.ConvexHullCalculator convexHullCalculator = new ConvexHullCalculator();
            try
            {
                convexHullCalculator.GenerateHull(points,false, ref vertices, ref triangles, ref normals);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        
        public void DrawGizmos()
        {
            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector3 v1 = vertices[triangles[i]];
                Vector3 v2 = vertices[triangles[i + 1]];
                Vector3 v3 = vertices[triangles[i + 2]];

                Gizmos.DrawLine(v1, v2);
                Gizmos.DrawLine(v2, v3);
                Gizmos.DrawLine(v3, v1);
            }
        }
    }

    public struct ProjectedPoint
    {
        public Vector2 point;
        public int originalIndex;
    }
}