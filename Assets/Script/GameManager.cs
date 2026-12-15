
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Anime")]
    [SerializeField] private AnimeController animeController;

    [Header("Day")]
    [SerializeField] private TMP_Text dayText;

    [Header("Background")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite venetiaBackground;
    [SerializeField] private Sprite romeBackground;

    [Header("Screen Settings")]
    [SerializeField] private GameObject normalSlotScreen;
    [SerializeField] private GameObject assassinTeamScreen;

    [Header("Team Power Transfer")]
    [SerializeField] private TMP_Text normalTeamPowerText;
    [SerializeField] private TMP_Text assassinTeamPowerText;

    [Header("Assassin Team Images")]
    [SerializeField] private Image[] assassinImages = new Image[7];
    [SerializeField] private Sprite[] assassinSprites = new Sprite[7];

    private int day = 1;
    private bool isSpinning = false;
    private bool firstSpin = true;

    public void OnSlotButton()
    {
        if (isSpinning) return;

        isSpinning = true;

        if (!firstSpin)
        {
            day++;
            dayText.text = day.ToString("0");

            if (day == 5)
            {
                backgroundImage.sprite = venetiaBackground;
            }
            else if (day == 9)
            {
                firstSpin = false;
                StartAssassinTeamBattle();
                return;
            }
        }

        firstSpin = false;

        animeController.PlayAnime();
    }

    private void StartAssassinTeamBattle()
    {
        Debug.Log("Day 9：Assassin Team Battle 開始");

        // 総合力を引き継ぐ
        if (normalTeamPowerText != null &&
            assassinTeamPowerText != null)
        {
            assassinTeamPowerText.text = normalTeamPowerText.text;
        }

        // 7人の画像を設定
        for (int i = 0; i < assassinImages.Length; i++)
        {
            if (assassinImages[i] == null) continue;
            if (i >= assassinSprites.Length) continue;
            if (assassinSprites[i] == null) continue;

            assassinImages[i].sprite = assassinSprites[i];
        }

        // 画面切り替え
        if (normalSlotScreen != null)
        {
            normalSlotScreen.SetActive(false);
        }

        if (assassinTeamScreen != null)
        {
            assassinTeamScreen.SetActive(true);
        }

        isSpinning = false;

        // 今後ここに中ボス戦開始処理を追加
    }

    public void OnAllReelsStopped()
    {
        Debug.Log("全リール停止通知を受信");

        isSpinning = false;
    }
}
