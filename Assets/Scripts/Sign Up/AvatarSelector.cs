using UnityEngine;
using UnityEngine.UI;

public class AvatarSelector : MonoBehaviour
{
    public Image avatarImage;
    public Sprite[] avatars;

    private int currentIndex = 0;

    void Start()
    {
        UpdateAvatar();
    }

    public void NextAvatar()
    {
        currentIndex++;
        if (currentIndex >= avatars.Length)
            currentIndex = 0;

        UpdateAvatar();
    }

    public void PreviousAvatar()
    {
        currentIndex--;
        if (currentIndex < 0)
            currentIndex = avatars.Length - 1;

        UpdateAvatar();
    }

    void UpdateAvatar()
    {
        avatarImage.sprite = avatars[currentIndex];
    }

    public int GetSelectedAvatar()
    {
        return currentIndex;
    }
}
