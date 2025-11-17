using System;
using UnityEngine;

public class Prefracture : MonoBehaviour
{
    [SerializeField] private GameObject startingObject;
    [SerializeField] private GameObject[] fragments;
    private bool _isFractured = false;


    private void Update()
    {
        // Raycast to check if the mouse is over the starting object
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.gameObject == startingObject && !_isFractured)
            {
                // Check if the left mouse button is pressed
                if (Input.GetMouseButtonDown(0))
                {
                    _isFractured = true;
                    StartFracture();
                }
            }
        }
        
    }

    private void StartFracture()
    {
        foreach (GameObject fragment in fragments)
        {
            fragment.SetActive(true);
            fragment.AddComponent<Rigidbody>();
        }
        startingObject.SetActive(false);
    }
}
