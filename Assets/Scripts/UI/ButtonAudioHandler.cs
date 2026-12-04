using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAudioHandler : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, ISubmitHandler, ISelectHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Button Press");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Button Hover");
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Button Hover");
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Button Press");
    }
}
