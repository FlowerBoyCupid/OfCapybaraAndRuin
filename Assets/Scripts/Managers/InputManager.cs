// Filename:            InputManager.cs
// Author:              Professor Wolfe
// Modified by:         Dayton Hoban
// Creation Date:       1/25/2026
// Last Modified:       3/28/2026
// Current Version:     0.2.0.1
// Previous Version:    0.2.0
// Project:             Solo Project
// Purpose:             The manager script to handle access to Unity's input system
// Version Changes:     Updated project data for solo project

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public sealed class InputManager : MonoBehaviour
{
    //~ Discuss the potential lack of thread safety
    // Look to Jon Skeet at CSharpInDepth https://csharpindepth.com/Articles/Singleton

    // Boilerplate code
    private static InputManager _singletonInstance;

    public static InputManager SingletonInstance
    {
        get
        {
            return _singletonInstance;
        }
    }

    [SerializeField]
    [Tooltip("The actual action map to manage")]
    private InputActionAsset _actionMap;

    [SerializeField]
    [Tooltip("The name of the action map to manage")]
    private string _actionMapName = "Player";

    private InputAction _moveAction;
    private InputAction _lookAction;
    private InputAction _pauseMenuAction;
    private InputAction _dialogueAction;
    
    // The value associated with the current state of the move action's input
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    [SerializeField]
    [Tooltip("Whether or not gameplay-related controls should be enabled")]
    private bool _shouldEnableGameplay = true;

    [SerializeField]
    [Tooltip("Whether or not UI-related controls should be enabled")]
    private bool _shouldEnableUI = true;


    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        // Boilerplate code
        if (_singletonInstance == null)
        {
            _singletonInstance = this;
            //~ Discuss the lifecycle of scene transitions
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        _moveAction = _actionMap.FindActionMap(_actionMapName).FindAction("Move");
        _lookAction = _actionMap.FindActionMap(_actionMapName).FindAction("Look");
        _pauseMenuAction = _actionMap.FindActionMap(_actionMapName).FindAction("PauseMenu");
        _dialogueAction = _actionMap.FindActionMap(_actionMapName).FindAction("DialogueAccept");

        RegisterHeldActions();
    }

    // Name:        RegisterHeldActions
    // Description: Registers all input actions which work on-hold to associated variables
    // Parameters:  None
    // Returns:     None
    private void RegisterHeldActions()
    {
        _moveAction.performed += context => MoveInput = context.ReadValue<Vector2>();
        _moveAction.canceled += context => MoveInput = Vector2.zero;
        
        _lookAction.performed += context => LookInput = context.ReadValue<Vector2>();
        _lookAction.canceled += context => LookInput = Vector2.zero;
    }

    // Name:        ToggleGameplayControls
    // Description: Enables/Disables any gameplay-related input actions
    // Parameters:  bool shouldEnable - Whether the Gameplay controils should be enabled or not
    // Returns:     None
    public void ToggleGameplayControls(bool shouldEnable)
    {
        // Keeps track of the desired state of the gameplay action's activation
        _shouldEnableGameplay = shouldEnable;
        if (_shouldEnableGameplay)
        {
            _moveAction.Enable();
            _lookAction.Enable();
            _pauseMenuAction.Enable();
        }
        else
        {
            _moveAction.Disable();
            _lookAction.Disable();
            _pauseMenuAction.Disable();
        }
    }

    // Name:        ToggleUIControls
    // Description: Enables/Disables UI input actions
    // Parameters:  bool shouldEnable - Whether the UI controils should be enabled or not
    // Returns:     None
    public void ToggleUIControls(bool shouldEnable)
    {
        // Keeps track of the desired state of the UI action's activation
        _shouldEnableUI = shouldEnable;
        if (_shouldEnableUI)
        {
            _pauseMenuAction.Enable();
        }
        else
        {
            _pauseMenuAction.Disable();
        }
    }

    // Name:        RegisterPulseAction
    // Description: Makes a signal caused by a given action activate a given method
    // Parameters:  string actionName - The name of the action associated with the desired signal
    //              Action desiredEvent - The method to be activated by the signal
    // Returns:     None
    public void RegisterPulseAction(string actionName, Action desiredEvent)
    {
        Debug.Log("Registering " + actionName + " to " + desiredEvent.Method.Name);
        _actionMap.FindActionMap(_actionMapName).FindAction(actionName).started += context => desiredEvent();
    }

    // Name:        DeregisterPulseAction
    // Description: The counterpart to RegisterPulseAction, called to prevent dangling threads
    // Parameters:  string actionName - The name of the action associated with the desired signal
    //              Action desiredEvent - The method to no longer be activated by the signal
    // Returns:     None
    public void DeregisterPulseAction(string actionName, Action desiredEvent)
    {
        Debug.Log("Deegistering " + actionName + " to " + desiredEvent.Method.Name);
        _actionMap.FindActionMap(_actionMapName).FindAction(actionName).started -= context => desiredEvent();
    }

    // Name:        OnEnable
    // Description: Runs whenever the GameObject associated with the script is enabled
    // Parameters:  None
    // Returns:     None
    private void OnEnable()
    {
        // Only re-enables UI actions if they are meant to be enabled
        if (_shouldEnableUI)
        {
            _pauseMenuAction.Enable();
        }
        
        // Only re-enables gameplay actions if they are meant to be enabled
        if (_shouldEnableGameplay)
        {
            _moveAction.Enable();
            _lookAction.Enable();
        }
    }

    // Name:        OnDisable
    // Description: Runs whenever the GameObject associated with the script is disabled
    // Parameters:  None
    // Returns:     None
    private void OnDisable()
    {
        _moveAction.Disable();
        _lookAction.Disable();
        _pauseMenuAction.Disable();
        _dialogueAction.Disable();
    }
}
