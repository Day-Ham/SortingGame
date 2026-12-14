using UnityEngine;

public class EnablePlayerActions : MonoBehaviour
{
    [SerializeField] private GameObject playerUI;
    public void EnablePlayerInput()
    {
        UserInput.instance.enabled = true;
        playerUI.SetActive(true);
    }
}
