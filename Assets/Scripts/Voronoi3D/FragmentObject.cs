using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Voronoi3D
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshCollider))]
    public class FragmentObject : MonoBehaviour
    {
        [SerializeField] private int gridSize = 10;
        private Mesh _mesh;
        private Vector3[,,] _points;
        private Vector3 _sizePerCell;

        private void Awake()
        {
            _mesh = GetComponent<MeshFilter>().sharedMesh;
            GeneratePoints();
        }

        private void OnGUI()
        {
            if (GUI.Button(new Rect(10, 10, 100, 30), "Generate"))
            {
                GeneratePoints();
                Fragment();
            }
        }

        private void Fragment()
        {
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    for (int z = 0; z < gridSize; z++)
                    {
                        
                    }
                }
            }
        }

        private void GeneratePoints()
        {
            _sizePerCell = new Vector3(_mesh.bounds.size.x / gridSize,
                _mesh.bounds.size.y / gridSize,
                _mesh.bounds.size.z / gridSize);
            _points = new Vector3[gridSize, gridSize, gridSize];
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    for (int z = 0; z < gridSize; z++)
                    {
                        _points[x, y, z] = new Vector3(x * _sizePerCell.x + Random.Range(0, _sizePerCell.x),
                            y * _sizePerCell.y + Random.Range(0, _sizePerCell.y),
                            z * _sizePerCell.z + Random.Range(0, _sizePerCell.z)) - _mesh.bounds.extents;
                    }
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + GetComponent<MeshFilter>().sharedMesh.bounds.center,
                GetComponent<MeshFilter>().sharedMesh.bounds.size);
            if (_points != null && gridSize > 0)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    for (int y = 0; y < gridSize; y++)
                    {
                        for (int z = 0; z < gridSize; z++)
                        {
                            Gizmos.color = Color.blue;
                            Gizmos.DrawWireSphere(_points[x, y, z] , 0.01f);
                        }
                    }
                }
            }
        }
    }
}