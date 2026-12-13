
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private AnimeController animeController;
    [SerializeField] private TMP_Text dayText;

    [Header("背景設定")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite venetiaBackground;
    [SerializeField] private Sprite romeBackground;

    private int day = 1;
    private int buttonCount = 0;

    public void OnSlotButton()
    {
        // 2回目以降はDayを進める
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

        // 演出・抽選・リール回転はAnimeControllerに任せる
        animeController.PlayAnime();
    }
}
