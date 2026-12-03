using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAudioHandler : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, ISubmitHandler, ISelectHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        //if (AudioManager.Instance != null)
        //    AudioManager.Instance.Play("Put Down");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //if (AudioManager.Instance != null)
        //    AudioManager.Instance.Play("Put Down");
    }

    public void OnSelect(BaseEventData eventData)
    {
        //if (AudioManager.Instance != null)
        //    AudioManager.Instance.Play("Put Down");
    }

    public void OnSubmit(BaseEventData eventData)
    {
        //if (AudioManager.Instance != null)
        //    AudioManager.Instance.Play("Put Down");
    }
}
