using System.Collections.Generic;
using System.Linq;
using Delaunay;
using UnityEngine;
using Voronoi;

namespace Fragment
{
    [RequireComponent(typeof(Voronoi2DAlgorithm))]
    public class Fragment2D : MonoBehaviour
    {
        [SerializeField] private Material voronoiCellMaterial;
        [SerializeField] private int nbOfTimesToCompute = 100;
        private Voronoi2DAlgorithm _voronoiAlgorithm;
        private List<VoronoiCell2D> _voronoiCells;
        private List<Polygon2D> _voronoiPolygons;
        private List<float> _timeSpent = new();

        private void Start()
        {
            _voronoiAlgorithm = GetComponent<Voronoi2DAlgorithm>();
            for (int i = 0; i < nbOfTimesToCompute; i++)
            {
                float startTime = Time.realtimeSinceStartup;
                _voronoiCells = _voronoiAlgorithm.Compute();
                CreateVoronoiCellsMesh();
                float endTime = Time.realtimeSinceStartup;
                _timeSpent.Add(endTime - startTime);
            }

            CreateFileTimer();
        }

        private void CreateFileTimer()
        {
            string filePath = Application.dataPath + "/Fragment2D_Timer.csv";
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
            {
                file.WriteLine("Index,Time(seconds)");

                for (int i = 0; i < _timeSpent.Count; i++)
                {
                    file.WriteLine($"{_timeSpent[i]}");
                }

                file.WriteLine($","); 
                file.WriteLine($"Average,{_timeSpent.Average()}");
            }

            Debug.Log($"Timer data saved to {filePath}");
        }

        private List<Polygon2D> ClipPolygonToRect()
        {
            List<Edge2D> edgesPlane = GetEdgesFromPlane();

            Polygon2D planePolygon = new Polygon2D(edgesPlane.Select(e => e.p1).ToList());
            List<Polygon2D> polygons = new();
            foreach (VoronoiCell2D cell in _voronoiCells)
            {
                if (!cell.IsInside(planePolygon) || planePolygon.points.Contains(cell.center))
                {
                    List<Vector2> points = new();
                    foreach (Edge2D edgeCell in cell.edges)
                    {
                        if (edgeCell.IsInside(planePolygon))
                        {
                            points.AddRange(edgeCell.points);
                        }
                        else
                        {
                            // Check intersections with the edges of the plane bounds
                            foreach (Edge2D edgePlane in edgesPlane)
                            {
                                if (edgePlane.GetIntersection(edgeCell, out var intersection))
                                {
                                    points.Add(intersection);
                                }
                            }

                            if (planePolygon.IsPointInside(edgeCell.p2))
                            {
                                points.Add(edgeCell.p2);
                            }

                            if (planePolygon.IsPointInside(edgeCell.p1))
                            {
                                points.Add(edgeCell.p1);
                            }
                        }
                    }

                    if (points.Count > 0)
                    {
                        if (planePolygon.points.Contains(cell.center))
                        {
                            points.Add(cell.center);
                        }

                        polygons.Add(new Polygon2D(points));
                    }
                }
                else
                {
                    polygons.Add(new Polygon2D(cell.points));
                }
            }

            _voronoiPolygons = polygons;
            return polygons;
        }

        private void CreateVoronoiCellsMesh()
        {
            List<Polygon2D> polygons = ClipPolygonToRect();
            _voronoiPolygons = polygons;
            GameObject voronoiCellsObject = new GameObject("VoronoiCells");
            foreach (Polygon2D polygon in polygons)
            {
                Mesh mesh = new Mesh();
                mesh.Clear();


                List<Triangle2D> triangles = Delaunay2DAlgorithm.Triangulate(polygon.points);
                List<Vector3> vertices = new List<Vector3>();
                List<int> indices = new List<int>();

                int vertexOffset = 0;
                foreach (Triangle2D tri in triangles)
                {
                    foreach (Vector3 v in tri.vertices)
                        vertices.Add(v);

                    indices.Add(vertexOffset);
                    indices.Add(vertexOffset + 1);
                    indices.Add(vertexOffset + 2);
                    vertexOffset += 3;
                }

                mesh.vertices = vertices.ToArray();
                mesh.triangles = indices.ToArray();
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();

                GameObject cellObject = new GameObject("VoronoiCell");
                cellObject.transform.SetParent(voronoiCellsObject.transform);
                cellObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                MeshFilter meshFilter = cellObject.AddComponent<MeshFilter>();
                meshFilter.mesh = mesh;

                MeshRenderer renderer = cellObject.AddComponent<MeshRenderer>();
                renderer.material = voronoiCellMaterial;


                MeshCollider meshCollider = cellObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = mesh;
                meshCollider.convex = true;

                cellObject.AddComponent<Rigidbody>();
            }

            Destroy(gameObject);
        }

        private List<Edge2D> GetEdgesFromPlane()
        {
            Bounds planeBounds = GetComponent<MeshFilter>().sharedMesh.bounds;
            List<Edge2D> edgesPlane = new List<Edge2D>();
            edgesPlane.Add(new Edge2D(
                new Vector2(planeBounds.min.x + transform.localPosition.x,
                    planeBounds.min.z + transform.localPosition.z),
                new Vector2(planeBounds.max.x + transform.localPosition.x,
                    planeBounds.min.z + transform.localPosition.z)));
            edgesPlane.Add(new Edge2D(
                new Vector2(planeBounds.max.x + transform.localPosition.x,
                    planeBounds.min.z + transform.localPosition.z),
                new Vector2(planeBounds.max.x + transform.localPosition.x,
                    planeBounds.max.z + transform.localPosition.z)));
            edgesPlane.Add(new Edge2D(
                new Vector2(planeBounds.max.x + transform.localPosition.x,
                    planeBounds.max.z + transform.localPosition.z),
                new Vector2(planeBounds.min.x + transform.localPosition.x,
                    planeBounds.max.z + transform.localPosition.z)));
            edgesPlane.Add(new Edge2D(
                new Vector2(planeBounds.min.x + transform.localPosition.x,
                    planeBounds.max.z + transform.localPosition.z),
                new Vector2(planeBounds.min.x + transform.localPosition.x,
                    planeBounds.min.z + transform.localPosition.z)));
            return edgesPlane;
        }
    }
}