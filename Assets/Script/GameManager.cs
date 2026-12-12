
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ReelManager reel;
    [SerializeField] private AnimeManager animeManager;

    [Header("ボーナス設定")]
    [SerializeField, Range(0f, 100f)]
    private float bonusProbability = 10f;

    public void OnSlotButton()
    {
        // ボーナス抽選
        if (Random.Range(0f, 100f) < bonusProbability)
        {
            animeManager.PlayAnime();
            reel.StartBonusSpin();
        }
        else
        {
            reel.StartSpin(2f);
        }
    }
}
