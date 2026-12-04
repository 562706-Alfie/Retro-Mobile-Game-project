using UnityEngine;
[CreateAssetMenu(menuName = "Scriptable Objects/Game Manager SO")]

public class GameManagerSO : ScriptableObject
{
    public bool isInMenu;
    public bool isHonking;
    public bool hasPlayedHorn = false;
    public int crossingCount;
    public bool gameMusic;
    public bool menuMusic;
}
