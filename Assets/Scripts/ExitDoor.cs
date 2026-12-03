using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public Color openColor = Color.green;

    public bool IsOpen { get; private set; }

    public void Open()
    {
        IsOpen = true;
        GetComponent<Renderer>().material.color = openColor;
    }
}
