
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ReelController reel;
    [SerializeField] private AnimeController animeController;

    [Header("ボーナス設定")]
    [SerializeField, Range(0f, 100f)]
    private float bonusProbability = 10f;

    public void OnSlotButton()
    {
        // ボーナス抽選
        if (Random.Range(0f, 100f) < bonusProbability)
        {
            animeController.PlayAnime();
            reel.StartBonusSpin();
        }
        else
        {
            reel.StartSpin(2f);
        }
    }
}
