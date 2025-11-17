using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Delaunay
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshCollider))]
    public class Delaunay2DAlgorithm : MonoBehaviour
    {
        public int nbOfPoints;
        private List<Vector2> _points = new();
        public List<Vector2> Points => _points;
        private List<Triangle2D> _triangles = new();
        private Triangle2D _superTriangle;
        private Mesh _mesh;

        public void GenerateRandomPoints()
        {
            Bounds bounds = GetComponent<MeshFilter>().sharedMesh.bounds;
            _points.Clear();
            _points.Add(new Vector2(bounds.min.x + transform.localPosition.x,
                bounds.min.z + transform.localPosition.z));
            _points.Add(new Vector2(bounds.max.x + transform.localPosition.x,
                bounds.min.z + transform.localPosition.z));
            _points.Add(new Vector2(bounds.min.x + transform.localPosition.x,
                bounds.max.z + transform.localPosition.z));
            _points.Add(new Vector2(bounds.max.x + transform.localPosition.x,
                bounds.max.z + transform.localPosition.z));
            for (int i = 0; i < nbOfPoints; i++)
            {
                _points.Add(new Vector2(
                    UnityEngine.Random.Range(transform.localPosition.x + bounds.min.x,
                        transform.localPosition.x + bounds.max.x),
                    UnityEngine.Random.Range(transform.localPosition.z + bounds.min.z,
                        transform.localPosition.z + bounds.max.z)));
            }
        }

        public List<Triangle2D> Compute()
        {
            _triangles.Clear();
            _superTriangle = FindFirstTriangle(_points);
            _triangles.Add(_superTriangle);


            for (int i = 0; i < _points.Count; i++)
            {
                List<Triangle2D> badTriangles = new();
                foreach (Triangle2D triangle in _triangles)
                {
                    if (triangle.IsPointInCircumcircle(_points[i]))
                    {
                        badTriangles.Add(triangle);
                    }
                }

                List<Edge2D> edges = new();
                foreach (Triangle2D badTriangle in badTriangles)
                {
                    foreach (Edge2D edge in badTriangle.edges)
                    {
                        List<Triangle2D> badTrianglesWithoutSelf =
                            badTriangles.Where(triangle => triangle != badTriangle).ToList();
                        bool containSelf = false;
                        foreach (Triangle2D triangle in badTrianglesWithoutSelf)
                        {
                            foreach (Edge2D badEdge in triangle.edges)
                            {
                                if (badEdge.Equals(edge))
                                {
                                    containSelf = true;
                                }
                            }
                        }

                        if (!containSelf)
                        {
                            edges.Add(edge);
                        }
                    }
                }

                foreach (Triangle2D triangle in badTriangles)
                {
                    _triangles.Remove(triangle);
                }

                foreach (Edge2D edge in edges)
                {
                    _triangles.Add(new Triangle2D(edge, _points[i]));
                }
            }

            List<Triangle2D> temp = _triangles;

            _triangles = temp.Where(triangle => !triangle.HasPoint(FindFirstTriangle(_points))).ToList();
            return _triangles;
        }

        public static List<Triangle2D> Triangulate(List<Vector2> points)
        {
            List<Triangle2D> triangles = new();
            triangles.Add(FindFirstTriangle(points));
            for (int i = 0; i < points.Count; i++)
            {
                List<Triangle2D> badTriangles = new();
                foreach (Triangle2D triangle in triangles)
                {
                    if (triangle.IsPointInCircumcircle(points[i]))
                    {
                        badTriangles.Add(triangle);
                    }
                }

                List<Edge2D> edges = new();
                foreach (Triangle2D badTriangle in badTriangles)
                {
                    foreach (Edge2D edge in badTriangle.edges)
                    {
                        List<Triangle2D> badTrianglesWithoutSelf =
                            badTriangles.Where(triangle => triangle != badTriangle).ToList();
                        bool containSelf = false;
                        foreach (Triangle2D triangle in badTrianglesWithoutSelf)
                        {
                            foreach (Edge2D badEdge in triangle.edges)
                            {
                                if (badEdge.Equals(edge))
                                {
                                    containSelf = true;
                                }
                            }
                        }

                        if (!containSelf)
                        {
                            edges.Add(edge);
                        }
                    }
                }

                foreach (Triangle2D triangle in badTriangles)
                {
                    triangles.Remove(triangle);
                }

                foreach (Edge2D edge in edges)
                {
                    triangles.Add(new Triangle2D(edge, points[i]));
                }
            }

            List<Triangle2D> temp = triangles;

            triangles = temp.Where(triangle => !triangle.HasPoint(FindFirstTriangle(points))).ToList();
            return triangles;
        }

        private static Triangle2D FindFirstTriangle(List<Vector2> points)
        {
            float minX = points.Min(p => p.x);
            float maxX = points.Max(p => p.x);
            float minY = points.Min(p => p.y);
            float maxY = points.Max(p => p.y);

            float distanceX = maxX - minX;
            float distanceY = maxY - minY;
            float deltaMax = Mathf.Max(distanceX, distanceY);
            float midX = (minX + maxX) / 2f;
            float midY = (minY + maxY) / 2f;

            Vector2 p2 = new Vector2(midX - 2 * deltaMax, midY - deltaMax);
            Vector2 p1 = new Vector2(midX, midY + 2 * deltaMax);
            Vector2 p3 = new Vector2(midX + 2 * deltaMax, midY - deltaMax);

            return new Triangle2D(p1, p2, p3);
        }

        private void OnDrawGizmos()
        {
            if (_points != null)
            {
                foreach (Vector2 point in _points)
                {
                    Gizmos.DrawSphere(new Vector3(point.x, point.y), 0.1f);
                }
                if (_triangles != null)
                {
                    foreach (Triangle2D triangle in _triangles)
                    {
                        triangle.DrawGizmos();
                    }
                }
            }
        }
    }
}