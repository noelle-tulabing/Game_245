using System;
using UnityEngine;

public class VentPuzzle : MonoBehaviour
{
    private VentIcon[] icons;
    public static event Action onPuzzleComplete;

    private void Start()
    {
        gameObject.SetActive(true);
        icons = FindObjectsByType<VentIcon>(FindObjectsSortMode.None);
    }

    private static bool puzzleComplete;

    private void OnEnable()  => VentIcon.OnRotated += HandleRotated;
    private void OnDisable() => VentIcon.OnRotated -= HandleRotated;

    private void HandleRotated(VentIcon icon)
    {
        if (puzzleComplete) return;

        foreach (VentIcon v in icons)
        {
            if (!v.isSolved())
                return;   // at least one icon isn't correct yet
        }

        puzzleComplete = true;
        Debug.Log("All vent icons solved!");
        onPuzzleComplete?.Invoke();
        gameObject.SetActive(false);
    }

    public static bool isPuzzleComplete()
    {
        return puzzleComplete;
    }
    
}