
using System.Collections;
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
    private Coroutine bonusStopCoroutine;

    private int bonusReelIndex = -1;

    // Dayに対応するボーナス対象リールを設定
    public void SetBonusReelByDay(int day)
    {
        switch (day)
        {
            case 1:
                bonusReelIndex = 0;
                break;

            case 2:
                bonusReelIndex = 1;
                break;

            case 3:
                bonusReelIndex = 2;
                break;

            default:
                bonusReelIndex = -1;
                break;
        }

        Debug.Log("Day：" + day +
                  " / ボーナス対象リール：" + bonusReelIndex);
    }

    // 全リール通常連続回転
    public void StartAllReelsContinuous()
    {
        if (reels == null || reels.Length == 0)
            return;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                reel.StartContinuousSpin();
        }

        StartMonitoring();
    }

    // 指定された対象リールをボーナスモードへ変更
    public void BeginCharacterBonus()
    {
        if (bonusReelIndex < 0 || bonusReelIndex >= reels.Length)
        {
            Debug.LogError("ボーナス対象リールが不正です");
            return;
        }

        if (reels[bonusReelIndex] == null)
            return;

        reels[bonusReelIndex].BeginBonusContinuousSpin();

        Debug.Log("ボーナス回転開始：リール " + bonusReelIndex);
    }

    // 全リール通常回転
    public void StartAllReels(float duration)
    {
        if (reels == null || reels.Length == 0)
            return;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                reel.StartSpin(duration);
        }

        StartMonitoring();
    }

    // 全リール停止
    public void StopAllReelsContinuous(bool bonusHit, bool force20)
    {
        if (reels == null || reels.Length == 0)
            return;

        if (bonusStopCoroutine != null)
        {
            StopCoroutine(bonusStopCoroutine);
            bonusStopCoroutine = null;
        }

        for (int i = 0; i < reels.Length; i++)
        {
            if (reels[i] == null)
                continue;

            if (bonusHit && i == bonusReelIndex)
                continue;

            reels[i].RequestStopContinuousSpin(false, false);
        }

        if (bonusHit &&
            bonusReelIndex >= 0 &&
            bonusReelIndex < reels.Length &&
            reels[bonusReelIndex] != null)
        {
            bonusStopCoroutine = StartCoroutine(
                StopBonusReel(bonusReelIndex, force20)
            );
        }

        StartMonitoring();
    }

    // ボーナスリール追加回転後に停止
    private IEnumerator StopBonusReel(int reelIndex, bool force20)
    {
        float extraSpinTime = Random.Range(
            bonusExtraSpinMin,
            bonusExtraSpinMax
        );

        yield return new WaitForSeconds(extraSpinTime);

        if (reels[reelIndex] != null)
        {
            reels[reelIndex].RequestStopContinuousSpin(
                true,
                force20
            );
        }

        bonusStopCoroutine = null;
    }

    // リール監視開始
    private void StartMonitoring()
    {
        isMonitoring = true;
        enabled = true;
    }

    // 全リール停止を監視
    private void Update()
    {
        if (!isMonitoring)
            return;

        foreach (ReelController reel in reels)
        {
            if (reel != null && reel.IsSpinning)
                return;
        }

        // 全リール停止
        UpdateTeamPower();

        isMonitoring = false;
        enabled = false;

        // GameManagerに全リール停止を通知
        if (gameManager != null)
        {
            Debug.Log("全リール停止を検知");

            gameManager.OnAllReelsStopped();
        }
        else
        {
            Debug.LogError("GameManagerが設定されていません");
        }
    }

    // チーム合計パワー更新
    public void UpdateTeamPower()
    {
        int total = 0;

        foreach (ReelController reel in reels)
        {
            if (reel != null)
                total += reel.Power;
        }

        if (teamPowerText != null)
            teamPowerText.text = total.ToString("000");
    }
}
