using UnityEngine;

public class UIButtons : MonoBehaviour
{
    public void Resume()
    {
        if (GameManager.Instance != null) GameManager.Instance.Resume();
    }

    public void Restart()
    {
        if (GameManager.Instance != null) GameManager.Instance.Restart();
    }

    public void PlayButtonSound()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButton();
    }

    public void Quit()
    {
        if (GameManager.Instance != null) GameManager.Instance.Quit();
    }
}
