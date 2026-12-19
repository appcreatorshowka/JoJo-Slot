using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum CutInType
{
    None = 0,
    StopAtCenter = 1,
    PassThrough = 2,
    ExpandVertical = 3
}

public enum ShakeTarget
{
    CutInOnly = 0,
    WholeScreen = 1
}

[Serializable]
public class BossImageEffect
{
    [Header("カットイン")]
    public CutInType cutInType = CutInType.None;
    public Sprite cutInSprite;
    public Vector2 cutInSize = new Vector2(900f, 300f);
    public float moveDuration = 0.5f;
    public float holdDuration = 0.7f;

    [Header("振動設定")]
    public bool useShake = false;
    public ShakeTarget shakeTarget = ShakeTarget.WholeScreen;
    public float shakeStrength = 30f;
    public float shakeDuration = 0.3f;
}

public class BossBattleController : MonoBehaviour
{
    [Header("GameManager")]
    [SerializeField] private GameManager gameManager;

    [Header("Boss画像 1～14")]
    [SerializeField] private GameObject[] bossImages = new GameObject[14];

    [Header("エンディング抽選")]
    [SerializeField] private int fixedEnd1Rate = 30;

    [Header("Boss演出設定 1～14")]
    [SerializeField] private BossImageEffect[] bossEffects = new BossImageEffect[14];

    private Canvas rootCanvas;
    private RectTransform canvasRect;
    private RectTransform shakeRoot;

    private readonly List<Image> activeCutInImages = new List<Image>();

    private Vector2 shakeOriginalPosition;
    private bool isBattleRunning;

    private void Awake()
    {
        FindCanvas();
        PrepareShakeRoot();
        HideAllBossImages();
    }

    private void FindCanvas()
    {
        rootCanvas = null;

        if (bossImages == null)
            return;

        foreach (GameObject bossImage in bossImages)
        {
            if (bossImage == null)
                continue;

            rootCanvas = bossImage.GetComponentInParent<Canvas>();

            if (rootCanvas != null)
                break;
        }

        if (rootCanvas == null)
        {
            Debug.LogError("BossBattleController：Boss画像の親Canvasが見つかりません。");
            return;
        }

        canvasRect = rootCanvas.GetComponent<RectTransform>();
    }

    private void PrepareShakeRoot()
    {
        if (rootCanvas == null || canvasRect == null)
            return;

        Transform existing = rootCanvas.transform.Find("BossBattle_ShakeRoot");

        if (existing != null)
        {
            shakeRoot = existing.GetComponent<RectTransform>();
        }
        else
        {
            GameObject rootObject = new GameObject(
                "BossBattle_ShakeRoot",
                typeof(RectTransform)
            );

            shakeRoot = rootObject.GetComponent<RectTransform>();
            shakeRoot.SetParent(rootCanvas.transform, false);
        }

        if (shakeRoot == null)
            return;

        shakeRoot.anchorMin = Vector2.zero;
        shakeRoot.anchorMax = Vector2.one;
        shakeRoot.pivot = new Vector2(0.5f, 0.5f);
        shakeRoot.offsetMin = Vector2.zero;
        shakeRoot.offsetMax = Vector2.zero;
        shakeRoot.localScale = Vector3.one;
        shakeRoot.localRotation = Quaternion.identity;
        shakeRoot.anchoredPosition3D = Vector3.zero;

        List<Transform> children = new List<Transform>();

        for (int i = 0; i < rootCanvas.transform.childCount; i++)
        {
            Transform child = rootCanvas.transform.GetChild(i);

            if (child == shakeRoot)
                continue;

            children.Add(child);
        }

        foreach (Transform child in children)
        {
            child.SetParent(shakeRoot, true);
        }

        shakeRoot.SetAsFirstSibling();
        shakeOriginalPosition = shakeRoot.anchoredPosition;
    }

    public void StartBattle(int teamPower)
    {
        if (isBattleRunning)
        {
            Debug.LogWarning("BossBattleController：すでに戦闘中です。");
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("BossBattleController：GameManagerが設定されていません。");
            return;
        }

        if (bossImages == null || bossImages.Length < 14)
        {
            Debug.LogError("BossBattleController：Boss画像を14個設定してください。");
            return;
        }

        if (bossEffects == null || bossEffects.Length < 14)
        {
            Debug.LogError("BossBattleController：Boss演出設定を14個用意してください。");
            return;
        }

        if (rootCanvas == null || shakeRoot == null)
        {
            FindCanvas();
            PrepareShakeRoot();
        }

        if (rootCanvas == null || shakeRoot == null)
        {
            Debug.LogError("BossBattleController：Canvasを準備できません。");
            return;
        }

        for (int i = 0; i < 14; i++)
        {
            if (bossImages[i] == null)
            {
                Debug.LogError($"BossBattleController：Boss画像 {i + 1} が未設定です。");
                return;
            }

            if (bossEffects[i] == null)
                bossEffects[i] = new BossImageEffect();
        }

        isBattleRunning = true;

        HideAllBossImages();
        ClearCutInImages();
        ResetShake();

        StartCoroutine(BattleSequence(teamPower));
    }

    private IEnumerator BattleSequence(int teamPower)
    {
        Debug.Log($"Boss戦開始。総合パワー：{teamPower}");

        yield return StartCoroutine(ShowBossImages(0, 9));

        if (!isBattleRunning)
            yield break;

        int ending = DrawEnding(teamPower);

        Debug.Log($"Boss戦エンディング抽選結果：{ending}");

        if (ending == 0 || ending == 1)
        {
            yield return StartCoroutine(ShowBossImages(9, 14));
        }

        HideAllBossImages();
        ClearCutInImages();
        ResetShake();

        isBattleRunning = false;

        gameManager.ShowBossEnding(ending);
    }

    private IEnumerator ShowBossImages(int startIndex, int endIndex)
    {
        for (int i = startIndex; i < endIndex; i++)
        {
            if (!isBattleRunning)
                yield break;

            HideAllBossImages();

            GameObject boss = bossImages[i];

            if (boss == null)
                continue;

            boss.SetActive(true);

            BossImageEffect effect = bossEffects[i];

            yield return StartCoroutine(PlayBossEffect(effect));

            boss.SetActive(false);
        }
    }

    private IEnumerator PlayBossEffect(BossImageEffect effect)
    {
        if (effect == null)
            yield break;

        Image cutInImage = null;

        bool hasCutIn =
            effect.cutInType != CutInType.None &&
            effect.cutInSprite != null;

        if (hasCutIn)
        {
            cutInImage = CreateCutInImage(effect);
        }

        if (cutInImage != null)
        {
            if (effect.cutInType == CutInType.ExpandVertical)
            {
                yield return StartCoroutine(
                    PlayCutIn(effect, cutInImage)
                );
            }
            else if (
                effect.useShake &&
                (
                    effect.cutInType == CutInType.StopAtCenter ||
                    effect.cutInType == CutInType.PassThrough
                )
            )
            {
                yield return StartCoroutine(
                    PlayShakeAndCutIn(
                        effect,
                        cutInImage
                    )
                );
            }
            else
            {
                yield return StartCoroutine(
                    PlayCutIn(effect, cutInImage)
                );
            }
        }
        else
        {
            if (effect.useShake)
            {
                yield return StartCoroutine(
                    PlayShake(
                        effect,
                        null,
                        effect.shakeTarget
                    )
                );
            }

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, effect.holdDuration)
            );
        }

        if (cutInImage != null)
            RemoveCutInImage(cutInImage);
    }

    private IEnumerator PlayShakeAndCutIn(
        BossImageEffect effect,
        Image cutInImage
    )
    {
        Coroutine shakeCoroutine = StartCoroutine(
            PlayShake(
                effect,
                cutInImage.rectTransform,
                ShakeTarget.WholeScreen
            )
        );

        yield return StartCoroutine(
            PlayCutIn(effect, cutInImage)
        );

        yield return shakeCoroutine;
    }

    private IEnumerator PlayCutIn(
        BossImageEffect effect,
        Image cutInImage
    )
    {
        if (effect == null || cutInImage == null)
            yield break;

        RectTransform rect = cutInImage.rectTransform;

        float duration = Mathf.Max(0.01f, effect.moveDuration);

        float screenHalfWidth = canvasRect.rect.width * 0.5f;
        float imageHalfWidth = effect.cutInSize.x * 0.5f;

        if (effect.cutInType == CutInType.StopAtCenter)
        {
            Vector2 startPosition = new Vector2(
                screenHalfWidth + imageHalfWidth,
                0f
            );

            rect.anchoredPosition = startPosition;

            yield return MoveCutIn(
                rect,
                startPosition,
                Vector2.zero,
                duration
            );

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, effect.holdDuration)
            );
        }
        else if (effect.cutInType == CutInType.PassThrough)
        {
            Vector2 startPosition = new Vector2(
                screenHalfWidth + imageHalfWidth,
                0f
            );

            Vector2 endPosition = new Vector2(
                -screenHalfWidth - imageHalfWidth,
                0f
            );

            rect.anchoredPosition = startPosition;

            yield return MoveCutIn(
                rect,
                startPosition,
                endPosition,
                duration
            );

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, effect.holdDuration)
            );
        }
        else if (effect.cutInType == CutInType.ExpandVertical)
        {
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = new Vector3(1f, 0f, 1f);

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(elapsed / duration);
                float easedT = 1f - Mathf.Pow(1f - t, 3f);

                rect.localScale = new Vector3(
                    1f,
                    easedT,
                    1f
                );

                yield return null;
            }

            rect.localScale = Vector3.one;

            if (effect.useShake)
            {
                yield return StartCoroutine(
                    PlayShake(
                        effect,
                        rect,
                        ShakeTarget.CutInOnly
                    )
                );
            }

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, effect.holdDuration)
            );
        }
    }

    private IEnumerator MoveCutIn(
        RectTransform rect,
        Vector2 startPosition,
        Vector2 endPosition,
        float duration
    )
    {
        float elapsed = 0f;

        rect.anchoredPosition = startPosition;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            rect.anchoredPosition = Vector2.Lerp(
                startPosition,
                endPosition,
                t
            );

            yield return null;
        }

        rect.anchoredPosition = endPosition;
    }

    private Image CreateCutInImage(BossImageEffect effect)
    {
        if (shakeRoot == null)
            return null;

        GameObject imageObject = new GameObject(
            "BossBattle_CutInImage",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        imageObject.transform.SetParent(shakeRoot, false);

        RectTransform rect =
            imageObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = effect.cutInSize;
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;

        Image image = imageObject.GetComponent<Image>();

        image.sprite = effect.cutInSprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        imageObject.transform.SetAsLastSibling();

        activeCutInImages.Add(image);

        return image;
    }

    private void RemoveCutInImage(Image image)
    {
        if (image == null)
            return;

        activeCutInImages.Remove(image);

        Destroy(image.gameObject);
    }

    private void ClearCutInImages()
    {
        foreach (Image image in activeCutInImages)
        {
            if (image != null)
                Destroy(image.gameObject);
        }

        activeCutInImages.Clear();
    }

    private IEnumerator PlayShake(
        BossImageEffect effect,
        RectTransform cutInRect,
        ShakeTarget target
    )
    {
        if (effect == null)
            yield break;

        RectTransform targetRect;

        if (target == ShakeTarget.CutInOnly)
        {
            targetRect = cutInRect;

            if (targetRect == null)
                yield break;
        }
        else
        {
            targetRect = shakeRoot;

            if (targetRect == null)
                yield break;
        }

        Vector2 originalPosition = targetRect.anchoredPosition;

        float duration = Mathf.Max(0f, effect.shakeDuration);
        float strength = Mathf.Max(0f, effect.shakeStrength);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            Vector2 randomOffset =
                UnityEngine.Random.insideUnitCircle * strength;

            targetRect.anchoredPosition =
                originalPosition + randomOffset;

            yield return null;
        }

        targetRect.anchoredPosition = originalPosition;
    }

    private void ResetShake()
    {
        if (shakeRoot != null)
            shakeRoot.anchoredPosition = shakeOriginalPosition;

        foreach (Image image in activeCutInImages)
        {
            if (image != null)
                image.rectTransform.anchoredPosition = Vector2.zero;
        }
    }

    private void HideAllBossImages()
    {
        if (bossImages == null)
            return;

        foreach (GameObject boss in bossImages)
        {
            if (boss != null)
                boss.SetActive(false);
        }
    }

    private int DrawEnding(int teamPower)
    {
        int endRate;

        if (teamPower >= 400)
            endRate = 60;
        else if (teamPower >= 380)
            endRate = 50;
        else if (teamPower >= 360)
            endRate = 40;
        else if (teamPower >= 340)
            endRate = 30;
        else if (teamPower >= 320)
            endRate = 20;
        else if (teamPower >= 300)
            endRate = 10;
        else
            endRate = 0;

        int end1Rate = Mathf.Clamp(
            fixedEnd1Rate,
            0,
            100 - endRate
        );

        int roll = UnityEngine.Random.Range(0, 100);

        Debug.Log(
            $"Boss抽選：Power={teamPower}, " +
            $"End={endRate}%, " +
            $"End1={end1Rate}%, " +
            $"End2={100 - endRate - end1Rate}%, " +
            $"抽選値={roll}"
        );

        if (roll < endRate)
            return 0;

        if (roll < endRate + end1Rate)
            return 1;

        return 2;
    }

    public void StopBattle()
    {
        StopAllCoroutines();

        isBattleRunning = false;

        HideAllBossImages();
        ClearCutInImages();
        ResetShake();
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        isBattleRunning = false;

        HideAllBossImages();
        ClearCutInImages();
        ResetShake();
    }

    private void OnDestroy()
    {
        ResetShake();
    }
}