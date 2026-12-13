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

    public void StartAllReels(float duration)
    {
        foreach (ReelController reel in reels)
        {
            reel.StartSpin(duration);
        }

        enabled = true;
    }

    public void StartBonusAllReels(float duration)
    {
        foreach (ReelController reel in reels)
        {
            reel.StartBonusSpin(duration);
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