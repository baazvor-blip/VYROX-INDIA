using UnityEngine;

public class VyroxGameManager : MonoBehaviour
{
    public static VyroxGameManager Instance;

    public string gameName = "VYROX INDIA";
    public int maxPlayers = 100;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Debug.Log("Welcome to VYROX INDIA!");
        Debug.Log("Maximum Players: " + maxPlayers);
    }
}
