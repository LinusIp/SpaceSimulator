using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class Director : MonoBehaviour
{
    [SerializeField] private PlayableDirector _director;
    [SerializeField] private float _waitTime = 5f;
    private float _waitedTime = 0f;
    private bool _isTimelinePlaying = false;

    void Update()
    {
        // If the timeline is currently playing, don't count idle time
        if (_isTimelinePlaying)
        {
            // Check if it finished playing
            if (_director.state != PlayState.Playing)
            {
                _isTimelinePlaying = false;
                _waitedTime = 0f; // Reset countdown for the next idle check
            }
            return;
        }

        // If ANY key is pressed, reset the countdown timer
        if (Input.anyKey)
        {
            _waitedTime = 0f;
        }
        else
        {
            // No keys pressed: accumulate time accurately
            _waitedTime += Time.deltaTime;

            // Has 5 seconds passed?
            if (_waitedTime >= _waitTime)
            {
                PlaySequence();
            }
        }
    }

    public void PlaySequence()
    {
        if (_director != null)
        {
            _director.Play();
            _isTimelinePlaying = true;
        }
    }
}