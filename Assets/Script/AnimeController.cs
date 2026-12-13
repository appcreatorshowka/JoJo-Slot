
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

    [Header("抽選確率")]
    [SerializeField, Range(0f, 100f)]
    private float giornoProbability = 50f;

    [SerializeField, Range(0f, 100f)]
    private float giorno1Probability = 50f;

    [Header("演出時間")]
    [SerializeField] private float giornoStartDelay = 1.0f;
    [SerializeField] private float giornoDisplayTime = 2.0f;
    [SerializeField] private float giorno1DisplayTime = 2.0f;

    [Header("通常回転時間")]
    [SerializeField] private float normalSpinMin = 1.2f;
    [SerializeField] private float normalSpinMax = 1.4f;

    [Header("リール設定")]
    [SerializeField] private ReelManager reelManager;

    private bool isPlaying;

    private void Awake()
    {
        ClearAnime();
    }

    public void PlayAnime()
    {
        if (isPlaying)
            return;

        StartCoroutine(CharacterSequence());
    }

    private IEnumerator CharacterSequence()
    {
        isPlaying = true;
        ClearAnime();

        if (dayText == null ||
            !int.TryParse(dayText.text.Trim(), out int day))
        {
            Debug.LogError("Dayの値を読み取れません");
            isPlaying = false;
            yield break;
        }

        Debug.Log("AnimeController開始 Day：" + day);

        // Dayに対応するボーナス対象リールを設定
        reelManager.SetBonusReelByDay(day);

        // Day 1：Giorno
        if (day == 1)
        {
            yield return StartCoroutine(GiornoSequence());
        }
        // Day 2：ブチャラティ
        else if (day == 2)
        {
            Debug.Log("Day 2：ブチャラティ");

            reelManager.StartAllReels(
                Random.Range(normalSpinMin, normalSpinMax)
            );
        }
        // Day 3：アバッキオ
        else if (day == 3)
        {
            Debug.Log("Day 3：アバッキオ");

            reelManager.StartAllReels(
                Random.Range(normalSpinMin, normalSpinMax)
            );
        }
        else
        {
            reelManager.StartAllReels(
                Random.Range(normalSpinMin, normalSpinMax)
            );
        }

        isPlaying = false;
    }

    private IEnumerator GiornoSequence()
    {
        bool giornoHit =
            Random.Range(0f, 100f) < giornoProbability;

        if (!giornoHit)
        {
            Debug.Log("Giorno：ハズレ");

            reelManager.StartAllReels(
                Random.Range(normalSpinMin, normalSpinMax)
            );

            yield break;
        }

        Debug.Log("Giorno：当選");

        // 全リールを通常状態で連続回転
        reelManager.StartAllReelsContinuous();

        yield return new WaitForSeconds(giornoStartDelay);

        // Giorno画像表示
        ShowImage(giornoImage);

        // Giorno画像表示と同時にボーナス回転開始
        reelManager.BeginCharacterBonus();

        yield return new WaitForSeconds(giornoDisplayTime);

        // Giorno(1)抽選
        bool giorno1Hit =
            Random.Range(0f, 100f) < giorno1Probability;

        if (giorno1Hit)
        {
            Debug.Log("Giorno(1)：当選");

            ClearAnime();
            ShowImage(giorno1Image);

            yield return new WaitForSeconds(giorno1DisplayTime);
        }
        else
        {
            Debug.Log("Giorno(1)：ハズレ");
        }

        ClearAnime();

        // 全リール停止
        reelManager.StopAllReelsContinuous(
            true,
            giorno1Hit
        );
    }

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
        target.transform.SetAsLastSibling();

        Debug.Log(target.name + " を表示しました");
    }

    public void ClearAnime()
    {
        if (giornoImage != null)
            giornoImage.gameObject.SetActive(false);

        if (giorno1Image != null)
            giorno1Image.gameObject.SetActive(false);
    }
}
