// Filename:            CameraController.cs
// Author:              Dayton Hoban
// Creation Date:       3/28/2026
// Last Modified:       4/12/2026
// Current Version:     0.1.0.3
// Previous Version:    0.1.0.2
// Project:             Solo Project
// Purpose:             Script to move the camera that follows the player
// Version Changes:     Changed variable names to match C# standards


using UnityEngine;

public class CameraController : MonoBehaviour
{
    // The singleton user input sourcer
    private InputManager _inputManager;
    
    // The player for the camera to follow
    [SerializeField]
    public PlayerController PlayerController;

    [SerializeField]
    [Tooltip("Offset of camera from the player")]
    public Vector3 CameraOffset;
    
    [SerializeField]
    [Tooltip("Can camera be rotated via player control")]
    public bool CameraRotation = true;

    [SerializeField]
    [Tooltip("Rotation speed of the camera when moved by the player")]
    private float _rotationSpeed = 50f;
    
    private Vector3 _originalCameraOffset;
    
    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {   
        // Set up the singleton
        _inputManager = InputManager.SingletonInstance;
        _originalCameraOffset = CameraOffset;
    }

    // Name:        Update
    // Description: Updates camera position every frame
    // Parameters:  None
    // Returns:     None
    void Update()
    {
        // Set position to match player
        transform.position = PlayerController.transform.position + CameraOffset;
        
        // Camera always looks at player
        transform.LookAt(PlayerController.gameObject.transform);
        
        if (CameraRotation)
            HandleCameraRotation();
    }
    
    // Name:        HandleCameraRotation()
    // Description: Updates camera rotation based on player input
    // Parameters:  None
    // Returns:     None
    // Used code from: https://www.youtube.com/watch?v=4Jq5w5wlfsk
    private void HandleCameraRotation()
    {
        float rotation = 0f;
        
        // If right arrow rotate counterclockwise
        if (_inputManager.LookInput.x > 0)
        {
            rotation = -_rotationSpeed * Time.deltaTime;
        }
        // If left arrow rotate clockwise
        else if (_inputManager.LookInput.x < 0)
        {
            rotation = _rotationSpeed * Time.deltaTime;
        }

        if (rotation != 0f)
            CameraOffset = Quaternion.AngleAxis(rotation, Vector3.up) * CameraOffset;
    }

    // Name:        ResetCameraRotation()
    // Description: Resets camera offset to original for cutscenes and such
    // Parameters:  None
    // Returns:     None
    public void ResetCameraRotation()
    {
        CameraOffset = _originalCameraOffset;
    }
}
