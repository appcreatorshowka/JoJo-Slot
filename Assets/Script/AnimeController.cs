
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AnimeController : MonoBehaviour
{
    [System.Serializable]
    public class DaySetting
    {
        [Header("基本設定")]
        public string characterName;
        [Range(0, 7)] public int targetReelIndex;

        [Header("初回抽選")]
        [Range(0f, 100f)]
        public float hitProbability = 30f;

        public Image hitImage;
        public float hitDelay = 1.0f;
        public float hitDisplayTime = 2.0f;

        [Header("追加演出")]
        public bool useAdditionalAnime = true;

        [Range(0f, 100f)]
        public float additionalProbability = 30f;

        public Image additionalImage;
        public float additionalDisplayTime = 2.0f;

        [Header("Jackpot")]
        [Range(0f, 100f)]
        public float jackpotProbability = 60f;

        public Image jackpotImage;
        public float jackpotDisplayTime = 2.0f;

        [Header("Jackpot時のボーナス対象リール")]
        public int[] jackpotBonusReelIndexes;
    }

    [Header("Day設定")]
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private DaySetting[] daySettings = new DaySetting[8];

    [Header("Reel Manager")]
    [SerializeField] private ReelManager reelManager;

    [Header("通常回転時間")]
    [SerializeField] private float normalSpinMin = 1.1f;
    [SerializeField] private float normalSpinMax = 1.3f;

    [Header("中央拡大演出")]
    [SerializeField] private float expandDuration = 0.5f;

    [Header("右からスライド演出")]
    [SerializeField] private float slideDuration = 0.5f;
    [SerializeField] private float slideDistance = 800f;

    [Header("Y Scale Reveal")]
    [SerializeField] private float revealDuration = 0.7f;

    [Header("振動")]
    [SerializeField] private float additionalShakeDuration = 0.2f;
    [SerializeField] private float jackpotShakeDuration = 0.35f;
    [SerializeField] private float shakeStrength = 15f;

    private bool isPlaying = false;

    public void PlayAnime()
    {
        if (isPlaying)
            return;

        if (dayText == null || reelManager == null)
        {
            Debug.LogError("AnimeController：DayTextまたはReelManagerが設定されていません");
            return;
        }

        if (!int.TryParse(dayText.text, out int day))
        {
            Debug.LogError("Dayの数値を読み取れません");
            return;
        }

        if (day >= 1 && day <= 8)
        {
            if (daySettings == null ||
                daySettings.Length < 8 ||
                daySettings[day - 1] == null)
            {
                Debug.LogError("Day設定が不足しています");
                return;
            }

            StartCoroutine(DaySequence(daySettings[day - 1]));
        }
        else if (day == 9)
        {
            StartCoroutine(Day9Sequence());
        }
        else
        {
            Debug.Log("ゲーム終了：Day " + day);
        }
    }

    private IEnumerator DaySequence(DaySetting setting)
    {
        isPlaying = true;
        ClearAnime();

        // 通常当たりの対象は抽選対象リール1本
        reelManager.SetBonusReels(
            new int[] { setting.targetReelIndex }
        );

        Debug.Log(setting.characterName + " の抽選開始");

        bool initialHit =
            Random.Range(0f, 100f) < setting.hitProbability;

        // 初回ハズレ
        if (!initialHit)
        {
            float duration = Random.Range(
                normalSpinMin,
                normalSpinMax
            );

            reelManager.StartAllReels(duration);

            isPlaying = false;
            yield break;
        }

        // 全リール連続回転
        reelManager.StartAllReelsContinuous();

        yield return new WaitForSeconds(setting.hitDelay);

        yield return StartCoroutine(
            PlayCenterExpand(setting.hitImage)
        );

        yield return new WaitForSeconds(setting.hitDisplayTime);

        // 抽選対象リールをボーナスモードへ
        reelManager.BeginCharacterBonus();

        bool jackpotHit = false;

        // 追加演出抽選
        if (setting.useAdditionalAnime)
        {
            bool additionalHit =
                Random.Range(0f, 100f) <
                setting.additionalProbability;

            if (additionalHit)
            {
                if (setting.additionalImage != null)
                {
                    yield return StartCoroutine(
                        PlaySlideFromRight(setting.additionalImage)
                    );

                    yield return new WaitForSeconds(
                        setting.additionalDisplayTime
                    );

                    HideImage(setting.additionalImage);
                }

                // Jackpot抽選
                jackpotHit =
                    Random.Range(0f, 100f) <
                    setting.jackpotProbability;

                if (jackpotHit)
                {
                    Debug.Log("Jackpot成立");

                    // 通常対象を維持してJackpot対象を追加
                    reelManager.SetJackpotBonusReels(
                        setting.jackpotBonusReelIndexes
                    );

                    // 追加されたリールもボーナスモードへ
                    reelManager.BeginCharacterBonus();

                    yield return StartCoroutine(
                        PlayYScaleReveal(setting.jackpotImage)
                    );

                    yield return new WaitForSeconds(
                        setting.jackpotDisplayTime
                    );
                }
            }
        }

        Debug.Log(
            jackpotHit
                ? "Jackpot成立"
                : "通常当たりで終了"
        );

        reelManager.StopAllReelsContinuous(true);

        ClearAnime();
        isPlaying = false;
    }

    private IEnumerator Day9Sequence()
    {
        isPlaying = true;
        ClearAnime();

        Debug.Log("Day9：ボス戦（仮実装）");

        float duration = Random.Range(
            normalSpinMin,
            normalSpinMax
        );

        reelManager.StartAllReels(duration);

        isPlaying = false;
        yield break;
    }

    private IEnumerator PlayCenterExpand(Image target)
    {
        if (!ShowImage(target))
            yield break;

        RectTransform rect = target.rectTransform;
        Vector3 originalScale = rect.localScale;

        rect.localScale = Vector3.zero;

        yield return rect.DOScale(
            originalScale,
            expandDuration
        ).SetEase(Ease.OutBack).WaitForCompletion();
    }

    private IEnumerator PlaySlideFromRight(Image target)
    {
        if (!ShowImage(target))
            yield break;

        RectTransform rect = target.rectTransform;
        Vector2 originalPosition = rect.anchoredPosition;

        rect.anchoredPosition =
            originalPosition + Vector2.right * slideDistance;

        yield return rect.DOAnchorPos(
            originalPosition,
            slideDuration
        ).SetEase(Ease.OutCubic).WaitForCompletion();

        yield return StartCoroutine(
            PlayShake(rect, additionalShakeDuration)
        );

        rect.anchoredPosition = originalPosition;
    }

    private IEnumerator PlayYScaleReveal(Image target)
    {
        if (target == null)
        {
            Debug.LogError("Jackpot Imageが設定されていません");
            yield break;
        }

        if (!ShowImage(target))
            yield break;

        RectTransform rect = target.rectTransform;
        Vector3 originalScale = rect.localScale;

        rect.localScale = new Vector3(
            originalScale.x,
            0f,
            originalScale.z
        );

        yield return rect.DOScaleY(
            originalScale.y,
            revealDuration
        ).SetEase(Ease.OutCubic).WaitForCompletion();

        yield return StartCoroutine(
            PlayShake(rect, jackpotShakeDuration)
        );

        rect.localScale = originalScale;
    }

    private IEnumerator PlayShake(
        RectTransform target,
        float duration)
    {
        if (target == null)
            yield break;

        Vector2 originalPosition = target.anchoredPosition;

        yield return target.DOShakeAnchorPos(
            duration,
            shakeStrength,
            20,
            90f,
            false,
            true
        ).WaitForCompletion();

        target.anchoredPosition = originalPosition;
    }

    private bool ShowImage(Image target)
    {
        if (target == null)
        {
            Debug.LogWarning("表示するImageが設定されていません");
            return false;
        }

        target.gameObject.SetActive(true);
        target.enabled = true;

        return true;
    }

    private void HideImage(Image target)
    {
        if (target == null)
            return;

        target.gameObject.SetActive(false);
    }

    public void ClearAnime()
    {
        if (daySettings == null)
            return;

        foreach (DaySetting setting in daySettings)
        {
            if (setting == null)
                continue;

            HideImage(setting.hitImage);
            HideImage(setting.additionalImage);
            HideImage(setting.jackpotImage);
        }
    }
}
