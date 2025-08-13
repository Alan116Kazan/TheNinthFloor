using UnityEngine;

[CreateAssetMenu(menuName = "Settings/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    public float walkSpeed = 3.5f;
    public float runSpeed = 5.5f;
    public float mouseSensitivity = 1.0f;
}
