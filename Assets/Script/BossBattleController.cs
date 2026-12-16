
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

    private Coroutine battleCoroutine;
    private bool isBattleRunning;

    public void StartBattle(int teamPower)
    {
        if (isBattleRunning)
        {
            Debug.LogWarning("大ボス戦はすでに進行中です。");
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("GameManagerが未設定です。");
            return;
        }

        if (teamPower < 0 || !ValidateReferences())
            return;

        HideBossImages();

        isBattleRunning = true;
        battleCoroutine = StartCoroutine(BattleSequence(teamPower));
    }

    private IEnumerator BattleSequence(int teamPower)
    {
        Debug.Log("大ボス戦開始。総合力：" + teamPower);

        // Boss(1)～Boss(9)
        yield return StartCoroutine(ShowBossImages(0, 9));

        // エンディング抽選
        int ending = DrawEnding(teamPower);

        Debug.Log("大ボス戦抽選結果：End" + ending);

        // End1・End2の場合はBoss(10)～Boss(14)
        if (ending == 1 || ending == 2)
        {
            yield return StartCoroutine(ShowBossImages(9, 14));
        }

        // GameManagerに結果を通知
        HideBossImages();
        gameManager.ShowBossEnding(ending);

        isBattleRunning = false;
        battleCoroutine = null;
    }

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

    private int DrawEnding(int teamPower)
    {
        int end1Rate;
        const int end2Rate = 30;

        if (teamPower >= 400)
            end1Rate = 60;
        else if (teamPower >= 380)
            end1Rate = 50;
        else if (teamPower >= 360)
            end1Rate = 40;
        else if (teamPower >= 340)
            end1Rate = 30;
        else if (teamPower >= 320)
            end1Rate = 20;
        else if (teamPower >= 300)
            end1Rate = 10;
        else
            end1Rate = 0;

        int end3Rate = 100 - end1Rate - end2Rate;
        int roll = Random.Range(0, 100);

        Debug.Log(
            "抽選値：" + roll +
            " / End1：" + end1Rate +
            "% / End2：" + end2Rate +
            "% / End3：" + end3Rate + "%"
        );

        if (roll < end1Rate)
            return 1;

        if (roll < end1Rate + end2Rate)
            return 2;

        return 3;
    }

    private void HideBossImages()
    {
        if (bossImages == null) return;

        foreach (GameObject boss in bossImages)
        {
            if (boss != null)
                boss.SetActive(false);
        }
    }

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
                Debug.LogError("Boss Images Element " + i + " が未設定です。");
                return false;
            }
        }

        return true;
    }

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
