
using System.Collections;
using UnityEngine;

public class BossBattleController : MonoBehaviour
{
    [Header("GameManager")]
    [SerializeField] private GameManager gameManager;

    [Header("Boss Images")]
    [SerializeField] private GameObject[] bossImages = new GameObject[14];

    [Header("Display Settings")]
    [SerializeField] private float displayDuration = 2f;

    [Header("Ending Probability")]
    [SerializeField] private int fixedEnd1Rate = 30;

    private Coroutine battleCoroutine;
    private bool isBattleRunning;

    // 大ボス戦開始
    public void StartBattle(int teamPower)
    {
        if (isBattleRunning)
        {
            Debug.LogWarning("大ボス戦はすでに進行中です。");
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("GameManagerが設定されていません。");
            return;
        }

        if (teamPower < 0 || !ValidateReferences())
            return;

        HideBossImages();

        isBattleRunning = true;
        battleCoroutine = StartCoroutine(BattleSequence(teamPower));
    }

    // 大ボス戦シーケンス
    private IEnumerator BattleSequence(int teamPower)
    {
        Debug.Log("大ボス戦開始。総合力：" + teamPower);

        // Boss(1)～Boss(9)
        yield return StartCoroutine(ShowBossImages(0, 9));

        // エンディング抽選
        int ending = DrawEnding(teamPower);

        Debug.Log("大ボス戦抽選結果：End番号 " + ending);

        // End(1)・End(2)の場合はBoss(10)～Boss(14)
        if (ending == 1 || ending == 2)
        {
            yield return StartCoroutine(ShowBossImages(9, 14));
        }

        // ボス画像を非表示
        HideBossImages();

        // GameManagerに結果を通知
        // 0 = End
        // 1 = End(1)
        // 2 = End(2)
        gameManager.ShowBossEnding(ending);

        isBattleRunning = false;
        battleCoroutine = null;
    }

    // ボス画像を順番に表示
    private IEnumerator ShowBossImages(int startIndex, int endIndex)
    {
        for (int i = startIndex; i < endIndex; i++)
        {
            HideBossImages();

            bossImages[i].SetActive(true);

            Debug.Log("Boss(" + (i + 1) + ") 表示");

            yield return new WaitForSeconds(displayDuration);
        }

        HideBossImages();
    }

    // エンディング抽選
    private int DrawEnding(int teamPower)
    {
        int endRate;

        // End：総合力依存
        if (teamPower >= 400)
            endRate = 60;
        else if (teamPower >= 380)
            endRate = 50;
        else if (teamPower >= 360)
            endRate = 40;
        else if (teamPower >= 340)
            endRate = 30;
        else if (teamPower >= 320)
            endRate = 20;
        else if (teamPower >= 300)
            endRate = 10;
        else
            endRate = 0;

        // End(1)：固定確率
        int end1Rate = Mathf.Clamp(fixedEnd1Rate, 0, 100 - endRate);

        // End(2)：残り
        int end2Rate = 100 - endRate - end1Rate;

        int roll = Random.Range(0, 100);

        Debug.Log(
            "エンディング抽選値：" + roll +
            " / End：" + endRate +
            "% / End(1)：" + end1Rate +
            "% / End(2)：" + end2Rate + "%"
        );

        // 0 = End
        if (roll < endRate)
            return 0;

        // 1 = End(1)
        if (roll < endRate + end1Rate)
            return 1;

        // 2 = End(2)
        return 2;
    }

    // ボス画像をすべて非表示
    private void HideBossImages()
    {
        if (bossImages == null)
            return;

        foreach (GameObject boss in bossImages)
        {
            if (boss != null)
                boss.SetActive(false);
        }
    }

    // Inspector参照チェック
    private bool ValidateReferences()
    {
        if (bossImages == null || bossImages.Length < 14)
        {
            Debug.LogError("Boss Imagesには14枚設定してください。");
            return false;
        }

        for (int i = 0; i < 14; i++)
        {
            if (bossImages[i] == null)
            {
                Debug.LogError(
                    "Boss Images Element " + i + " が未設定です。"
                );
                return false;
            }
        }

        return true;
    }

    // 大ボス戦停止
    public void StopBattle()
    {
        if (battleCoroutine != null)
        {
            StopCoroutine(battleCoroutine);
            battleCoroutine = null;
        }

        isBattleRunning = false;
        HideBossImages();
    }

    private void OnDestroy()
    {
        StopBattle();
    }
}
