using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ReelManager reelManager;
    [SerializeField] private AnimeController animeController;

    [Header("ボーナス設定")]
    [SerializeField, Range(0f, 100f)]
    private float bonusProbability = 10f;

    public void OnSlotButton()
    {
        if (Random.Range(0f, 100f) < bonusProbability)
        {
            animeController.PlayAnime();
            reelManager.StartBonusAllReels();
        }
        else
        {
            reelManager.StartAllReels(2f);
        }

        reelManager.UpdateTeamPower();
    }

}