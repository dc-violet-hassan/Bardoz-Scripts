/*
 * Author: Violet Hassan
 * File: ScoreScript.cs
 * Last Modified: April 20, 2026
 * Purpose: Tracks and updates the player's score.
 */

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreScript : MonoBehaviour
{
    public static float score;
    public static float highScore;
    TextMeshProUGUI textBox; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Store a reference to the component that handles text display.
        textBox = GetComponent<TextMeshProUGUI>();
        // Initialize scores to zero.
        score = 0f;
        highScore = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        // Update the high score if the user has exceeded their previous one.
        if (score > highScore) {highScore = score;}
        // Update the score continuously.
        textBox.text = "Score: " + score + "\nHigh Score: " + highScore;
    }
}
