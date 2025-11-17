using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    public class EarClipping
    {
        public static List<int> Triangulate(List<Vector2> points)
        {
            List<int> indices = new List<int>();

            // Si moins de 3 points, rien à faire
            if (points.Count < 3)
                return indices;

            // Liste des indices des sommets dans l’ordre (initialement 0..n-1)
            List<int> vertexIndices = new List<int>();
            for (int i = 0; i < points.Count; i++)
                vertexIndices.Add(i);

            int counter = 0;  // compteur de sécurité

            while (vertexIndices.Count > 3 && counter < 10000)
            {
                bool earFound = false;

                for (int i = 0; i < vertexIndices.Count; i++)
                {
                    int prevIndex = vertexIndices[(i - 1 + vertexIndices.Count) % vertexIndices.Count];
                    int currIndex = vertexIndices[i];
                    int nextIndex = vertexIndices[(i + 1) % vertexIndices.Count];

                    Vector2 prev = points[prevIndex];
                    Vector2 curr = points[currIndex];
                    Vector2 next = points[nextIndex];

                    if (IsConvex(prev, curr, next))
                    {
                        bool hasPointInside = false;

                        // Vérifie qu’aucun autre point n’est dans le triangle (prev, curr, next)
                        for (int j = 0; j < vertexIndices.Count; j++)
                        {
                            if (j == (i - 1 + vertexIndices.Count) % vertexIndices.Count ||
                                j == i ||
                                j == (i + 1) % vertexIndices.Count)
                                continue;

                            Vector2 testPoint = points[vertexIndices[j]];
                            if (PointInTriangle(testPoint, prev, curr, next))
                            {
                                hasPointInside = true;
                                break;
                            }
                        }

                        if (!hasPointInside)
                        {
                            // C’est une oreille => on ajoute ce triangle et on supprime currIndex
                            indices.Add(prevIndex);
                            indices.Add(currIndex);
                            indices.Add(nextIndex);

                            vertexIndices.RemoveAt(i);
                            earFound = true;
                            break;
                        }
                    }
                }

                if (!earFound)
                {
                    // Pas d’oreille trouvée, polygone peut être mal défini
                    break;
                }

                counter++;
            }

            // Il reste 3 indices => dernier triangle
            if (vertexIndices.Count == 3)
            {
                indices.Add(vertexIndices[0]);
                indices.Add(vertexIndices[1]);
                indices.Add(vertexIndices[2]);
            }

            return indices;
        }

        static bool IsConvex(Vector2 a, Vector2 b, Vector2 c)
        {
            // Produit vectoriel pour savoir si l’angle est convexe (orientation CCW)
            return Cross(b - a, c - b) > 0;
        }

        static float Cross(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            // Méthode barycentrique pour savoir si p est dans triangle abc
            Vector2 v0 = c - a;
            Vector2 v1 = b - a;
            Vector2 v2 = p - a;

            float dot00 = Vector2.Dot(v0, v0);
            float dot01 = Vector2.Dot(v0, v1);
            float dot02 = Vector2.Dot(v0, v2);
            float dot11 = Vector2.Dot(v1, v1);
            float dot12 = Vector2.Dot(v1, v2);

            float denom = dot00 * dot11 - dot01 * dot01;
            if (Mathf.Approximately(denom, 0))
                return false;

            float u = (dot11 * dot02 - dot01 * dot12) / denom;
            float v = (dot00 * dot12 - dot01 * dot02) / denom;

            return (u >= 0) && (v >= 0) && (u + v <= 1);
        }
    }
}
