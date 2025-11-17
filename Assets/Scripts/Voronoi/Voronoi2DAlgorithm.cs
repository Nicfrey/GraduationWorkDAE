using System;
using System.Collections.Generic;
using System.Linq;
using Delaunay;
using UnityEngine;

namespace Voronoi
{
    [RequireComponent(typeof(Delaunay2DAlgorithm))]
    public class Voronoi2DAlgorithm : MonoBehaviour
    {
        private Delaunay2DAlgorithm _delaunayAlgorithm;
        private List<Triangle2D> _triangles;
        private List<VoronoiCell2D> _voronoiCells;

        private void Awake()
        {
            _delaunayAlgorithm = GetComponent<Delaunay2DAlgorithm>();
        }

        public List<VoronoiCell2D> Compute()
        {
            _delaunayAlgorithm.GenerateRandomPoints();
            _triangles = _delaunayAlgorithm.Compute();

            List<VoronoiCell2D> voronoiCells = new List<VoronoiCell2D>();

            foreach (Vector2 point in _delaunayAlgorithm.Points)
            {
                List<Triangle2D> incidentTriangles = _triangles.Where(t => t.HasPoint(point)).ToList();

                List<Vector2> circumcenters = incidentTriangles.Select(t => t.GetCircumcenter()).ToList();

                circumcenters = circumcenters.OrderBy(c => Mathf.Atan2(c.y - point.y, c.x - point.x)).ToList();

                List<Edge2D> edges = new();
                for (int i = 0; i < circumcenters.Count; ++i)
                {
                    Vector2 start = circumcenters[i];
                    Vector2 end = circumcenters[(i + 1) % circumcenters.Count];
                    edges.Add(new Edge2D(start, end));
                }

                voronoiCells.Add(new VoronoiCell2D(point, edges));
            }

            _voronoiCells = voronoiCells;
            return voronoiCells;
        }

        private void OnDrawGizmos()
        {
            if (_voronoiCells != null && _voronoiCells.Count > 0)
            {
                Gizmos.color = Color.yellow;
                foreach (VoronoiCell2D cell in _voronoiCells)
                {
                    cell.DrawGizmos();
                }
            }
        }
    }
}