using System;
using UnityEngine;
using DG.Tweening;
using States;

public class CameraController : MonoBehaviour
{
    private const float RotateSpeed = 100f;  // degrees per second
    private const float ZoomSpeed = 10f;     // units per second

    private readonly Vector3 startingPosition = new Vector3(0f, 2f, -2f);

    private Room currentRoom = Room.North;
    private static Tween moveTween;
    private static Tween rotateTween;
    private bool currentlyMoving;

    public UI UI;
    public static bool zoomedIn;
    
    [SerializeField] private GameController manager;
    public static event Action OnRoomZoomOut;
    public static event Action OnTvFocus;
    
    void Start()
    {
        currentRoom = Room.North;
        transform.position = startingPosition;
        transform.rotation = RoomManager.Get(currentRoom).Rotation;
        zoomedIn = false;
    }

    public Room getCurrentRoom() => currentRoom;
    public Quaternion getCurrentRoomRotation() => RoomManager.Get(currentRoom).Rotation;

    public static Vector3 getCurrentPosition()
    {
        if (Camera.main != null)
        {
            return Camera.main.transform.position;
        }
        Debug.Log("error: no camera found");
        return Vector3.zero;
    }

    public static Quaternion getCurrentRotation()
    {
        if (Camera.main != null)
        {
            return Camera.main.transform.rotation;
        }
        Debug.Log("error: no camera found");
        return Quaternion.identity;
    }

    // ---------- Rotation ----------

    public void rotateCameraLeft()
    {
        if (IsRotating()) return;

        currentRoom = RoomManager.Previous(currentRoom);
        RotateTo(RoomManager.Get(currentRoom).Rotation, RotateSpeed);
    }

    public void rotateCameraRight()
    {
        if (IsRotating()) return;

        currentRoom = RoomManager.Next(currentRoom);
        RotateTo(RoomManager.Get(currentRoom).Rotation, RotateSpeed);
    }

    bool IsRotating() => rotateTween != null && rotateTween.IsActive();
    
    public static bool IsMoving =>
        (moveTween != null && moveTween.IsActive()) ||
        (rotateTween != null && rotateTween.IsActive());

    // ---------- Zoom ----------

    public void zoomCameraIn()
    {
        if (IsMoving) return;
        if (transform.position != startingPosition) return;
        UI.zoomButton();
        MoveTo(RoomManager.Get(currentRoom).ZoomPosition, ZoomSpeed);
        zoomedIn = true;
    }

    public void zoomOutCamera()
    {
        if (IsMoving) return;
        RoomData room = RoomManager.Get(currentRoom);
        if (IsAtRoomZoomPosition())
        {
            MoveTo(startingPosition, ZoomSpeed);
            RotateTo(room.Rotation, RotateSpeed);
            UI.rotateButtons();
            OnRoomZoomOut?.Invoke();
            zoomedIn = false;
        }
        else
        {
            MoveTo(room.ZoomPosition, ZoomSpeed);
            RotateTo(room.Rotation, RotateSpeed);
        }
        UI.hideTVUI();
    }

    public void focusOnCollectable(CameraFocus collectableData)
    {
        MoveTo(collectableData.cameraViewPosition, 10f);
        RotateTo(collectableData.cameraViewRotation, 100f);
        if (collectableData.name == "tv")
        {
            OnTvFocus?.Invoke();
        }
    }

    // ---------- Tween helpers ----------

    void MoveTo(Vector3 target, float unitsPerSecond)
    {
        moveTween?.Kill();

        moveTween = transform
            .DOMove(target, unitsPerSecond)
            .SetSpeedBased()
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .OnComplete(() => moveTween = null);
    }

    void RotateTo(Quaternion target, float degreesPerSecond)
    {
        rotateTween?.Kill();

        float duration = Quaternion.Angle(transform.rotation, target) / degreesPerSecond;

        rotateTween = transform
            .DORotateQuaternion(target, duration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .OnComplete(() => rotateTween = null);
    }

    bool IsAtRoomZoomPosition()
    {
        foreach (RoomData room in RoomManager.All)
        {
            if (transform.position == room.ZoomPosition)
                return true;
        }
        return false;
    }
}