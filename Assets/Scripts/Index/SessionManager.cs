using UnityEngine;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance;

    public string username;
    public int avatarId;

    void Awake()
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
}
