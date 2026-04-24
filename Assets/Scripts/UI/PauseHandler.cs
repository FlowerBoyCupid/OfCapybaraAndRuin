// Filename:            PauseHandler.cs
// Author:              Professor Wolfe
// Creation Date:       1/29/2026
// Last Modified:       3/28/2026
// Current Version:     0.1.3.1
// Previous Version:    0.1.3
// Project:             Racing Game
// Purpose:             Handles the pause menu
// Version Changes:     Adapted to work for solo project

using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseHandler : MonoBehaviour
{
    // The singleton class which directs all input actions
    private InputManager _inputManager;

    [SerializeField]
    [Tooltip("The gameobject containing the actual pause menu")]
    private GameObject _pauseMenu;

    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        _inputManager = InputManager.SingletonInstance;
        _inputManager.RegisterPulseAction("PauseMenu", ToggleMenu);
    }

    // Name:        Start
    // Description: Called immediately before the first execution of Update 
    // Parameters:  None
    // Returns:     None
    void Start()
    {
        _pauseMenu.SetActive(false);
    }

    // Name:        ToggleMenu
    // Description: Enables the menu if it is disabled and vice versa
    // Parameters:  None
    // Returns:     None
    public void ToggleMenu()
    {
        if (!_pauseMenu.activeSelf)
        {
            _pauseMenu.SetActive(true);
            Debug.Log("Paused");
            TimeManager.PauseGame();
        }
        else
        {
            _pauseMenu.SetActive(false);
            TimeManager.UnpauseGame();
        }
    }

    // Name:        ExitLevel
    // Description: Leaves the scene and returns to the main menu
    // Parameters:  None
    // Returns:     None
    public void ExitLevel()
    {
        TimeManager.UnpauseGame();
        SceneManager.LoadScene(0);
    }

    // Name:        OnDestroy
    // Description: Called immediately before the object is destroyed
    // Parameters:  None
    // Returns:     None
    private void OnDestroy()
    {
        _inputManager.DeregisterPulseAction("PauseMenu", ToggleMenu);
    }
}
