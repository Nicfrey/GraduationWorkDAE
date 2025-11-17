using System.Collections.Generic;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public static class MeshUtils
{
    public static List<Vector2> ProjectPointsOnPlane(List<Vector3> points, Vector3 planePoint, Vector3 planeNormal)
    {
        List<Vector2> projectedPoints = new List<Vector2>();
    
        planeNormal.Normalize();

        Vector3 arbitrary = (Mathf.Abs(Vector3.Dot(planeNormal, Vector3.right)) < 0.99f) ? Vector3.right : Vector3.up;

        Vector3 u = Vector3.Cross(planeNormal, arbitrary).normalized;
        Vector3 v = Vector3.Cross(planeNormal, u);

        foreach (var p in points)
        {
            Vector3 w = p - planePoint;
            float x = Vector3.Dot(w, u);
            float y = Vector3.Dot(w, v);
            projectedPoints.Add(new Vector2(x, y));
        }
        return projectedPoints;
    }
    
    public static List<Vector2> ComputeConvexHull(List<Vector2> points)
    {
        if (points.Count <= 3)
            return new List<Vector2>(points); 

        points.Sort((a, b) =>
        {
            int compX = a.x.CompareTo(b.x);
            return compX != 0 ? compX : a.y.CompareTo(b.y);
        });

        List<Vector2> lower = new List<Vector2>();
        List<Vector2> upper = new List<Vector2>();

        foreach (var p in points)
        {
            while (lower.Count >= 2 && Cross(lower[lower.Count - 2], lower[lower.Count - 1], p) <= 0)
            {
                lower.RemoveAt(lower.Count - 1);
            }
            lower.Add(p);
        }

        for (int i = points.Count - 1; i >= 0; i--)
        {
            var p = points[i];
            while (upper.Count >= 2 && Cross(upper[upper.Count - 2], upper[upper.Count - 1], p) <= 0)
            {
                upper.RemoveAt(upper.Count - 1);
            }
            upper.Add(p);
        }

        lower.RemoveAt(lower.Count - 1);
        upper.RemoveAt(upper.Count - 1);
        lower.AddRange(upper);

        return lower;
    }

    private static float Cross(Vector2 O, Vector2 A, Vector2 B)
    {
        return (A.x - O.x) * (B.y - O.y) - (A.y - O.y) * (B.x - O.x);
    }

    public static bool ArePointsCoplanar(List<Vector3> points, float epsilon = 1e-6f)
    {
        if (points.Count < 4)
            return true; 

        Vector3 p0 = points[0];
        Vector3 p1 = Vector3.zero;
        Vector3 p2 = Vector3.zero;
        bool found = false;

        for (int i = 1; i < points.Count && !found; i++)
        {
            if (Vector3.Distance(points[i], p0) > epsilon)
            {
                p1 = points[i];
                found = true;
            }
        }
        if (!found) return true;
        
        found = false;
        Vector3 v01 = p1 - p0;
        for (int i = 2; i < points.Count && !found; i++)
        {
            Vector3 v02 = points[i] - p0;
            Vector3 cross = Vector3.Cross(v01, v02);
            if (cross.sqrMagnitude > epsilon * epsilon)
            {
                p2 = points[i];
                found = true;
            }
        }
        if (!found) return true; 

        Vector3 normal = Vector3.Cross(p1 - p0, p2 - p0).normalized;

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 v = points[i] - p0;
            float distanceFromPlane = Mathf.Abs(Vector3.Dot(v, normal));
            if (distanceFromPlane > epsilon)
            {
                return false;
            }
        }
        return true;
    }

    public static void ComputePlane(List<Vector3> points, out Vector3 planeNormal, out Vector3 planePoint)
    {
        planePoint = points[0];
        Vector3 v1 = points[1] - planePoint;
        Vector3 v2 = points[2] - planePoint;
        planeNormal = Vector3.Cross(v1, v2).normalized;
    }
    
    public static List<Vector3> ReprojectPointsTo3D(List<Vector2> points, Vector3 planePoint, Vector3 planeNormal)
    {
        Vector3 arbitrary = (Mathf.Abs(Vector3.Dot(planeNormal, Vector3.right)) < 0.99f) ? Vector3.right : Vector3.up;
        Vector3 u = Vector3.Cross(planeNormal, arbitrary).normalized;
        Vector3 v = Vector3.Cross(planeNormal, u);

        var points3D = new List<Vector3>();
        foreach(var p in points)
        {
            Vector3 p3d = planePoint + u * p.x + v * p.y;
            points3D.Add(p3d);
        }
        return points3D;
    }
    
    public static bool ArePointsColinear(List<Vector2> points, float epsilon = 1e-6f)
    {
        if (points.Count <= 2)
            return true;

        Vector2 p0 = points[0];
        Vector2 p1 = points[1];
        Vector2 dir = p1 - p0;

        for (int i = 2; i < points.Count; i++)
        {
            Vector2 pi = points[i];
            Vector2 v = pi - p0;
            float cross = dir.x * v.y - dir.y * v.x;
            if (Mathf.Abs(cross) > epsilon)
            {
                return false;
            }
        }
        return true;
    }

    public static List<Vector3> HandleColinearPoints(List<Vector2> points, Vector3 planePoint, Vector3 planeNormal)
    {
        Vector2 minPoint = points[0];
        Vector2 maxPoint = points[0];
        foreach (var p in points)
        {
            if (p.x < minPoint.x || (Mathf.Approximately(p.x, minPoint.x) && p.y < minPoint.y))
                minPoint = p;
            if (p.x > maxPoint.x || (Mathf.Approximately(p.x, maxPoint.x) && p.y > maxPoint.y))
                maxPoint = p;
        }

        return new List<Vector3> { ReprojectPointTo3D(minPoint, planePoint, planeNormal), ReprojectPointTo3D(maxPoint, planePoint, planeNormal) };
    }

    public static Vector3 ReprojectPointTo3D(Vector2 point, Vector3 planePoint, Vector3 planeNormal)
    {
        Vector3 arbitrary = Mathf.Abs(Vector3.Dot(planeNormal, Vector3.right)) < 0.99f ? Vector3.right : Vector3.up;
        Vector3 u = Vector3.Cross(planeNormal, arbitrary).normalized;
        Vector3 v = Vector3.Cross(planeNormal, u);
        return planePoint + u * point.x + v * point.y;
    }
    
}
