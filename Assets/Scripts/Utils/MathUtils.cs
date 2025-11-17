using Delaunay;
using UnityEngine;

namespace Utils
{
    public class MathUtils : MonoBehaviour
    {
        public static float SignedVolume(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            return Vector3.Dot(Vector3.Cross(b - a, c - a), d - a) / 6f;
        }

        public static bool IsPointInsideMesh(Vector3 point, Mesh mesh, Transform transform)
        {
            Vector3[] directions =
            {
                Vector3.right,
                Vector3.up,
                Vector3.forward
            };

            int insideVotes = 0;

            foreach (var dir in directions)
            {
                if (RaycastMeshIntersectionCount(mesh, point, dir, transform) % 2 == 1)
                    insideVotes++;
            }

            return insideVotes >= 2;
        }

        private static int RaycastMeshIntersectionCount(Mesh mesh, Vector3 point, Vector3 dir, Transform transform)
        {
            int count = 0;
            Vector3[] verts = mesh.vertices;
            int[] tris = mesh.triangles;

            for (int i = 0; i < tris.Length; i += 3)
            {
                Vector3 v0 = transform.TransformPoint(verts[tris[i]]);
                Vector3 v1 = transform.TransformPoint(verts[tris[i + 1]]);
                Vector3 v2 = transform.TransformPoint(verts[tris[i + 2]]);

                if (IntersectTriangle(new Triangle3D(v0, v1, v2), new Ray(point, dir), out Vector3 intersection))
                    count++;
            }

            return count;
        }

        public static bool IntersectTriangle(Triangle3D triangle, Ray ray, out Vector3 intersection)
        {
            const float EPSILON = 0.0000001f;
            intersection = Vector3.zero;

            Vector3 edge1 = triangle.b - triangle.a;
            Vector3 edge2 = triangle.c - triangle.a;
            Vector3 h = Vector3.Cross(ray.direction, edge2);
            float a = Vector3.Dot(edge1, h);

            if (a > -EPSILON && a < EPSILON)
                return false;

            float f = 1.0f / a;
            Vector3 s = ray.origin - triangle.a;
            float u = f * Vector3.Dot(s, h);
            if (u < 0.0f || u > 1.0f)
                return false;

            Vector3 q = Vector3.Cross(s, edge1);
            float v = f * Vector3.Dot(ray.direction, q);
            if (v < 0.0f || u + v > 1.0f)
                return false;

            float t = f * Vector3.Dot(edge2, q);
            if (t > EPSILON)
            {
                intersection = ray.origin + ray.direction * t;
                return true;
            }

            return false;
        }

        public static bool IsPointInTriangle(Triangle3D triangle, Vector3 point)
        {
            Vector3 v0 = triangle.c - triangle.a;
            Vector3 v1 = triangle.b - triangle.a;
            Vector3 v2 = point - triangle.a;

            float dot00 = Vector3.Dot(v0, v0);
            float dot01 = Vector3.Dot(v0, v1);
            float dot02 = Vector3.Dot(v0, v2);
            float dot11 = Vector3.Dot(v1, v1);
            float dot12 = Vector3.Dot(v1, v2);

            float denom = dot00 * dot11 - dot01 * dot01;
            if (Mathf.Abs(denom) < 1e-8f)
                return false;

            float u = (dot11 * dot02 - dot01 * dot12) / denom;
            float v = (dot00 * dot12 - dot01 * dot02) / denom;

            return (u >= 0) && (v >= 0) && (u + v <= 1);
        }
    }
}