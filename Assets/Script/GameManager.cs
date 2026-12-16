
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

    [Header("Screens")]
    [SerializeField] private GameObject normalSlotScreen;
    [SerializeField] private GameObject assassinTeamScreen;
    [SerializeField] private GameObject bossScreen;

    [Header("Ending Management")]
    [SerializeField] private GameObject gameEndRoot;
    [SerializeField] private GameObject assassinDefeatEnding;
    [SerializeField] private GameObject[] bossEndings = new GameObject[3];

    [Header("Team Power")]
    [SerializeField] private TMP_Text normalTeamPowerText;
    [SerializeField] private TMP_Text assassinTeamPowerText;

    [Header("Assassin Battle")]
    [SerializeField] private AssassinBattleController assassinBattleController;

    [Header("Assassin Battle Background")]
    [SerializeField] private Image assassinBattleBackground;
    [SerializeField] private Sprite[] assassinBattleBackgrounds = new Sprite[7];

    [Header("Boss Battle")]
    [SerializeField] private BossBattleController bossBattleController;

    private int day = 1;
    private int currentTeamPower = -1;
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

        currentTeamPower = GetTeamPower();

        if (currentTeamPower < 0)
        {
            Debug.LogError("総合力を取得できません。");
            isSpinning = false;
            return;
        }

        if (assassinTeamPowerText != null)
            assassinTeamPowerText.text = currentTeamPower.ToString();

        HideAllEndings();

        if (normalSlotScreen != null)
            normalSlotScreen.SetActive(false);

        if (assassinTeamScreen != null)
            assassinTeamScreen.SetActive(true);

        isSpinning = false;

        if (assassinBattleController != null)
            assassinBattleController.StartBattle(currentTeamPower);
        else
            Debug.LogError("AssassinBattleControllerが未設定です。");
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

    // 暗殺者の登場時に背景を変更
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
            Debug.LogError(defeatedCount + "人目の背景画像が未設定です。");
            return;
        }

        assassinBattleBackground.sprite = nextBackground;

        Debug.Log(defeatedCount + "人目：背景変更");
    }

    // 暗殺者チーム敗北
    public void OnAssassinBattleDefeated()
    {
        Debug.Log("暗殺者チームに敗北");

        ShowAssassinDefeatEnding();
    }

    // 暗殺者チーム突破
    public void OnAssassinBattleCleared()
    {
        Debug.Log("暗殺者7人全員撃破");

        if (assassinTeamScreen != null)
            assassinTeamScreen.SetActive(false);

        StartBossBattle();
    }

    // 大ボス戦開始
    private void StartBossBattle()
    {
        Debug.Log("大ボス戦開始");

        HideAllEndings();

        if (bossScreen != null)
            bossScreen.SetActive(true);
        else
        {
            Debug.LogError("Boss Screenが未設定です。");
            return;
        }

        if (bossBattleController != null)
            bossBattleController.StartBattle(currentTeamPower);
        else
            Debug.LogError("BossBattleControllerが未設定です。");
    }

    // 暗殺者チーム敗北エンディング
    public void ShowAssassinDefeatEnding()
    {
        Debug.Log("暗殺者敗北エンディング表示");

        HideBattleScreens();
        HideAllEndings();

        if (gameEndRoot != null)
            gameEndRoot.SetActive(true);

        if (assassinDefeatEnding != null)
            assassinDefeatEnding.SetActive(true);
        else
            Debug.LogError("Assassin Defeat Endingが未設定です。");
    }

    // 大ボス戦エンディング
    public void ShowBossEnding(int ending)
    {
        Debug.Log("大ボス戦 Ending " + ending);

        if (ending < 1 || ending > 3)
        {
            Debug.LogError("エンディング番号が不正です：" + ending);
            return;
        }

        HideBattleScreens();
        HideAllEndings();

        if (gameEndRoot != null)
            gameEndRoot.SetActive(true);
        else
        {
            Debug.LogError("Game End Rootが未設定です。");
            return;
        }

        if (bossEndings[ending - 1] != null)
        {
            bossEndings[ending - 1].SetActive(true);
            Debug.Log("大ボス戦 Ending " + ending + " 表示完了");
        }
        else
        {
            Debug.LogError("Boss Ending " + ending + " が未設定です。");
        }
    }

    // 戦闘画面をすべて閉じる
    private void HideBattleScreens()
    {
        if (normalSlotScreen != null)
            normalSlotScreen.SetActive(false);

        if (assassinTeamScreen != null)
            assassinTeamScreen.SetActive(false);

        if (bossScreen != null)
            bossScreen.SetActive(false);
    }

    // エンディングをすべて閉じる
    private void HideAllEndings()
    {
        if (gameEndRoot != null)
            gameEndRoot.SetActive(false);

        if (assassinDefeatEnding != null)
            assassinDefeatEnding.SetActive(false);

        if (bossEndings != null)
        {
            foreach (GameObject ending in bossEndings)
            {
                if (ending != null)
                    ending.SetActive(false);
            }
        }
    }

    public void OnAllReelsStopped()
    {
        Debug.Log("全リール停止通知を受信");
        isSpinning = false;
    }
}
