using System.Collections.Generic;
using System.Linq;
using Delaunay;
using UnityEngine;

namespace Voronoi
{
    [RequireComponent(typeof(Delaunay3DAlgorithm))]
    public class Voronoi3DAlgorithm : MonoBehaviour
    {
        private Delaunay3DAlgorithm _delaunayAlgorithm;
        private List<VoronoiCell> _voronoiCells = new();
        public List<VoronoiCell> VoronoiCells => _voronoiCells;
        public bool IsComputing = false;


        public void StartCompute()
        {
            _delaunayAlgorithm = GetComponent<Delaunay3DAlgorithm>();
            _delaunayAlgorithm.GenerateRandomPoints();
            _delaunayAlgorithm.StartCompute();
            // CreateVoronoiCells(_delaunayAlgorithm.Tetrahedra);
        }
        

        private void CreateVoronoiCells(List<Tetrahedron> tetrahedron)
        {
            _voronoiCells.Clear();
            foreach (var point in _delaunayAlgorithm.Points)
            {
                List<Tetrahedron> incidentTetrahedra = tetrahedron.Where(t => t.ContainsVertex(point)).ToList();

                if (incidentTetrahedra.Count == 0)
                { 
                    continue;
                }


                List<Vector3> circumcenterPoints = incidentTetrahedra.Select(t => t.GetCircumcenter()).ToList();

                if (circumcenterPoints.Count <= 3)
                {
                    _voronoiCells.Add(HandleFewPointCase(circumcenterPoints));
                    continue;
                }

                if (circumcenterPoints.Count == 0)
                {
                    continue;
                }

                if (!MeshUtils.ArePointsCoplanar(circumcenterPoints))
                {
                    _voronoiCells.Add(new VoronoiCell(circumcenterPoints));
                }
                else
                {
                    MeshUtils.ComputePlane(circumcenterPoints, out var planePoint, out var planeNormal);

                    List<Vector2> projectedPoints =
                        MeshUtils.ProjectPointsOnPlane(circumcenterPoints, planePoint, planeNormal);

                    if (MeshUtils.ArePointsColinear(projectedPoints))
                    {
                        _voronoiCells.Add(new VoronoiCell(MeshUtils.HandleColinearPoints(projectedPoints,planePoint, planeNormal)));
                    }
                    else
                    {
                        List<Vector2> convexHull = MeshUtils.ComputeConvexHull(projectedPoints);
                        _voronoiCells.Add(
                            new VoronoiCell(MeshUtils.ReprojectPointsTo3D(convexHull, planePoint, planeNormal)));
                    }
                }
            }

            IsComputing = false;
        }

        private VoronoiCell HandleFewPointCase(List<Vector3> points)
        {
            if (points.Count == 1)
            {
                return new VoronoiCell(new List<Vector3> { points[0] });
            }

            if (points.Count == 2)
            {
                return new VoronoiCell(new List<Vector3> { points[0], points[1] });
            }

            Vector3 planePoint;
            Vector3 planeNormal;
            MeshUtils.ComputePlane(points, out planePoint, out planeNormal);
            List<Vector2> projected = MeshUtils.ProjectPointsOnPlane(points, planePoint, planeNormal);
            var hull2D = MeshUtils.ComputeConvexHull(projected);
            var hull3D = MeshUtils.ReprojectPointsTo3D(hull2D, planePoint, planeNormal);
            return new VoronoiCell(hull3D);
        }

        private void OnDrawGizmos()
        {
            if (_voronoiCells.Count > 0)
            {
                foreach (var kvp in _voronoiCells)
                {
                   kvp.DrawGizmos();
                }
            }
        }
    }
}