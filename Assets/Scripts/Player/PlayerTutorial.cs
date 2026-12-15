using UnityEngine;
using TMPro;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.UI;
using DG.Tweening;

public class PlayerTutorial : MonoBehaviour
{
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private int tutorialCount = 1;
    [SerializeField] private List<GameObject> tutorials;
    [SerializeField] private Image backgroundImg;
    [SerializeField] private GameObject upgradeMenu;
    [SerializeField] private GameObject skillMenu;

    PlayerInteraction playerInteraction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInteraction = GetComponent<PlayerInteraction>();
        UpdateTutorialText(1);
    }

    // Update is called once per frame
    void Update()
    {
        if (UserInput.instance == null)
            return;

        switch (tutorialCount)
        {
            case 1:
                if (playerInteraction.heldObject != null)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 2:
                if (playerInteraction.HasPlacedItem)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 3:
                if (UserInput.instance.UpgradeInput)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 4:
                if (!upgradeMenu.activeInHierarchy)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 5:
                if (UserInput.instance.SkillInput)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 6:
                if (!skillMenu.activeInHierarchy)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 7:
                if (UserInput.instance.ThrowInput && (playerInteraction.LookedAtObject == null || playerInteraction.LookedAtObject.GetComponent<ItemChecker>() == null) && playerInteraction.heldItems.Count >= 1)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 8:
                if ((UserInput.instance.ScrollUpInput || UserInput.instance.ScrollDownInput) && playerInteraction.heldItems.Count >= 2)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 9:
                if (UserInput.instance.CrouchInput)
                {
                    tutorialCount++;
                    UpdateTutorialText(tutorialCount);
                }
                break;

            case 10:
                if (UserInput.instance.JumpInput)
                {
                    tutorialCount++;
                    UpdateTutorialText(0);
                }
                break;
        }

        if (UserInput.instance.SprintInput && tutorials[10].activeInHierarchy)
        {
            if (tutorialCount >= 11)
                UpdateTutorialText(0);
            else
                UpdateTutorialText(tutorialCount);
        }
    }

    public void UpdateTutorialText(int count)
    {
        tutorialPanel.SetActive(true);

        for (int i = 0; i < tutorials.Count; i++)
        {
            ExitTutorial(tutorials[i], count);
        }
    }

    private void EnterTutorial(GameObject textObj)
    {
        backgroundImg.gameObject.SetActive(true);
        backgroundImg.rectTransform.DOScale(Vector3.one, 0.3f)
            .From(Vector3.zero)
            .SetEase(Ease.OutBack);

        textObj.SetActive(true);
        textObj.transform.DOScale(Vector3.one, 0.3f)
            .From(Vector3.zero)
            .SetEase(Ease.OutBack);
    }

    private void ExitTutorial(GameObject textObj, int count)
    {
        textObj.transform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
             {
                 textObj.SetActive(false);

             }); 

        backgroundImg.rectTransform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                backgroundImg.gameObject.SetActive(false);

                if (count == 0)
                {
                    tutorialPanel.SetActive(false);
                    return;
                }

                EnterTutorial(tutorials[count - 1]);
            }); 
    }
}
