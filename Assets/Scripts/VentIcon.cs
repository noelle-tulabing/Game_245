using System;
using UnityEngine;
using DG.Tweening;

public class VentIcon : MonoBehaviour, IClickable
{
    public IconRotation rotations;
    public CameraFocus ventFocus;
    private bool solved;

    public static event Action<VentIcon> OnRotated;   

    
    public void Start()
    {
        transform.rotation = rotations.startingRotation;
        solved = false;
    }

    public void OnClick()
    {
        if (CameraController.getCurrentPosition() != ventFocus.cameraViewPosition)
        {
            Debug.Log("Focus on vent before interacting");
            return;
        }
        if (VentPuzzle.isPuzzleComplete() || DOTween.IsTweening(transform))
        {
            return;
        }
        transform.DORotate(new Vector3(-90f, 0f, 0f), 0.3f, RotateMode.WorldAxisAdd).SetRelative(true).OnComplete(CheckIfSolved);   // check AFTER the rotation finishes
    }

    private void CheckIfSolved()
    {
        float angle = Quaternion.Angle(transform.rotation, rotations.solvedRotation);
        solved = angle < 0.5f;
        OnRotated?.Invoke(this);   // always notify
    }

    public bool isSolved() => solved;
}