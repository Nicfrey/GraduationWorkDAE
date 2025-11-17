using UnityEngine;
using UnityEngine.UI;

namespace VoronoiImage
{
    public class VoronoiDiagram : MonoBehaviour
    {
        private int _imageSize;
        private RawImage _image;

        [SerializeField] private Color[] possibleColors;
        [SerializeField] private int gridSize = 10;
        private int _pixelsPerCell;
        private Vector2Int[,] _points;
        private Color[,] _colors;

        private void Awake()
        {
            _image = GetComponent<RawImage>();
            _imageSize = Mathf.RoundToInt(_image.GetComponent<RectTransform>().sizeDelta.x);

            GenerateDiagram();
            GeneratePoints();
        }

        private void GenerateDiagram()
        {
            Texture2D texture = new Texture2D(_imageSize, _imageSize);
            texture.filterMode = FilterMode.Point;
            _pixelsPerCell = _imageSize / gridSize;
            GeneratePoints();

            for (int x = 0; x < _imageSize; x++)
            {
                for (int y = 0; y < _imageSize; y++)
                {
                    texture.SetPixel(x, y, Color.white);
                }
            }

            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    texture.SetPixel(_points[i, j].x, _points[i, j].y, _colors[i,j]);
                }
            }

            for (int i = 0; i < _imageSize; i++)
            {
                for (int j = 0; j < _imageSize; j++)
                {
                    float nearestDistance = Mathf.Infinity;
                    Vector2Int nearestPoint = new Vector2Int();
                    for (int a = -1; a < 2; a++)
                    {
                        for (int b = -1; b < 2; b++)
                        {
                            int gridX = i / _pixelsPerCell;
                            int gridY = j / _pixelsPerCell;
                            
                            int x = gridX + a;
                            int y = gridY + b;

                            if (x < 0 || x >= gridSize || y < 0 || y >= gridSize) continue;

                           
                            float distance = Vector2Int.Distance(new Vector2Int(i,j), _points[x, y]);
                            if (distance < nearestDistance)
                            {
                                nearestDistance = distance;
                                nearestPoint = new Vector2Int(x,y);
                            }
                        }
                    }
                    texture.SetPixel(i,j, _colors[nearestPoint.x, nearestPoint.y]);
                }
            }

            texture.Apply();
            _image.texture = texture;
        }
        

        private void GeneratePoints()
        {
            _points = new Vector2Int[gridSize, gridSize];
            _colors = new Color[gridSize, gridSize];
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    _points[i, j] = new Vector2Int(i * _pixelsPerCell + Random.Range(0, _pixelsPerCell),
                        j * _pixelsPerCell + Random.Range(0, _pixelsPerCell));
                    _colors[i, j] = possibleColors[Mathf.RoundToInt(Random.Range(0,possibleColors.Length - 1))];
                }
            }
        }
    }
}