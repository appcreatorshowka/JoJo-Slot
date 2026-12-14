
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

    // ボーナス対象リール
    private int[] bonusReelIndexes = new int[0];

    // ボーナス対象リールを設定
    public void SetBonusReels(int[] indexes)
    {
        bonusReelIndexes = indexes ?? new int[0];

        Debug.Log("ボーナス対象リール：" +
                  string.Join(", ", bonusReelIndexes));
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

    // 指定されたリールをボーナスモードへ変更
    public void BeginCharacterBonus()
    {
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

            Debug.Log("ボーナス回転開始：リール " + index);
        }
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

            // ボーナス対象リールは後から停止
            if (bonusHit &&
                System.Array.IndexOf(bonusReelIndexes, i) >= 0)
                continue;

            reels[i].RequestStopContinuousSpin(false, false);
        }

        if (bonusHit && bonusReelIndexes.Length > 0)
        {
            bonusStopCoroutine = StartCoroutine(
                StopBonusReels(force20)
            );
        }

        StartMonitoring();
    }

    // ボーナスリールを追加回転後に停止
    private IEnumerator StopBonusReels(bool force20)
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
                    force20
                );
            }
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
