using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour
{
    [SerializeField] private int slotCount = 9;
    
    
    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        for (int i = 0; i < slotCount; i++)
        {
            // digit1Key ... digit9Key are consecutive in the enum
            if (kb[Key.Digit1 + i].wasPressedThisFrame)
            {
                Inventory.SelectSlot(i);
                break;
            }
        }
    }
}