using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IndexUIManager : MonoBehaviour
{
    public TMP_Text usernameText;
    public Image avatarImage;
    public Sprite[] avatars;

    void Start()
    {
        if (SessionManager.Instance == null)
        {
            Debug.LogError("No hay sesión activa");
            return;
        }

        usernameText.text = SessionManager.Instance.username;

        int avatarId = SessionManager.Instance.avatarId;
        if (avatarId >= 0 && avatarId < avatars.Length)
        {
            avatarImage.sprite = avatars[avatarId];
        }
    }
}
