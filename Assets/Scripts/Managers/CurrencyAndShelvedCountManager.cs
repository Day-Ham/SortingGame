using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CurrencyAndShelvedCountManager : MonoBehaviour
{
    [Header("Currency")]
    public int skillPoints;
    public int upgradePoints;
    [SerializeField] private TMP_Text skillTxt;
    [SerializeField] private TMP_Text upgradeTxt;

    [Header("Shelved Count")]
    [SerializeField] private TMP_Text shelvedItemText;
    [SerializeField] private int shelvedItemCount;
    [SerializeField] private TMP_Text maxItemText;
    [SerializeField] private int maxItemCount;

    [Header("B-Roll")]
    [SerializeField] private CanvasGroup winUI;
    //[SerializeField] private GameObject robotBuddyIcon;
    //private Vector3 robotBuddyIconInitial;
    [SerializeField] private GameObject bRollCamera;
    [SerializeField] private GameObject playerUI;
    [SerializeField] private bool isPlayed = false;

    private void Start()
    {
        UpdateUI();
        maxItemText.text = maxItemCount.ToString("F0");
        //robotBuddyIconInitial = robotBuddyIcon.transform.localPosition;
    }

    public void ChangeSkillPoints(int value)
    {
        Debug.Log("Currency Manager Before: " + value);
        skillPoints += value;
        Debug.Log("Currency Manager After: " + value);
        UpdateUI();
    }

    public void ChangeUpgradePoints(int value)
    {
        upgradePoints += value;
        UpdateUI();
    }

    public void UpdateUI()
    {
        skillTxt.text = skillPoints.ToString("F0");
        upgradeTxt.text = upgradePoints.ToString("F0");
    }

    public void UpdateShelvedCount(int count)
    {
        shelvedItemCount += count;
        shelvedItemText.text = shelvedItemCount.ToString("F0");

        if (shelvedItemCount == maxItemCount)
        {
            if(SteamManager.instance != null)
                SteamManager.instance.CompleteStage(SceneManager.GetActiveScene().buildIndex);

            if (!isPlayed)
            {
                isPlayed = true;
                PlayCompleteBRoll();
            }
        }
    }

    public void SetMaxNumberItems(int maxCount)
    {
        maxItemCount = maxCount;
        maxItemText.text = maxItemCount.ToString("F0");
    }

    private void PlayCompleteBRoll()
    {
        UserInput.instance.enabled = false;

        winUI.gameObject.SetActive(true);
        playerUI.SetActive(false);

        Sequence playSequence = DOTween.Sequence();
        playSequence.SetUpdate(true);

        playSequence.Append(winUI.DOFade(1f, 1f).SetEase(Ease.Linear));
        playSequence.OnComplete(() =>
        {
            bRollCamera.SetActive(true);
            winUI.gameObject.SetActive(false);
        });
    }
}
