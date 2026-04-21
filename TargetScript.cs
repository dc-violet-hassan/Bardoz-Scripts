/*
 * Author: Violet Hassan
 * File: TargetScript.cs
 * Last Modified: April 20, 2026
 * Purpose: Manages the target ball's behaviour.
 */

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class TargetScript : MonoBehaviour
{
    // The target's RigidBody component handles most of its physics.
    public Rigidbody2D body;
    // This is used both as a component of the force that bounces the target 
    // and as the amount to increase score by when the target is hit.
    public static float forceMultiplier;
    public const float forceMultiplierIncrease = 100f;
    public const float StartingForceMultiplier = 1000f;

    void OnMouseDown()
    {
        // Get the mouse's current position.
        Vector2 mousePositionScreen = Mouse.current.position.ReadValue();
        Vector2 mousePositionWorld = Camera.main.ScreenToWorldPoint(mousePositionScreen);

        // Determine the distance between the mouse and the center of the target.
        Vector2 mouseDistanceVector = body.position - mousePositionWorld;

        // Remove the target's current vertical velocity.
        body.linearVelocityY = 0f;
        body.linearVelocityX = 0f;

        // Bounce the target, making sure it always goes up.
        if (mouseDistanceVector.y <= 0)
        {
            mouseDistanceVector.y += 1f;
        }
        body.AddForceAtPosition(mouseDistanceVector * forceMultiplier, mousePositionWorld);

        // Increase the score and the speed the target will bounce on the next click.
        ScoreScript.score += forceMultiplier;
        forceMultiplier += forceMultiplierIncrease;
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Store a reference to the target's RigidBody2D, i.e. its physics component.
        body = GetComponent<Rigidbody2D>();
        forceMultiplier = StartingForceMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
