using UnityEngine;

[CreateAssetMenu(fileName = "Rotation", menuName = "Rotation/IconRotation")] 
public class IconRotation : ScriptableObject
{
    // icon rotation
    public Quaternion startingRotation;
    public Quaternion solvedRotation;
}