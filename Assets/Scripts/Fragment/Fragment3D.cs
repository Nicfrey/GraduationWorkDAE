using System.Collections;
using System.Threading;
using Delaunay;
using LibCSG;
using UnityEngine;
using Voronoi;

namespace Fragment
{
    [RequireComponent(typeof(Voronoi3DAlgorithm))]
    public class Fragment3D : MonoBehaviour
    {
        [SerializeField] private GameObject resultPrefab;
        [SerializeField] private Material voronoiCellMaterial;
        private Voronoi3DAlgorithm _voronoiAlgorithm;
        private Mesh _mesh;
        public float timeSpent = 0f;
        public bool isComputing = false;
        private CSGBrush _thisBrush;
        private CSGBrushOperation _CSGOp;

        private void Awake()
        {
            _mesh = GetComponent<MeshFilter>().sharedMesh;
            _voronoiAlgorithm = GetComponent<Voronoi3DAlgorithm>();

            _thisBrush = new CSGBrush(gameObject);
            _thisBrush.build_from_mesh(_mesh);
            _CSGOp = new CSGBrushOperation();
        }

        private void Start()
        {
            float startTime = Time.realtimeSinceStartup;
            _voronoiAlgorithm.StartCompute();
            // ClipPolygonsToMesh();
            float endTime = Time.realtimeSinceStartup;
            Debug.Log((endTime - startTime));
        }
        

        private void ClipPolygonsToMesh()
        {
            GameObject newObject = new GameObject("VoronoiResult")
            {
                transform =
                {
                    position = transform.position,
                    rotation = transform.rotation
                }
            };

            foreach (var voronoiCell in _voronoiAlgorithm.VoronoiCells)
            {
                Mesh voronoiMesh = CreateVoronoiMesh(voronoiCell);

                if (voronoiMesh.bounds.size.magnitude < 0.01f)
                    continue;

                CSGBrush voronoiBrush = new CSGBrush();
                voronoiBrush.build_from_mesh(voronoiMesh);

                CSGBrush result = new CSGBrush();
                _CSGOp.merge_brushes(Operation.OPERATION_INTERSECTION, _thisBrush, voronoiBrush, ref result,
                    0.025f);

                Mesh resultMesh = result.getMesh();

                GameObject resultObject = Instantiate(resultPrefab, newObject.transform);
                resultObject.GetComponent<MeshFilter>().sharedMesh =
                    resultMesh;
                resultObject.GetComponent<MeshCollider>().sharedMesh =
                    resultMesh;

                resultObject.AddComponent<Rigidbody>();
                Destroy(voronoiMesh);
                Destroy(result.obj);
                Destroy(voronoiBrush.obj);
            }

            Destroy(gameObject);
            isComputing = false;
        }

        private Mesh CreateVoronoiMesh(VoronoiCell cell)
        {
            Mesh mesh = new Mesh();

            mesh.SetVertices(cell.vertices);
            mesh.SetTriangles(cell.triangles, 0);
            mesh.SetNormals(cell.normals);
            mesh.RecalculateBounds();

            return mesh;
        }
    }
}