using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AssassinBattleController : MonoBehaviour
{
    [Header("GameManager")]
    [SerializeField] private GameManager gameManager;

    [Header("End(3) 撃破表示")]
    [SerializeField] private GameObject[] bullets = new GameObject[6];

    [Header("暗殺者の画像（登場時）")]
    [SerializeField] private Image[] assassinImages = new Image[7];

    [Header("撃破後の画像")]
    [SerializeField] private Sprite[] assassinSprites = new Sprite[7];

    [Header("カットイン設定")]
    [SerializeField] private float moveDistance = 700f;
    [SerializeField] private float cutInDuration = 0.6f;

    [Header("撃破後の演出")]
    [SerializeField] private float shakeDuration = 0.5f;
    [SerializeField] private float shakeStrength = 30f;
    [SerializeField] private float nextAssassinDelay = 0.3f;

    private int teamPower;
    private int currentAssassin;
    private bool battleRunning;

    private Vector2[] originalPositions = new Vector2[7];
    private Sprite[] originalSprites = new Sprite[7];

    // 暗殺者の名前（戦闘順）
    private readonly string[] assassinNames =
    {
        "ホルマジオ",
        "イルーゾォ",
        "プロシュート",
        "ペッシ",
        "メローネ",
        "ギアッチョ",
        "リゾット"
    };

    // 総合力の閾値
    private readonly int[] powerThresholds =
    {
        400, 380, 360, 340, 320, 300, 0
    };

    // 撃破確率テーブル
    private readonly int[,] probabilityTable =
    {
        { 100, 100, 100, 95, 95, 90, 90 },
        { 100, 100, 100, 90, 90, 80, 80 },
        { 90, 90, 90, 85, 85, 80, 80 },
        { 90, 90, 90, 80, 80, 75, 75 },
        { 80, 80, 80, 70, 70, 60, 60 },
        { 70, 70, 70, 60, 60, 50, 50 },
        { 60, 60, 60, 50, 50, 40, 40 }
    };

    private void Awake()
    {
        for (int i = 0; i < 7; i++)
        {
            if (assassinImages[i] == null) continue;

            originalPositions[i] =
                assassinImages[i].rectTransform.anchoredPosition;

            originalSprites[i] = assassinImages[i].sprite;
        }
    }

    // 暗殺者チーム戦開始
    public void StartBattle(int power)
    {
        if (gameManager == null)
        {
            Debug.LogError("GameManagerがInspectorに設定されていません。");
            return;
        }

        StopBattle();

        // Bulletをすべて非表示にする
        UpdateBullets(0);

        teamPower = power;
        currentAssassin = 0;
        battleRunning = true;

        for (int i = 0; i < 7; i++)
        {
            if (assassinImages[i] == null) continue;

            Image image = assassinImages[i];

            image.rectTransform.DOKill();
            image.rectTransform.anchoredPosition = originalPositions[i];

            image.sprite = originalSprites[i];
            image.enabled = false;
            image.color = Color.white;
        }

        Debug.Log("暗殺者チーム戦開始 総合力：" + teamPower);

        ShowCurrentAssassin();
    }

    // 現在の暗殺者を表示
    private void ShowCurrentAssassin()
    {
        if (!battleRunning) return;

        if (currentAssassin >= 7)
        {
            battleRunning = false;

            Debug.Log("暗殺者7人全員撃破");

            // 全員撃破したのでBulletをすべて表示
            UpdateBullets(6);

            gameManager.OnAssassinBattleCleared();
            return;
        }

        Image image = assassinImages[currentAssassin];

        if (image == null)
        {
            Debug.LogError(
                (currentAssassin + 1) + "人目のImageが未設定です。"
            );

            battleRunning = false;
            return;
        }

        gameManager.ChangeAssassinBattleBackground(
            currentAssassin + 1
        );

        image.enabled = true;
        image.color = Color.white;

        RectTransform rect = image.rectTransform;

        Vector2 targetPosition =
            originalPositions[currentAssassin];

        rect.anchoredPosition =
            targetPosition + Vector2.down * moveDistance;

        Debug.Log(
            (currentAssassin + 1) + "人目 登場・背景変更"
        );

        rect.DOAnchorPos(targetPosition, cutInDuration)
            .SetEase(Ease.OutCubic)
            .OnComplete(ResolveBattle);
    }

    // 戦闘結果を判定
    private void ResolveBattle()
    {
        if (!battleRunning) return;

        int probability =
            GetProbability(teamPower, currentAssassin);

        int lottery = Random.Range(0, 100);

        Debug.Log(
            (currentAssassin + 1) +
            "人目 撃破確率：" + probability +
            "% / 抽選：" + lottery
        );

        if (lottery < probability)
        {
            // 1～6人目：50、7人目：100
            int bonusPower =
                currentAssassin == 6 ? 100 : 50;

            gameManager.AddTeamPower(bonusPower);

            Debug.Log(
                assassinNames[currentAssassin] +
                " 撃破成功！ +" + bonusPower
            );

            ShowDefeatedImage();
        }
        else
        {
            Debug.Log(
                assassinNames[currentAssassin] + "に敗北"
            );

            battleRunning = false;

            // 撃破人数に応じてBulletを表示
            UpdateBullets(currentAssassin);

            // 敗北した暗殺者名を登録
            gameManager.SetDefeatedAssassinName(
                assassinNames[currentAssassin]
            );

            gameManager.OnAssassinBattleDefeated();
        }
    }

    // 撃破後の画像を表示
    private void ShowDefeatedImage()
    {
        Image image = assassinImages[currentAssassin];

        if (assassinSprites[currentAssassin] != null)
        {
            image.sprite = assassinSprites[currentAssassin];
        }
        else
        {
            Debug.LogError(
                (currentAssassin + 1) +
                "人目の撃破後Spriteが未設定です。"
            );
        }

        Debug.Log(
            (currentAssassin + 1) + "人目 撃破・画像差し替え"
        );

        RectTransform rect = image.rectTransform;

        rect.DOShakeAnchorPos(
            shakeDuration,
            shakeStrength,
            20,
            90f,
            false,
            true
        ).OnComplete(() =>
        {
            if (!battleRunning) return;

            currentAssassin++;

            if (currentAssassin >= 7)
            {
                ShowCurrentAssassin();
                return;
            }

            DOVirtual.DelayedCall(nextAssassinDelay, () =>
            {
                if (battleRunning)
                    ShowCurrentAssassin();
            });
        });
    }

    // 総合力と順番から撃破確率を取得
    private int GetProbability(int power, int index)
    {
        for (int i = 0; i < powerThresholds.Length; i++)
        {
            if (power >= powerThresholds[i])
                return probabilityTable[i, index];
        }

        return 40;
    }

    // Bulletの表示を撃破人数に応じて切り替える
    private void UpdateBullets(int defeatedCount)
    {
        for (int i = 0; i < bullets.Length; i++)
        {
            if (bullets[i] == null) continue;

            bullets[i].SetActive(i < defeatedCount);
        }
    }

    // 戦闘停止
    public void StopBattle()
    {
        battleRunning = false;

        if (assassinImages == null) return;

        foreach (Image image in assassinImages)
        {
            if (image == null) continue;

            image.rectTransform.DOKill();
        }
    }

    private void OnDestroy()
    {
        StopBattle();
    }
}