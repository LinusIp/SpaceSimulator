using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class spaceship_movement : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera _backCam;
    [SerializeField] private PlayableDirector _director;
    private bool _isSequence = false;
    [SerializeField] private CharacterController _controller;
    [SerializeField] private GameObject _spaceDust;
    private Vector3 _direction;
    private float _moveSpeed = 10f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            Application.Quit();
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            RestartScene();
        }

        _spaceDust.SetActive(true);

        float _horizontal = Input.GetAxis("Horizontal");
        float _vertical = Input.GetAxis("Vertical");

        // 1. Calculate direction relative to the spaceship's local orientation
        Vector3 localDirection = new Vector3(_horizontal, 0, _vertical);

        // 2. Convert the local direction to World Space so the CharacterController understands it
        Vector3 globalDirection = transform.TransformDirection(localDirection);

        // 3. Apply speed and move (Try a much larger speed like 50f or 100f for space scales)
        globalDirection *= _moveSpeed * Time.deltaTime;
        _controller.Move(globalDirection);

        // 4. Boost rotation speed (e.g., multiplier of 90f degrees per second instead of 3f)
        Vector3 rotation = new Vector3(0, _horizontal * 90f * Time.deltaTime, 0);
        this.transform.Rotate(rotation);

        if(Input.GetKeyDown(KeyCode.W))
        {
            _backCam.GetComponent<CinemachineVirtualCamera>().m_Lens.FieldOfView = 40;
        }
        if(Input.GetKeyUp(KeyCode.W))
        {
            _backCam.GetComponent<CinemachineVirtualCamera>().m_Lens.FieldOfView = 60;
        }


    }

    public void StartSequence()
    {
        if( _isSequence == false )
        {
            _director.Play();
            _isSequence = true;
        }
    }

    public void RestartScene()
    {
        // This gets the name of whatever scene you are currently playing
        string currentSceneName = SceneManager.GetActiveScene().name;

        // This reloads that exact scene from scratch, resetting everything
        SceneManager.LoadScene(currentSceneName);
    }
}
