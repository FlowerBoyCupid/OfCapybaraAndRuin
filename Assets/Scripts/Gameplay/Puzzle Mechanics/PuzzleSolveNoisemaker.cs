// Filename:            PuzzleSolveNoisemaker.cs
// Author:              Dayton Hoban
// Creation Date:       3/30/2026
// Last Modified:       4/5/2026
// Current Version:     0.1.1
// Previous Version:    0.1.0
// Project:             Solo Project
// Purpose:             Plays audio whenever a puzzle is completed
// Version Changes:     Added compatibility with cutscenes by disabling it when play is not called, preventing level theme from unnecessarily being played

using UnityEngine;
using UnityEngine.Audio;

public class PuzzleSolveNoisemaker : MonoBehaviour
{
    // Puzzle solve sound music
    private AudioSource _audioSource;

    // Main music theme playing in the background
    [SerializeField] 
    private AudioSource _currentlyPlayingMusic;

    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    // Name:        Update
    // Description: Called every frame
    // Parameters:  None
    // Returns:     None
    void Update()
    {
        // If puzzle noise is not playing and background music is not playing, resume background music 
        if (!_currentlyPlayingMusic.isPlaying && !_audioSource.isPlaying)
        {
            _currentlyPlayingMusic.Play();
            // Disable object to prevent music from level theme starting again
            transform.gameObject.SetActive(false);
        }
    }
    
    // Name:        Play
    // Description: Plays the puzzle solve music and pauses the bgm
    // Parameters:  None
    // Returns:     None
    public void Play()
    {
        transform.gameObject.SetActive(true);
        _currentlyPlayingMusic.Pause();
        _audioSource.Play();
    }
}
