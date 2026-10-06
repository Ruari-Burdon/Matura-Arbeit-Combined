using UnityEngine;

public class SaveLoadButtons : MonoBehaviour
{
    public void Save() { FindFirstObjectByType<SaveSystem>().Save(); }
    public void Load() { FindFirstObjectByType<SaveSystem>().Load(); }
}