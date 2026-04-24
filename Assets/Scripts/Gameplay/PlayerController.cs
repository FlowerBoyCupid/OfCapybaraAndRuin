// Filename:            PlayerController.cs
// Author:              Dayton Hoban
// Creation Date:       3/28/2026
// Last Modified:       4/12/2026
// Current Version:     0.1.0.5
// Previous Version:    0.1.0.4
// Project:             Solo Project
// Purpose:             Script that handles player control

// Version Changes:     Changed variable names to match C# naming standards
//                      Added clause to prevent diagonal pushing of mirrors
//                      Fixed a bug where the player would still be in pushing state even if the mirror was not being directly pushed because
//                      the player changed directions

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController _playerCharacterController;
    
    [SerializeField] 
    [Tooltip("Normal movement speed")]
    private float _playerRunSpeed = 2000.0f;

    [SerializeField] 
    [Tooltip("Normal movement speed")]
    public float PlayerPushSpeed = 1000.0f; 
    
    [SerializeField]
    private Camera _followCamera;
    
    [SerializeField]
    private AudioSource _walkNoisemaker;
    
    [SerializeField]
    private AudioSource _pushNoisemaker;
    
    // The singleton input manager redirector
    private InputManager _inputManager;
    
    public Vector2 IntendedMovement { get; private set; }

    public bool IsPushing;
    
    // Mirror player collides with 
    private MirrorHandler _collidedMirror;
    
    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        _inputManager = InputManager.SingletonInstance;
        _playerCharacterController = this.GetComponent<CharacterController>();
    }


    // Name:        Update
    // Description: Called every frame
    // Parameters:  None
    // Returns:     None
    void Update()
    {
        // Get movement from input manager
        IntendedMovement = _inputManager.MoveInput;
        
        IntendedMovement = Quaternion.Euler(-_followCamera.transform.eulerAngles.x, 0,-_followCamera.transform.eulerAngles.y) * IntendedMovement;

        // If mirror is no longer being pushed, player is not pushing either
        if (_collidedMirror != null && !_collidedMirror.IsPushing)
            IsPushing = false;
    }

    // Name:        FixedUpdate
    // Description: Called every physics tick
    // Parameters:  None
    // Returns:     None
    void FixedUpdate()
    {
        StartMovement();
    }

    // Name:        StartMovement
    // Description: Moves the player based on input
    // Parameters:  None
    // Returns:     None
    // Based on:    https://docs.unity3d.com/ScriptReference/CharacterController.Move.html
    private void StartMovement()
    {
        // Create a Vector3 based on intended movement
        Vector3 move = new Vector3(IntendedMovement.x, 0, IntendedMovement.y);
        
        move = Vector3.ClampMagnitude(move, 1f);
        
        float currentMoveSpeed = 0;

        // If movement detected
        if (move != Vector3.zero)
        {
            transform.forward = move;
            
            // Play a noise and set the player speed based on whether they are
            // pushing a mirror or just walking
            if (IsPushing)
            {
                if (!_pushNoisemaker.isPlaying)
                {
                    if (_walkNoisemaker.isPlaying)
                        _walkNoisemaker.Stop();
                    
                    _pushNoisemaker.Play();
                }
                
                currentMoveSpeed = PlayerPushSpeed;
            }
            else
            {
                if (!_walkNoisemaker.isPlaying)
                {
                    if (_pushNoisemaker.isPlaying)
                        _pushNoisemaker.Stop();
                    
                    _walkNoisemaker.Play();
                }
                
                currentMoveSpeed = _playerRunSpeed;
            }
        }

        // Move
        Vector3 finalMove = move * currentMoveSpeed;
        // https://docs.unity3d.com/ScriptReference/CharacterController.SimpleMove.html
        _playerCharacterController.SimpleMove(finalMove * Time.deltaTime);
        
        // Flip to match x direction
        if (finalMove.x < 0)
            _playerCharacterController.GetComponent<SpriteRenderer>().flipX = false;
        else if (finalMove.x > 0)
            _playerCharacterController.GetComponent<SpriteRenderer>().flipX = true;
    }

    // Name:        OnTriggerEnter
    // Description: Triggered when player enters a trigger
    // Parameters:  Collider collidingObject - the trigger the player collides with
    // Returns:     None
    private void OnTriggerEnter(Collider collidingObject)
    {
        if (collidingObject.gameObject.CompareTag("Mirror"))
        {
            // Store mirror collided with
            _collidedMirror = collidingObject.gameObject.GetComponent<MirrorHandler>();
            
            // Prevent diagonal pushing
            if (IntendedMovement.x == 0 || IntendedMovement.y == 0)
            {
                IsPushing = true;
            }
        }
    }
   

    // Name:        OnTriggerExit
    // Description: Triggered when player exits a trigger
    // Parameters:  Collider collidingObject - the trigger the player exits
    // Returns:     None
    private void OnTriggerExit(Collider collidingObject)
    {
        // Player is out of range of pushing the mirror
        if (collidingObject.gameObject.CompareTag("Mirror"))
            IsPushing = false;
    }
}
