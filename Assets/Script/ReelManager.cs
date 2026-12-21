
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ReelManager : MonoBehaviour
{
    [Header("Reel Settings")]
    [SerializeField] private ReelController[] reels;

    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;

    [Header("Bonus Reel Timing")]
    [SerializeField] private float bonusExtraSpinMin = 2.2f;
    [SerializeField] private float bonusExtraSpinMax = 2.4f;

    private bool isMonitoring = false;
    private bool notifiedAllStopped = false;

    private Coroutine bonusStopCoroutine;

    // 前回までの累積Power
    private int previousTotalPower = 0;

    // 現在のボーナス対象リール
    private int[] bonusReelIndexes = new int[0];

    // =====================================
    // 新しいゲーム開始時の初期化
    // =====================================

    public void ResetAllReelsPower()
    {
        CancelBonusStop();

        isMonitoring = false;
        notifiedAllStopped = false;

        previousTotalPower = 0;
        bonusReelIndexes = new int[0];

        int resetCount = 0;

        if (reels != null)
        {
            foreach (ReelController reel in reels)
            {
                if (reel == null)
                    continue;

                reel.ResetPower();
                resetCount++;
            }
        }

        Debug.Log(
            "ReelManager：リールPower初期化 " +
            resetCount + " / 8個"
        );

        if (resetCount != 8)
        {
            Debug.LogError(
                "ReelManagerのReelsに8個すべてのReelControllerを設定してください。"
            );
        }
    }

    // =====================================
    // 通常当たり対象を設定
    // =====================================

    public void SetBonusReels(int[] indexes)
    {
        bonusReelIndexes = indexes != null
            ? (int[])indexes.Clone()
            : new int[0];

        Debug.Log("[通常ボーナス対象] " +
            string.Join(", ", bonusReelIndexes));
    }

    // =====================================
    // Jackpot対象を通常対象に追加
    // =====================================

    public void SetJackpotBonusReels(int[] indexes)
    {
        List<int> combined = new List<int>();

        foreach (int index in bonusReelIndexes)
        {
            if (!combined.Contains(index))
                combined.Add(index);
        }

        if (indexes != null)
        {
            foreach (int index in indexes)
            {
                if (!combined.Contains(index))
                    combined.Add(index);
            }
        }

        bonusReelIndexes = combined.ToArray();

        Debug.Log("[Jackpotボーナス対象] " +
            string.Join(", ", bonusReelIndexes));
    }

    // =====================================
    // 全リール連続回転
    // =====================================

    public void StartAllReelsContinuous()
    {
        if (reels == null || reels.Length == 0)
            return;

        CancelBonusStop();

        notifiedAllStopped = false;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                reel.StartContinuousSpin();
        }

        StartMonitoring();
    }

    // =====================================
    // 対象リールをボーナスモードへ
    // =====================================

    public void BeginCharacterBonus()
    {
        if (reels == null)
            return;

        Debug.Log("[ボーナス切替対象] " +
            string.Join(", ", bonusReelIndexes));

        foreach (int index in bonusReelIndexes)
        {
            if (index < 0 || index >= reels.Length)
            {
                Debug.LogError(
                    "ボーナス対象リールが不正です：" + index
                );
                continue;
            }

            if (reels[index] == null)
                continue;

            reels[index].BeginBonusContinuousSpin();

            Debug.Log("ボーナス回転切替：リール " + index);
        }
    }

    // =====================================
    // 全リール時間指定回転
    // =====================================

    public void StartAllReels(float duration)
    {
        if (reels == null || reels.Length == 0)
            return;

        notifiedAllStopped = false;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                reel.StartSpin(duration);
        }

        StartMonitoring();
    }

    // =====================================
    // 全リール停止
    // =====================================

    public void StopAllReelsContinuous(bool bonusHit)
    {
        if (reels == null || reels.Length == 0)
            return;

        CancelBonusStop();

        for (int i = 0; i < reels.Length; i++)
        {
            if (reels[i] == null)
                continue;

            if (bonusHit &&
                System.Array.IndexOf(bonusReelIndexes, i) >= 0)
            {
                continue;
            }

            reels[i].RequestStopContinuousSpin(false, false);
        }

        if (bonusHit && bonusReelIndexes.Length > 0)
        {
            bonusStopCoroutine =
                StartCoroutine(StopBonusReels());
        }

        StartMonitoring();
    }

    // 旧呼び出しとの互換性
    public void StopAllReelsContinuous(
        bool bonusHit,
        bool force20)
    {
        StopAllReelsContinuous(bonusHit);
    }

    // =====================================
    // ボーナス対象を追加回転後に停止
    // =====================================

    private IEnumerator StopBonusReels()
    {
        float extraSpinTime = Random.Range(
            bonusExtraSpinMin,
            bonusExtraSpinMax
        );

        yield return new WaitForSeconds(extraSpinTime);

        foreach (int index in bonusReelIndexes)
        {
            if (index < 0 || index >= reels.Length)
                continue;

            if (reels[index] != null)
            {
                reels[index].RequestStopContinuousSpin(
                    true,
                    false
                );
            }
        }

        bonusStopCoroutine = null;
    }

    private void CancelBonusStop()
    {
        if (bonusStopCoroutine != null)
        {
            StopCoroutine(bonusStopCoroutine);
            bonusStopCoroutine = null;
        }
    }

    // =====================================
    // 全リール停止監視
    // =====================================

    private void StartMonitoring()
    {
        isMonitoring = true;
    }

    private void Update()
    {
        if (!isMonitoring || reels == null)
            return;

        bool allStopped = true;

        foreach (ReelController reel in reels)
        {
            if (reel != null && reel.IsSpinning)
            {
                allStopped = false;
                break;
            }
        }

        if (allStopped && !notifiedAllStopped)
        {
            isMonitoring = false;
            notifiedAllStopped = true;

            Debug.Log("全リール停止");

            // 今回増えたPowerだけ取得
            int dailyTeamPower = UpdateTeamPower();

            if (gameManager != null)
            {
                // 今回のPowerだけ加算
                gameManager.AddDailyTeamPower(
                    dailyTeamPower
                );

                gameManager.OnAllReelsStopped();

                Debug.Log(
                    "1日分のTeam Power：" + dailyTeamPower
                );
            }
            else
            {
                Debug.LogError(
                    "GameManagerが設定されていません"
                );
            }
        }
    }

    // =====================================
    // チームPowerの増加分を計算
    // =====================================

    private int UpdateTeamPower()
    {
        if (reels == null)
            return 0;

        int totalPower = 0;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                totalPower += reel.Power;
        }

        // 前回との差分を計算
        int dailyPower = totalPower - previousTotalPower;

        // 今回の累積Powerを保存
        previousTotalPower = totalPower;

        return dailyPower;
    }
}
