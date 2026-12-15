
using System.Text.RegularExpressions;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Anime")]
    [SerializeField] private AnimeController animeController;

    [Header("Day")]
    [SerializeField] private TMP_Text dayText;

    [Header("Normal Background")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite venetiaBackground;
    [SerializeField] private Sprite romeBackground;

    [Header("Screen Settings")]
    [SerializeField] private GameObject normalSlotScreen;
    [SerializeField] private GameObject assassinTeamScreen;
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private GameObject bossScreen;

    [Header("Team Power Transfer")]
    [SerializeField] private TMP_Text normalTeamPowerText;
    [SerializeField] private TMP_Text assassinTeamPowerText;

    [Header("Assassin Battle")]
    [SerializeField] private AssassinBattleController assassinBattleController;

    [Header("Assassin Battle Background")]
    [SerializeField] private Image assassinBattleBackground;
    [SerializeField] private Sprite[] assassinBattleBackgrounds = new Sprite[7];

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
                StartAssassinTeamBattle();
                return;
            }
        }

        firstSpin = false;
        animeController.PlayAnime();
    }

    private void StartAssassinTeamBattle()
    {
        Debug.Log("Day 9：暗殺者チーム戦開始");

        int power = GetTeamPower();

        if (power < 0)
        {
            Debug.LogError("総合力を取得できません。");
            isSpinning = false;
            return;
        }

        if (assassinTeamPowerText != null)
        {
            assassinTeamPowerText.text = power.ToString();
        }

        if (normalSlotScreen != null)
            normalSlotScreen.SetActive(false);

        if (assassinTeamScreen != null)
            assassinTeamScreen.SetActive(true);

        isSpinning = false;

        if (assassinBattleController != null)
        {
            assassinBattleController.StartBattle(power);
        }
        else
        {
            Debug.LogError("AssassinBattleControllerが設定されていません。");
        }
    }

    private int GetTeamPower()
    {
        if (normalTeamPowerText == null)
        {
            Debug.LogError("Normal Team Power Textが未設定です。");
            return -1;
        }

        Match match = Regex.Match(normalTeamPowerText.text, @"\d+");

        if (match.Success && int.TryParse(match.Value, out int power))
            return power;

        Debug.LogError("総合力を読み取れません：" + normalTeamPowerText.text);
        return -1;
    }

    // 撃破成功後に呼び出す。defeatedCountは1～7。
    public void ChangeAssassinBattleBackground(int defeatedCount)
    {
        if (assassinBattleBackground == null)
        {
            Debug.LogError("Assassin Battle Background Imageが未設定です。");
            return;
        }

        if (defeatedCount < 1 || defeatedCount > 7)
        {
            Debug.LogError("背景変更の人数指定が不正です：" + defeatedCount);
            return;
        }

        if (assassinBattleBackgrounds == null ||
            assassinBattleBackgrounds.Length < defeatedCount)
        {
            Debug.LogError("背景画像配列のサイズが不足しています。");
            return;
        }

        Sprite nextBackground = assassinBattleBackgrounds[defeatedCount - 1];

        if (nextBackground == null)
        {
            Debug.LogError(defeatedCount + "人目撃破後の背景画像が未設定です。");
            return;
        }

        assassinBattleBackground.sprite = nextBackground;

        Debug.Log(defeatedCount + "人目撃破後：背景変更");
    }

    public void OnAssassinBattleDefeated()
    {
        Debug.Log("暗殺者チームに敗北");

        if (assassinTeamScreen != null)
            assassinTeamScreen.SetActive(false);

        if (defeatScreen != null)
            defeatScreen.SetActive(true);
        else
            Debug.LogError("Defeat Screenが設定されていません。");
    }

    public void OnAssassinBattleCleared()
    {
        Debug.Log("暗殺者7人全員撃破");

        if (assassinTeamScreen != null)
            assassinTeamScreen.SetActive(false);

        if (bossScreen != null)
            bossScreen.SetActive(true);
        else
            Debug.LogError("Boss Screenが設定されていません。");
    }

    public void OnAllReelsStopped()
    {
        Debug.Log("全リール停止通知を受信");
        isSpinning = false;
    }
}
