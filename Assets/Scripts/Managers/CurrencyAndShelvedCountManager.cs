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
    private int shelvedItemCount;
    [SerializeField] private TMP_Text maxItemText;
    [SerializeField] private int maxItemCount;

    [Header("Demo")]
    [SerializeField] private bool isDemo;
    [SerializeField] private GameObject fireworks;
    [SerializeField] private CanvasGroup winUI;


    private void Start()
    {
        UpdateUI();
        maxItemText.text = maxItemCount.ToString("F0");
    }

    public void ChangeSkillPoints(int value)
    {
        skillPoints += value;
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

            if (isDemo)
            {
                fireworks.SetActive(true);

                Sequence playSequence = DOTween.Sequence();

                playSequence.Append(winUI.DOFade(1f, 1f).SetEase(Ease.Linear));
                playSequence.AppendInterval(10f);
                playSequence.Append(winUI.DOFade(0f, 1f).SetEase(Ease.Linear));

                playSequence.OnComplete(() =>
                {
                    fireworks.SetActive(false);
                });
            }
        }
    }

    public void SetMaxNumberItems(int maxCount)
    {
        maxItemCount = maxCount;
        maxItemText.text = maxItemCount.ToString("F0");
    }
}
