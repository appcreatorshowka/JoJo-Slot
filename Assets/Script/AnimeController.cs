
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnimeController : MonoBehaviour
{
    [Header("Day設定")]
    [SerializeField] private TMP_Text dayText;

    [Header("Giorno画像")]
    [SerializeField] private Image giornoImage;
    [SerializeField] private Image giorno1Image;

    [Header("演出設定")]
    [SerializeField] private float secondStageDelay = 0.7f;

    [SerializeField, Range(0f, 100f)]
    private float giornoProbability = 50f;

    [SerializeField, Range(0f, 100f)]
    private float giorno1Probability = 50f;

    [Header("リール設定")]
    [SerializeField] private ReelManager reelManager;

    private bool isPlaying;

    private void Awake()
    {
        ClearAnime();
    }

    // GameManagerから呼び出す
    public void PlayAnime()
    {
        if (isPlaying)
            return;

        StartCoroutine(GiornoSequence());
    }

    private IEnumerator GiornoSequence()
    {
        isPlaying = true;

        // 前回の演出画像を消す
        ClearAnime();

        Debug.Log("AnimeController開始");
        Debug.Log("現在のDay：" + dayText.text);

        // Day 01以外は通常回転
        if (dayText.text.Trim() != "01")
        {
            reelManager.StartAllReels(Random.Range(1.1f, 1.3f));
            isPlaying = false;
            yield break;
        }

        // 第1段階：Giorno抽選
        bool giornoHit =
            Random.Range(0f, 100f) < giornoProbability;

        if (!giornoHit)
        {
            Debug.Log("Giorno抽選：ハズレ");

            reelManager.StartAllReels(Random.Range(1.1f, 1.3f));

            isPlaying = false;
            yield break;
        }

        Debug.Log("Giorno当選");

        // Giorno画像を表示
        ShowImage(giornoImage);

        // 第2段階まで待機
        yield return new WaitForSeconds(secondStageDelay);

        // 第2段階：Giorno（1）抽選
        bool giorno1Hit =
            Random.Range(0f, 100f) < giorno1Probability;

        if (giorno1Hit)
        {
            Debug.Log("Giorno（1）当選");

            // GiornoからGiorno（1）へ差し替え
            giornoImage.gameObject.SetActive(false);
            ShowImage(giorno1Image);
        }
        else
        {
            Debug.Log("Giorno（1）ハズレ");
        }

        // 全リール回転、Giornoだけボーナス回転
        reelManager.StartAllReelsWithCharacterBonus(
            0,
            Random.Range(1.1f, 1.3f),
            Random.Range(2.1f, 2.3f),
            giorno1Hit
        );

        isPlaying = false;
    }

    // 画像を確実に表示
    private void ShowImage(Image target)
    {
        if (target == null)
        {
            Debug.LogError("画像がInspectorに設定されていません");
            return;
        }

        target.gameObject.SetActive(true);
        target.enabled = true;
        target.color = Color.white;

        // 同じ親の中で最前面にする
        target.transform.SetAsLastSibling();

        Debug.Log(target.name + " を表示しました");
    }

    // 演出画像を消す
    public void ClearAnime()
    {
        if (giornoImage != null)
            giornoImage.gameObject.SetActive(false);

        if (giorno1Image != null)
            giorno1Image.gameObject.SetActive(false);
    }
}

