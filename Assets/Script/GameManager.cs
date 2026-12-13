using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ReelManager reelManager;
    [SerializeField] private AnimeController animeController;
    [SerializeField] private TMP_Text dayText;

    [Header("ボーナス設定")]
    [SerializeField, Range(0f, 100f)]
    private float bonusProbability = 10f;

    [Header("背景設定")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite venetiaBackground;
    [SerializeField] private Sprite romeBackground;

    private int day = 1;
    private int buttonCount = 0;

    public void OnSlotButton()
    {
        if (buttonCount > 0)
        {
            day++;
            dayText.text = day.ToString("00");

            if (day == 9)
            {
                backgroundImage.sprite = venetiaBackground;
            }
            else if (day == 10)
            {
                backgroundImage.sprite = romeBackground;
            }
        }

        buttonCount++;

        if (Random.Range(0f, 100f) < bonusProbability)
        {
            animeController.PlayAnime();
            reelManager.StartBonusAllReels(Random.Range(2.1f, 2.3f));
        }
        else
        {
            reelManager.StartAllReels(Random.Range(1.1f, 1.3f));
        }

        reelManager.UpdateTeamPower();
    }
}