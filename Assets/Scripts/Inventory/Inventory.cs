using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private InventorySlot inventorySlot;

    private static InventorySlot[] inventory = new InventorySlot[9];
    private static int firstOpenSlot;
	private static int slotSelected;
    public Transform InventoryTransform;
    
    public static event Action OnKeyPickup;

	void Start()
	{
        for (int i = 0; i < inventory.Length; i++)
        {
            float xPos = 317f + (i*160f);
            Vector3 spawnPosition = new Vector3(xPos, 80f, 0f);
            inventory[i] = Instantiate(inventorySlot, spawnPosition, Quaternion.identity, InventoryTransform);
            inventory[i].setIndex(i);
        }
        firstOpenSlot = 0;
        slotSelected = -1;
	}
    
    public static void SelectSlot(int index)
    {
        if (index < 0 || index >= inventory.Length) return;
        inventory[index].OnClick();   
    }
	
	public static Collectable getItem(int index)
    {
        if (index == -1)
        {
            return null;
        }
		return inventory[index].getItem();
	}

    public static int AddItemToEmptyInventorySlot(Collectable add)
    {
        if (firstOpenSlot == -1)
        {
            Debug.Log("error: could not add item to inventory");
            return -1;
        }
        if (add.CompareTag("key"))
        {
            OnKeyPickup?.Invoke();
        }
        inventory[firstOpenSlot].holdItem(add);
        add.gameObject.SetActive(false);
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i].getItem() == null)
            {
                firstOpenSlot = i;
                break;
            }
            firstOpenSlot = -1;
        }
        return firstOpenSlot;
    }

    public static int checkSelected()
    {
        slotSelected = -1;   // reset first so a stale value can't leak through
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i].isSelected())
            {
                slotSelected = i;
                break;
            }
        }
        return slotSelected;
    }

    public static void deselect()
    {
        if (slotSelected == -1)
        {
            return;
        }
        inventory[slotSelected].HighlightInventorySlot();
        slotSelected = -1;
    }

    public static void RemoveItemFromInventory(int index)
    {
        if (index < 0 || index >= inventory.Length)
        {
            Debug.Log("error: inventory index is out of range");
            return;
        }
        inventory[index].removeItem();
        if (index < firstOpenSlot)
        {
            firstOpenSlot = index;
        }
    }
}
