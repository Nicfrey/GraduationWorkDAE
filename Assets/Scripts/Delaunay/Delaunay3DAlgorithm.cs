using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Delaunay
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshCollider))]
    public class Delaunay3DAlgorithm : MonoBehaviour
    {
        public int nbOfPoints;
        private List<Vector3> _points = new();
        public List<Vector3> Points => _points;
        private List<Vector3> _pointsWithoutMeshPoints = new();
        
        private List<Tetrahedron> _tetrahedra = new();
        public List<Tetrahedron> Tetrahedra => _tetrahedra;
        private Tetrahedron _superTetrahedron;
        private Mesh _mesh;

        private void Awake()
        {
            _mesh = GetComponent<MeshFilter>().sharedMesh;
        }

        public void GenerateRandomPoints()
        {
            Bounds bounds = _mesh.bounds;
            _points.Clear();
            
            _points.Add(new Vector3(bounds.min.x + transform.position.x,
                bounds.min.y + transform.position.y,
                bounds.min.z + transform.position.z));
            _points.Add(new Vector3(bounds.max.x + transform.position.x,
                bounds.min.y + transform.position.y,
                bounds.min.z + transform.position.z));
            _points.Add(new Vector3(bounds.min.x + transform.position.x,
                bounds.max.y + transform.position.y,
                bounds.min.z + transform.position.z));
            _points.Add(new Vector3(bounds.max.x + transform.position.x,
                bounds.max.y + transform.position.y,
                bounds.min.z + transform.position.z));
            _points.Add(new Vector3(bounds.min.x + transform.position.x,
                bounds.min.y + transform.position.y,
                bounds.max.z + transform.position.z));
            _points.Add(new Vector3(bounds.max.x + transform.position.x,
                bounds.min.y + transform.position.y,
                bounds.max.z + transform.position.z));
            _points.Add(new Vector3(bounds.min.x + transform.position.x,
                bounds.max.y + transform.position.y,
                bounds.max.z + transform.position.z));
            _points.Add(new Vector3(bounds.max.x + transform.position.x,
                bounds.max.y + transform.position.y,
                bounds.max.z + transform.position.z));
            
            for (int i = 0; i < nbOfPoints; i++)
            {
                Vector3 newPoint = new Vector3(
                    Random.Range(transform.position.x + bounds.min.x * transform.lossyScale.x,
                        transform.position.x + bounds.max.x * transform.lossyScale.x),
                    Random.Range(transform.position.y + bounds.min.y * transform.lossyScale.x,
                        transform.position.y + bounds.max.y * transform.lossyScale.x),
                    Random.Range(transform.position.z + bounds.min.z * transform.lossyScale.x,
                        transform.position.z + bounds.max.z * transform.lossyScale.x));
                if (IsPointInsideMesh(newPoint))
                {
                    _points.Add(newPoint);
                    _pointsWithoutMeshPoints.Add(newPoint);
                }
            }
        }

        private bool IsPointInsideMesh(Vector3 point)
        {
            int hitCount = 0;

            Vector3[] vertices = _mesh.vertices;
            int[] triangles = _mesh.triangles;

            Vector3 direction = Vector3.right;
            Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 v0 = localToWorldMatrix.MultiplyPoint3x4(vertices[triangles[i]]);
                Vector3 v1 = localToWorldMatrix.MultiplyPoint3x4(vertices[triangles[i + 1]]);
                Vector3 v2 = localToWorldMatrix.MultiplyPoint3x4(vertices[triangles[i + 2]]);

                if (RayIntersectsTriangle(point, direction, v0, v1, v2))
                    hitCount++;
            }

            return hitCount % 2 == 1;
        }

        private bool RayIntersectsTriangle(Vector3 origin, Vector3 direction, Vector3 v0, Vector3 v1, Vector3 v2)
        {
            const float EPSILON = 1e-6f;
            Vector3 edge1 = v1 - v0;
            Vector3 edge2 = v2 - v0;

            Vector3 h = Vector3.Cross(direction, edge2);
            float a = Vector3.Dot(edge1, h);
            if (a > -EPSILON && a < EPSILON)
                return false;

            float f = 1.0f / a;
            Vector3 s = origin - v0;
            float u = f * Vector3.Dot(s, h);
            if (u < 0.0 || u > 1.0)
                return false;

            Vector3 q = Vector3.Cross(s, edge1);
            float v = f * Vector3.Dot(direction, q);
            if (v < 0.0 || u + v > 1.0)
                return false;

            float t = f * Vector3.Dot(edge2, q);
            return t > EPSILON;
        }

        public void StartCompute()
        {
            Compute();
        }

        private void Compute()
        {
            _tetrahedra.Clear();
            _superTetrahedron = FindFirstTetrahedron(_points);
            _tetrahedra.Add(_superTetrahedron);

            for (int i = 0; i < _points.Count; ++i)
            {
                List<Tetrahedron> badTetrahedronList = new();
                foreach (Tetrahedron tetrahedron in _tetrahedra)
                {
                    if (tetrahedron.IsPointInCircumsphere(_points[i]))
                    {
                        badTetrahedronList.Add(tetrahedron);
                    }
                }


                HashSet<Triangle3DUnique> faceSet = new();
                foreach (Tetrahedron badTetrahedron in badTetrahedronList)
                {
                    foreach (Triangle3D triangle in badTetrahedron.triangles)
                    {
                        var tri = new Triangle3DUnique(triangle.a, triangle.b, triangle.c);
                        if (!faceSet.Add(tri))
                        {
                            faceSet.Remove(tri);
                        }
                    }
                }

                foreach (Tetrahedron badTetrahedron in badTetrahedronList)
                {
                    _tetrahedra.Remove(badTetrahedron);
                }

                foreach (var tri in faceSet)
                {
                    Tetrahedron tetrahedron = new Tetrahedron(tri.a, tri.b, tri.c, _points[i]);
                    _tetrahedra.Add(tetrahedron);
                }
            }
            
            _tetrahedra = _tetrahedra.Distinct().ToList();

            _tetrahedra = _tetrahedra.Where(t => !_superTetrahedron.ContainsVertex(t.a) &&
                                                 !_superTetrahedron.ContainsVertex(t.b) &&
                                                 !_superTetrahedron.ContainsVertex(t.c) &&
                                                 !_superTetrahedron.ContainsVertex(t.d)).ToList();
        }

        private static Tetrahedron FindFirstTetrahedron(List<Vector3> points)
        {
            float minX = points.Min(p => p.x);
            float maxX = points.Max(p => p.x);
            float minY = points.Min(p => p.y);
            float maxY = points.Max(p => p.y);
            float minZ = points.Min(p => p.z);
            float maxZ = points.Max(p => p.z);

            float sizeX = maxX - minX;
            float sizeY = maxY - minY;
            float sizeZ = maxZ - minZ;
            float deltaMax = Mathf.Max(sizeX, Mathf.Max(sizeY, sizeZ));
            Vector3 mid = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, (minZ + maxZ) / 2);

            Vector3 p1 = new Vector3(mid.x, mid.y + 3 * deltaMax, mid.z);
            Vector3 p2 = new Vector3(mid.x - 2 * deltaMax, mid.y - deltaMax, mid.z - deltaMax);
            Vector3 p3 = new Vector3(mid.x + 2 * deltaMax, mid.y - deltaMax, mid.z - deltaMax);
            Vector3 p4 = new Vector3(mid.x, mid.y - deltaMax, mid.z + 2 * deltaMax);

            return new Tetrahedron(p1, p2, p3, p4);
        }
        
        private void OnDrawGizmos()
        {
            if (_points == null) return;
            Gizmos.color = Color.red;
            foreach (var point in _pointsWithoutMeshPoints)
            {
                Gizmos.DrawSphere(point, 0.1f);
            }

            if (_tetrahedra.Count == 0) return;

            foreach (var tetrahedron in _tetrahedra)
            {
                Gizmos.color = Color.blue;
                tetrahedron.DrawGizmos();
            }
        }
        
    }
}