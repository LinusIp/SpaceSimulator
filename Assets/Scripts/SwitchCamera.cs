using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class SwitchCamera : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera[] _cameras;
    private int _id = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.C))
        {
            _id++;
            if(_id >= _cameras.Length)
            {
                _id = 0;
                
            }
            SetLowPriority();
            SetHighestPriority();
        }
    }

    public void SetLowPriority()
    {
        foreach (var cam in _cameras)
        {
            cam.Priority = 10;
        }
    }

    public void SetHighestPriority()
    {
        _cameras[_id].GetComponent<CinemachineVirtualCamera>().Priority = 15;
    }
}
