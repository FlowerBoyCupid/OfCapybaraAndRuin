// Filename:            MirrorHandler.cs
// Author:              Dayton Hoban
// Creation Date:       3/29/2026
// Last Modified:       4/12/2026
// Current Version:     0.1.2.2
// Previous Version:    0.1.2.1
// Project:             Solo Project
// Purpose:             Script that handlers mirror pushing

// Version Changes:     Updated variable names to match C# naming standards 
//                      Updated raycast for mirror push area bounds to be more consistent, hopefully leading to less clipping
//                      Added clause to prevent diagonal pushing via player

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MirrorHandler : MonoBehaviour
{
    // Originally I tried doing this material swap trick via attaching multiple materials to an object then swapping the order of the materials
    // then I discovered this solution which makes was probably super obvious ._. https://www.youtube.com/watch?v=s-q8hVW4R4M
    // I spent so long on this small little feature bro IM COOKED
    [SerializeField] public Material LitFaceMaterial;

    [SerializeField] public Material UnlitFaceMaterial;

    [SerializeField] public PlayerController Player;

    // The mesh of the mirror face (changing texture when lit by light ray)
    private MeshRenderer _mirrorFaceMesh;

    private Vector2 _playerOriginalDirection;

    public bool IsPushing { get; private set; }
    
    // Push mirror area raycast layer mask
    private LayerMask _layerMask;

    // Name:        Awake
    // Description: Called when object is loaded in 
    // Parameters:  None
    // Returns:     None
    private void Awake()
    {
        _mirrorFaceMesh = transform.Find("MirrorFace").gameObject.GetComponent<MeshRenderer>();
        _layerMask = LayerMask.GetMask("MirrorPushArea");
    }

    // Name:        FixedUpdate
    // Description: Called every physics tick
    // Parameters:  None
    // Returns:     None
    private void FixedUpdate()
    {
        // while being pushed and player not changing pushing direction, move
        if (IsPushing && _playerOriginalDirection == Player.IntendedMovement)
        {
            HandleMovement();
        }
        // if player stops pushing or changes pushing direction
        else
        {
            IsPushing = false;
        }
    }

    // Name:        HandleMovement
    // Description: Checks for collisions with mirror and push area to update movement
    // Parameters:  None
    // Returns:     None
    private void HandleMovement()
    {
        Vector2 updatedPosition;
        RaycastHit hit;
        
        Debug.DrawRay(transform.position  + new Vector3(0, 10, 0), new Vector3(Player.IntendedMovement.x, 0, Player.IntendedMovement.y) * 6, Color.blueViolet);
        
        // Is ray reaching mirror push area bounds
        if (Physics.Raycast(transform.position + new Vector3(0, 10, 0), new Vector3(Player.IntendedMovement.x, 0, Player.IntendedMovement.y), out hit,8, _layerMask))
        {
            updatedPosition = Player.IntendedMovement * hit.distance;
            
            // bounce back from mirror push area
            updatedPosition -= Player.IntendedMovement * 7;
        }
        else
            // Divide by 60 to account for simple move's much higher speed
            updatedPosition = Player.IntendedMovement * (Player.PlayerPushSpeed / 60) * Time.deltaTime;

        // Push based on player's current velocity
        transform.position += new Vector3(updatedPosition.x, 0, updatedPosition.y);
    }

    // Name:        LightMirrorFace
    // Description: Changes the texture of the mirror face
    // Parameters:  bool isLit - if the new texture is the lit face or
    // Returns:     None
    public void LightMirrorFace(bool isLit)
    {
        if (isLit)
            _mirrorFaceMesh.material = LitFaceMaterial;
        else
            _mirrorFaceMesh.material = UnlitFaceMaterial;
    }

    // Name:        OnTriggerEnter
    // Description: Called upon an object entering the trigger
    // Parameters:  Collider colldingObject - the object collding with the mirror's trigger
    // Returns:     None
    private void OnTriggerEnter(Collider collidingObject)
    {
        if (collidingObject.gameObject.CompareTag("Player"))
        {
            // Only push if player is not moving diagonally
            if (Player.IntendedMovement.x == 0 || Player.IntendedMovement.y == 0)
            {
                IsPushing = true;
                _playerOriginalDirection = Player.IntendedMovement;
            }
        }
    }
}
