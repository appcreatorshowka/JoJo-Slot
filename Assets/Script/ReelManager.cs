
using TMPro;
using UnityEngine;

public class ReelManager : MonoBehaviour
{
    [SerializeField] private ReelController[] reels;
    [SerializeField] private TMP_Text teamPowerText;

    private void Awake()
    {
        enabled = false;
    }

    // 全リールを通常回転
    public void StartAllReels(float duration)
    {
        foreach (ReelController reel in reels)
        {
            reel.StartSpin(duration);
        }

        enabled = true;
    }

    // 全リールをボーナス回転
    public void StartBonusAllReels(float duration)
    {
        foreach (ReelController reel in reels)
        {
            reel.StartBonusSpin(duration);
        }

        enabled = true;
    }

    // 全リールを回し、指定したリールだけボーナス回転
    public void StartAllReelsWithCharacterBonus(
        int reelIndex,
        float normalDuration,
        float bonusDuration,
        bool force20)
    {
        if (reelIndex < 0 || reelIndex >= reels.Length)
            return;

        for (int i = 0; i < reels.Length; i++)
        {
            if (i == reelIndex)
            {
                // Giorno（1）が当選した場合は20を指定
                if (force20)
                {
                    reels[i].SetForcedResult(20);
                }

                reels[i].StartBonusSpin(bonusDuration);
            }
            else
            {
                // その他のリールは通常回転
                reels[i].StartSpin(normalDuration);
            }
        }

        enabled = true;
    }

    private void Update()
    {
        foreach (ReelController reel in reels)
        {
            if (reel.IsSpinning)
            {
                return;
            }
        }

        UpdateTeamPower();
        enabled = false;
    }

    // 指定したリールだけボーナス回転
    public void StartCharacterBonus(int reelIndex, float duration, bool force20)
    {
        if (reelIndex < 0 || reelIndex >= reels.Length)
            return;

        if (force20)
        {
            reels[reelIndex].SetForcedResult(20);
        }

        reels[reelIndex].StartBonusSpin(duration);

        enabled = true;
    }

    // チーム合計パワーを更新
    public void UpdateTeamPower()
    {
        int total = 0;

        foreach (ReelController reel in reels)
        {
            total += reel.Power;
        }

        teamPowerText.text = total.ToString("000");
    }
}
