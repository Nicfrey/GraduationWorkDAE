using Parabox.CSG;
using UnityEngine;

public class CSGTest : MonoBehaviour
{
    [SerializeField]
    private GameObject objectA;
    [SerializeField]
    private GameObject objectB;
    
    private void Start()
    {
        if (objectA == null || objectB == null)
        {
            Debug.LogError("Object A or Object B is not assigned.");
            return;
        }
        
        PerformCSGOperations();
    }

    private void PerformCSGOperations()
    {
        Model model = CSG.Intersect(objectA, objectB);
        if (model == null)
        {
            Debug.LogError("CSG operation failed.");
            return;
        }
        GameObject resultObject = new GameObject("CSGResult");
        MeshFilter meshFilter = resultObject.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = resultObject.AddComponent<MeshRenderer>();
        meshFilter.sharedMesh = model.mesh;
        meshRenderer.material = new Material(Shader.Find("Standard"));
    }
}
