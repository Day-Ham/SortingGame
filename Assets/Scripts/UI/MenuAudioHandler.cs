using UnityEngine;

public class MenuAudioHandler : MonoBehaviour
{
    private void OnEnable()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Open Menu");
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Close Menu");
    }
}
