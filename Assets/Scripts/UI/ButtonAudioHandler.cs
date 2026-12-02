using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAudioHandler : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, ISubmitHandler, ISelectHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Mouse Click!");
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Put Down");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Mouse Enter!");
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Put Down");
    }

    public void OnSelect(BaseEventData eventData)
    {
        Debug.Log("Button Selected");
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Put Down");
    }

    public void OnSubmit(BaseEventData eventData)
    {
        Debug.Log("Button Submit!");
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Put Down");
    }
}
