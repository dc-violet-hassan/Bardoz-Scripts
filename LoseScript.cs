/*
 * Author: Violet Hassan
 * File: LoseScript.cs
 * Last Modified: April 20, 2026
 * Purpose: Handles resetting the game state when the player loses.
 */

using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class LoseScript : MonoBehaviour
{
    /// <summary>
    /// Called when the target falls off screen, i.e. the player loses.
    /// </summary>
    /// <param name="other">The collider of the object that collided with the lose field.</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        // Reset score.
        ScoreScript.score = 0f;
        TargetScript.forceMultiplier = TargetScript.StartingForceMultiplier;

        // Reset the target's position and velocity.
        Rigidbody2D target = other.GetComponent<Rigidbody2D>();
        target.linearVelocity = new Vector2(0f, 0f);
        target.position = new Vector2(-5f, 0f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
