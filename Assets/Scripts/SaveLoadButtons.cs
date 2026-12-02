using UnityEngine;

// Save load buttons in menus
public class SaveLoadButtons : MonoBehaviour
{
    public void Save() { FindFirstObjectByType<SaveSystem>().Save(); }
    public void Load() { FindFirstObjectByType<SaveSystem>().Load(); }
}