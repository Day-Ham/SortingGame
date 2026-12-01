using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAudioHandler : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, ISubmitHandler, ISelectHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Mouse Click!");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Mouse Enter!");
    }

    public void OnSelect(BaseEventData eventData)
    {
        Debug.Log("Button Selected");
    }

    public void OnSubmit(BaseEventData eventData)
    {
        Debug.Log("Button Submit!");
    }
}
