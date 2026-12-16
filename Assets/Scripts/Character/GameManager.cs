using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Player player;
    public ObjectToProtect princess;

    private void Awake()
    {
        Instance = this;
    }
}