using UnityEngine;

public class VentPuzzle : MonoBehaviour
{
    private VentIcon[] icons;

    private void Start()
    {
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
        // open the vent, play a sound, etc.
    }

    public static bool isPuzzleComplete()
    {
        return puzzleComplete;
    }
}