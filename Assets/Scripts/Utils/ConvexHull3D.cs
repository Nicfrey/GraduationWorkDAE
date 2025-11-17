using System.Collections.Generic;
using System.Linq;
using Delaunay;
using UnityEngine;

namespace Utils
{
    public class ConvexHull3D : MonoBehaviour
    {
        public static List<Triangle3D> GenerateHull(List<Vector3> points)
        {
            if (points.Count < 4)
            {
                Debug.LogError("Points count is less than 4");
                return new List<Triangle3D>();
            }

            List<Triangle3D> faces = GenerateInitialHull(points, out List<Vector3> outsidePoints);

            while (outsidePoints.Count > 0)
            {
                var (faceIndex, point) = FindFarthestPoint(faces, outsidePoints);
                
                HashSet<Triangle3D> visibleFaces = FindVisibleFaces(faces, point);
                
                List<Edge3D> horizonEdges = FindHorizonEdges(visibleFaces, faces);
                
                faces.RemoveAll(f => visibleFaces.Contains(f));
                
                foreach(Edge3D edge in horizonEdges)
                {
                    var newFace = new Triangle3D(edge.p1, edge.p2, point);
                    faces.Add(newFace);
                }
                outsidePoints.Remove(point);
            }

            return faces;
        }
        
        private static List<Triangle3D> GenerateInitialHull(List<Vector3> points, out List<Vector3> outsidePoints)
        {
            outsidePoints = new List<Vector3>(points);

            // Prendre 4 points non coplanaires
            Vector3 p1 = outsidePoints[0];
            Vector3 p2 = outsidePoints.First(p => p != p1);
            Vector3 p3 = outsidePoints.First(p => Vector3.Cross(p2 - p1, p - p1).sqrMagnitude > 1e-6f);
            Vector3 p4 = outsidePoints.First(p => Mathf.Abs(MathUtils.SignedVolume(p1, p2, p3, p)) > 1e-6f);

            var faces = new List<Triangle3D>
            {
                new Triangle3D(p1, p2, p3),
                new Triangle3D(p1, p4, p2),
                new Triangle3D(p2, p4, p3),
                new Triangle3D(p3, p4, p1)
            };

            // Retirer les 4 points du set extérieur
            outsidePoints.Remove(p1);
            outsidePoints.Remove(p2);
            outsidePoints.Remove(p3);
            outsidePoints.Remove(p4);

            return faces;
        }
        private static (int faceIndex, Vector3 point) FindFarthestPoint(List<Triangle3D> faces, List<Vector3> points)
        {
            float maxDist = float.MinValue;
            int bestFace = -1;
            Vector3 bestPoint = Vector3.zero;

            for (int i = 0; i < faces.Count; i++)
            {
                var normal = faces[i].GetNormal();
                float d = -Vector3.Dot(normal, faces[i].a);
                foreach (var p in points)
                {
                    float dist = Vector3.Dot(normal, p) + d;
                    if (dist > maxDist)
                    {
                        maxDist = dist;
                        bestFace = i;
                        bestPoint = p;
                    }
                }
            }

            return (bestFace, bestPoint);
        }

        private static HashSet<Triangle3D> FindVisibleFaces(List<Triangle3D> faces, Vector3 point)
        {
            var visible = new HashSet<Triangle3D>();
            foreach (var face in faces)
            {
                var normal = face.GetNormal();
                float d = -Vector3.Dot(normal, face.a);
                float dist = Vector3.Dot(normal, point) + d;
                if (dist > 1e-6f)
                    visible.Add(face);
            }
            return visible;
        }

        private static List<Edge3D> FindHorizonEdges(HashSet<Triangle3D> visibleFaces, List<Triangle3D> allFaces)
        {
            var horizon = new List<Edge3D>();

            foreach (var face in visibleFaces)
            {
                foreach (var edge in face.edges)
                {
                    bool isSharedByVisible = allFaces.Any(f => !f.Equals(face) && visibleFaces.Contains(f) && f.edges.Contains(edge));
                    if (!isSharedByVisible)
                        horizon.Add(edge);
                }
            }

            return horizon.Distinct().ToList();
        }
    }
}