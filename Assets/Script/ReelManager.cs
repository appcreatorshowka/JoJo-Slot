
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

    [Header("Power Settings")]
    [SerializeField] private TMP_Text teamPowerText;

    [Header("Bonus Reel Timing")]
    [SerializeField] private float bonusExtraSpinMin = 2.2f;
    [SerializeField] private float bonusExtraSpinMax = 2.4f;

    private bool isMonitoring = false;
    private bool notifiedAllStopped = false;

    private Coroutine bonusStopCoroutine;

    // 現在のボーナス対象リール
    private int[] bonusReelIndexes = new int[0];

    // 通常当たり対象を設定
    public void SetBonusReels(int[] indexes)
    {
        bonusReelIndexes = indexes != null
            ? (int[])indexes.Clone()
            : new int[0];

        Debug.Log("[通常ボーナス対象] " +
            string.Join(", ", bonusReelIndexes));
    }

    // Jackpot対象を通常対象に追加する
    public void SetJackpotBonusReels(int[] indexes)
    {
        List<int> combined = new List<int>();

        // 通常当たり対象を維持
        foreach (int index in bonusReelIndexes)
        {
            if (!combined.Contains(index))
                combined.Add(index);
        }

        // Jackpot対象を追加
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

    // 全リール連続回転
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

    // 設定されている対象リールをボーナスモードへ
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
                Debug.LogError("ボーナス対象リールが不正です：" + index);
                continue;
            }

            if (reels[index] == null)
                continue;

            reels[index].BeginBonusContinuousSpin();

            Debug.Log("ボーナス回転切替：リール " + index);
        }
    }

    // 全リール時間指定回転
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

    // 全リール停止
    public void StopAllReelsContinuous(bool bonusHit)
    {
        if (reels == null || reels.Length == 0)
            return;

        CancelBonusStop();

        for (int i = 0; i < reels.Length; i++)
        {
            if (reels[i] == null)
                continue;

            // ボーナス対象は追加回転後に停止
            if (bonusHit &&
                System.Array.IndexOf(bonusReelIndexes, i) >= 0)
            {
                continue;
            }

            // それ以外は通常停止
            reels[i].RequestStopContinuousSpin(false, false);
        }

        if (bonusHit && bonusReelIndexes.Length > 0)
        {
            bonusStopCoroutine = StartCoroutine(StopBonusReels());
        }

        StartMonitoring();
    }

    // 旧呼び出しとの互換性
    public void StopAllReelsContinuous(bool bonusHit, bool force20)
    {
        StopAllReelsContinuous(bonusHit);
    }

    // ボーナス対象を追加回転後に停止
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
                reels[index].RequestStopContinuousSpin(true, false);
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

    private void StartMonitoring()
    {
        isMonitoring = true;
    }

    private void Update()
    {
        if (!isMonitoring || reels == null)
            return;

        UpdateTeamPower();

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

            if (gameManager != null)
            {
                gameManager.OnAllReelsStopped();
            }
            else
            {
                Debug.LogError("GameManagerが設定されていません");
            }
        }
    }

    // チーム合計パワー更新
    private void UpdateTeamPower()
    {
        if (teamPowerText == null || reels == null)
            return;

        int totalPower = 0;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                totalPower += reel.Power;
        }

        teamPowerText.text = totalPower.ToString();
    }
}
