using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Fragment;
using UnityEngine;

public class Benchmark3D : MonoBehaviour
{
    [SerializeField] private int nbOfTimesToCompute = 100;
    [SerializeField] private GameObject prefabToInstantiate;
    private List<float> _timeSpent = new List<float>();
    private List<Fragment3D> _fragments = new List<Fragment3D>();
    
    private void Start()
    {
        for (int i = 0; i < nbOfTimesToCompute; i++)
        {
            GameObject go = Instantiate(prefabToInstantiate, transform.position, Quaternion.identity);
            Fragment3D fragment = go.GetComponent<Fragment3D>();
            _fragments.Add(fragment);
        }

        StartCoroutine(CreateFile());
    }

    private IEnumerator CreateFile()
    {
        yield return new WaitUntil(() => _fragments.Count(f => f.isComputing == false) == nbOfTimesToCompute);
        CreateFileTimer();
    }
    
    private void CreateFileTimer()
    {
        string filePath = Application.dataPath + "/Fragment3D_Timer.csv";
        using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
        {
            file.WriteLine("Time(seconds)");

            for (int i = 0; i < _timeSpent.Count; i++)
            {
                file.WriteLine($"{_timeSpent[i]}");
                Debug.Log(_timeSpent[i]);
            }

            file.WriteLine($",");
            file.WriteLine($"Average,{_timeSpent.Average()}");
        }

        Debug.Log($"Timer data saved to {filePath}");
    }
}
