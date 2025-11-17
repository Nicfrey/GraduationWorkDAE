using System.Collections.Generic;
using UnityEngine;

public static class ClippingUtils
{
    public static List<Vector3> ClipTriangleAgainstPlane(Vector3 p1, Vector3 p2, Vector3 p3, Plane p)
    {
        List<Vector3> inputVertices = new List<Vector3> { p1, p2, p3 };
        List<Vector3> outputVertices = new List<Vector3>();
        
        for(int i = 0; i < 3; i++)
        {
            Vector3 currentVertex = inputVertices[i];
            Vector3 prevVertex = inputVertices[(i + 2) % 3];

            float currentDist = p.GetDistanceToPoint(currentVertex);
            float prevDist = p.GetDistanceToPoint(prevVertex);

            bool currentInside = currentDist <= 0;
            bool prevInside = prevDist <= 0;
            
            if (currentInside)
            {
                if (!prevInside)
                {
                    Vector3 intersectionPoint = IntersectEdgeWithPlane(prevVertex, currentVertex, p);
                    outputVertices.Add(intersectionPoint);
                }
                outputVertices.Add(currentVertex);
            }
            else if (prevInside)
            {
                Vector3 intersectionPoint = IntersectEdgeWithPlane(prevVertex,currentVertex, p);
                outputVertices.Add(intersectionPoint);
            }
        }
        return outputVertices;
    }
    
    public static Vector3 IntersectEdgeWithPlane(Vector3 p0, Vector3 p1, Plane plane)
    {
        Vector3 direction = p1 - p0;
        float denominator = Vector3.Dot(plane.normal, direction);
        if(Mathf.Abs(denominator) < 1e-6f)
        {
            return p0;
        }
        float t = -(Vector3.Dot(plane.normal, p0) + plane.distance) / denominator;
        return p0 + t * direction;
    }
    
    public static List<Vector3> ClipPolygonAgainstCell(List<Vector3> polygonVertices, List<Plane> cellPlanes)
    {
        List<Vector3> clippedPolygon = new List<Vector3>(polygonVertices);

        foreach (Plane plane in cellPlanes)
        {
            if (clippedPolygon.Count == 0) break;

            clippedPolygon = ClipPolygonAgainstPlane(clippedPolygon, plane);

            if (clippedPolygon.Count == 0)
            {
                // Le polygone est complètement à l'extérieur de ce plan
                break;
            }
        }

        return clippedPolygon;
    }

    // Clipper un polygone 3D contre un plan
    // Retourne la partie du polygone dans le demi-espace négatif du plan
    public static List<Vector3> ClipPolygonAgainstPlane(List<Vector3> polygonVertices, Plane clipPlane)
    {
        List<Vector3> outputVertices = new List<Vector3>();

        int count = polygonVertices.Count;

        for (int i = 0; i < count; i++)
        {
            Vector3 currentVertex = polygonVertices[i];
            Vector3 prevVertex = polygonVertices[(i + count - 1) % count];

            float currentDist = clipPlane.GetDistanceToPoint(currentVertex);
            float prevDist = clipPlane.GetDistanceToPoint(prevVertex);

            bool currentInside = currentDist <= 0;
            bool prevInside = prevDist <= 0;

            if (currentInside)
            {
                if (!prevInside)
                {
                    Vector3 intersection = IntersectEdgeWithPlane(prevVertex, currentVertex, clipPlane);
                    outputVertices.Add(intersection);
                }
                outputVertices.Add(currentVertex);
            }
            else if (prevInside)
            {
                Vector3 intersection = IntersectEdgeWithPlane(prevVertex, currentVertex, clipPlane);
                outputVertices.Add(intersection);
            }
        }
        return outputVertices;
    }
    
}
