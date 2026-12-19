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

    [Header("Boss Ending Score")]
    [SerializeField] private TMP_Text teamPowerText3;
    [SerializeField] private TMP_Text teamPowerText4;
    [SerializeField] private TMP_Text teamPowerText5;

    [Header("Assassin Battle")]
    [SerializeField] private AssassinBattleController assassinBattleController;

    [Header("Assassin Battle Background")]
    [SerializeField] private Image assassinBattleBackground;
    [SerializeField] private Sprite[] assassinBattleBackgrounds = new Sprite[7];

    [Header("Assassin Defeat Information")]
    [SerializeField] private TMP_Text defeatedAssassinText;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Boss Battle")]
    [SerializeField] private BossBattleController bossBattleController;

    private int day = 1;
    private int currentTeamPower = 0;
    private string defeatedAssassinName = "";

    private bool isSpinning = false;
    private bool firstSpin = true;

    // 日別Powerの二重加算防止
    private int lastAddedDailyPowerDay = 0;

    // ボスエンディングスコアの二重加算防止
    private bool bossEndingScoreApplied = false;

    // 現在の累積総合力を取得
    public int GetTeamPower()
    {
        return currentTeamPower;
    }

    // Day1～8のPower加算
    public void AddDailyTeamPower(int power)
    {
        if (day < 1 || day > 8)
            return;

        if (lastAddedDailyPowerDay == day)
        {
            Debug.LogWarning(
                "Day" + day + "：Team Power二重加算を防止しました"
            );
            return;
        }

        if (power <= 0)
        {
            Debug.LogWarning(
                "Day" + day + "：加算Powerが0以下です：" + power
            );
            return;
        }

        lastAddedDailyPowerDay = day;

        currentTeamPower += power;

        UpdateTeamPowerDisplay();

        Debug.Log(
            "Day" + day +
            " Power加算：" + power +
            " / Team Power：" + currentTeamPower
        );
    }

    // Day9の暗殺者撃破Power加算
    public void AddTeamPower(int power)
    {
        if (power <= 0)
            return;

        currentTeamPower += power;

        if (assassinTeamPowerText != null)
            assassinTeamPowerText.text = currentTeamPower.ToString();

        if (finalScoreText != null)
            finalScoreText.text = currentTeamPower.ToString();

        Debug.Log(
            "撃破Power加算：" + power +
            " / 総合力：" + currentTeamPower
        );
    }

    // Day1～8のTeamPower表示更新
    private void UpdateTeamPowerDisplay()
    {
        if (normalTeamPowerText != null)
            normalTeamPowerText.text = currentTeamPower.ToString();

        if (assassinTeamPowerText != null)
            assassinTeamPowerText.text = currentTeamPower.ToString();
    }

    // 敗北した暗殺者名を登録
    public void SetDefeatedAssassinName(string name)
    {
        defeatedAssassinName = name;

        if (defeatedAssassinText != null)
            defeatedAssassinText.text =
                defeatedAssassinName + "に敗北した。";

        Debug.Log("敗北した暗殺者：" + defeatedAssassinName);
    }

    public string GetDefeatedAssassinName()
    {
        return defeatedAssassinName;
    }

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

    // Day9：暗殺者チーム戦開始
    private void StartAssassinTeamBattle()
    {
        Debug.Log("Day9：暗殺者チーム戦開始");

        if (assassinTeamPowerText != null)
            assassinTeamPowerText.text = currentTeamPower.ToString();

        if (finalScoreText != null)
            finalScoreText.text = currentTeamPower.ToString();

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

    // 暗殺者登場時の背景変更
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

        Sprite nextBackground =
            assassinBattleBackgrounds[defeatedCount - 1];

        if (nextBackground == null)
        {
            Debug.LogError(defeatedCount + "人目の背景画像が未設定です。");
            return;
        }

        assassinBattleBackground.sprite = nextBackground;

        Debug.Log(defeatedCount + "人目：背景変更");
    }

    // 暗殺者チームに敗北
    public void OnAssassinBattleDefeated()
    {
        Debug.Log(
            "暗殺者チームに敗北：" + defeatedAssassinName
        );

        ShowAssassinDefeatEnding();
    }

    // 暗殺者7人全員撃破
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

    // End(3)：暗殺者敗北エンディング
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

        if (defeatedAssassinText != null)
            defeatedAssassinText.text =
                defeatedAssassinName + "に敗北した。";

        if (finalScoreText != null)
            finalScoreText.text = currentTeamPower.ToString();
    }

    // 大ボス戦エンディング
    // ending 0：End
    // ending 1：End(2)
    // ending 2：End(3)
    public void ShowBossEnding(int ending)
    {
        Debug.Log("大ボス戦 Ending " + ending);

        if (ending < 0 || ending > 2)
        {
            Debug.LogError("エンディング番号が不正です：" + ending);
            return;
        }

        if (bossEndings == null || bossEndings.Length < 3)
        {
            Debug.LogError("Boss Endingsには3つ設定してください。");
            return;
        }

        // エンディング表示前にスコア加算
        ApplyBossEndingScore(ending);

        HideBattleScreens();
        HideAllEndings();

        if (gameEndRoot != null)
            gameEndRoot.SetActive(true);
        else
        {
            Debug.LogError("Game End Rootが未設定です。");
            return;
        }

        if (bossEndings[ending] != null)
        {
            bossEndings[ending].SetActive(true);

            Debug.Log(
                "大ボス戦 Ending " + ending +
                " 表示完了"
            );
        }
        else
        {
            Debug.LogError(
                "Boss Endings[" + ending + "] が未設定です。"
            );
        }
    }

    // ボスエンディング別スコア加算
    private void ApplyBossEndingScore(int ending)
    {
        if (bossEndingScoreApplied)
        {
            Debug.LogWarning("ボスエンディングのスコアは加算済みです。");
            return;
        }

        int bonusPower = 0;
        TMP_Text targetText = null;

        switch (ending)
        {
            case 0:
                // End：+200 → TeamPower TMP(3)
                bonusPower = 200;
                targetText = teamPowerText3;
                break;

            case 1:
                // End(2)：+100 → TeamPower TMP(4)
                bonusPower = 100;
                targetText = teamPowerText4;
                break;

            case 2:
                // End(3)：+50 → TeamPower TMP(5)
                bonusPower = 50;
                targetText = teamPowerText5;
                break;

            default:
                Debug.LogError("不正なエンディング番号です：" + ending);
                return;
        }

        currentTeamPower += bonusPower;
        bossEndingScoreApplied = true;

        if (targetText != null)
        {
            targetText.text = currentTeamPower.ToString();
        }
        else
        {
            Debug.LogError(
                "エンディング用TeamPower TMPがInspectorに設定されていません。"
            );
        }

        if (finalScoreText != null)
            finalScoreText.text = currentTeamPower.ToString();

        Debug.Log(
            "Boss Endingスコア加算：" + bonusPower +
            " / 最終総合力：" + currentTeamPower
        );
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

    // 全リール停止通知
    public void OnAllReelsStopped()
    {
        Debug.Log("全リール停止通知を受信");

        isSpinning = false;
    }
}