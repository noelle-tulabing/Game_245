using System;
using UnityEngine;

public class CaseFile : MonoBehaviour, IClickable
{
    [SerializeField] private int fileNumber;
    [SerializeField] private Player player;

    void Start()
    {
        player = FindObjectOfType<Player>();
    }

    public void OnClick()
    {
        // add selected file to game ui / progress checker (game controller)
    }
}
