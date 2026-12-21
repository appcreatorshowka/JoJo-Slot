using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform numberRect;
    [SerializeField] private TMP_Text powerText;
    [SerializeField] private Image frameImage;

    [Header("Spin Settings")]
    [SerializeField] private float speed = 1200f;
    [SerializeField] private float stopDuration = 1.2f;

    private float totalDuration;
    private TMP_Text numberText;

    private List<string> numbers = new List<string>();
    private List<string> normalNumbers = new List<string>();

    private float lineHeight;
    private float currentOffset;
    private float initialY;

    private bool isSpinning;
    private bool isBonusSpin;
    private bool isContinuousSpin;
    private bool stopRequested;

    private bool requestedBonus;
    private bool requestedForce20;

    private Coroutine rainbowCoroutine;

    private string targetResult;
    private int? forcedResult = null;

    public string Result { get; private set; }

    private void Start()
    {
        numberText = numberRect.GetComponent<TMP_Text>();

        normalNumbers.Clear();

        for (int i = 0; i <= 10; i++)
        {
            normalNumbers.Add(i.ToString("00"));
        }

        numbers = new List<string>(normalNumbers);

        numberText.text = string.Join("\n", numbers);
        numberText.ForceMeshUpdate();

        ResetNumberColors();

        TMP_TextInfo info = numberText.textInfo;

        if (info.lineCount < 2)
        {
            Debug.LogError("数字が2行以上必要です");
            return;
        }

        lineHeight = Mathf.Abs(
            info.lineInfo[0].baseline -
            info.lineInfo[1].baseline
        );

        initialY = numberRect.anchoredPosition.y;
        currentOffset = initialY;

        Debug.Log("Line Height: " + lineHeight);
    }

    private void ResetReelPosition()
    {
        currentOffset = initialY;

        Vector2 pos = numberRect.anchoredPosition;
        pos.y = initialY;

        numberRect.anchoredPosition = pos;
    }

    // 通常スピン
    public void StartSpin(float duration)
    {
        if (isSpinning) return;

        StopRainbowFrame();

        isBonusSpin = false;
        isContinuousSpin = false;

        frameImage.color = Color.white;

        numbers = new List<string>(normalNumbers);

        int randomIndex = Random.Range(0, numbers.Count);
        targetResult = numbers[randomIndex];

        Debug.Log("[通常モード] 当選数字：" + targetResult);

        numberText.text = string.Join("\n", numbers);
        numberText.ForceMeshUpdate();

        ResetReelPosition();
        ResetNumberColors();

        totalDuration = duration;

        StartCoroutine(Spin());
    }

    // ボーナススピン
    public void StartBonusSpin(float duration)
    {
        if (isSpinning) return;

        StopRainbowFrame();

        isBonusSpin = true;
        isContinuousSpin = false;

        frameImage.color = Color.white;
        StartRainbowFrame();

        SetupBonusNumbers();

        if (forcedResult.HasValue)
        {
            targetResult = forcedResult.Value.ToString("00");
            forcedResult = null;
        }
        else
        {
            int randomIndex = Random.Range(0, numbers.Count);
            targetResult = numbers[randomIndex];
        }

        ResetReelPosition();

        totalDuration = duration;

        StartCoroutine(Spin());
    }

    // ボーナス数字設定
    private void SetupBonusNumbers()
    {
        numbers = new List<string>
        {
            "20", "11", "19", "12", "18",
            "13", "17", "14", "16", "15"
        };

        RefreshBonusNumbers();
    }

    // 連続回転開始
    public void StartContinuousSpin()
    {
        if (isSpinning) return;

        StopRainbowFrame();

        isBonusSpin = false;
        isContinuousSpin = true;
        stopRequested = false;

        requestedBonus = false;
        requestedForce20 = false;

        forcedResult = null;

        frameImage.color = Color.white;

        numbers = new List<string>(normalNumbers);

        numberText.text = string.Join("\n", numbers);
        numberText.ForceMeshUpdate();

        ResetReelPosition();
        ResetNumberColors();

        StartCoroutine(SpinContinuously());
    }

    // 連続回転中にボーナスモードへ切り替え
    public void BeginBonusContinuousSpin()
    {
        if (!isSpinning || !isContinuousSpin)
            return;

        if (isBonusSpin)
            return;

        isBonusSpin = true;

        SetupBonusNumbers();

        StartRainbowFrame();

        Debug.Log("[ボーナスモード] 数字とフレームを切り替えました");
    }

    // 連続回転停止指示
    public void RequestStopContinuousSpin(
        bool bonus,
        bool force20)
    {
        if (!isSpinning || !isContinuousSpin)
            return;

        requestedBonus = bonus;
        requestedForce20 = force20;

        stopRequested = true;
    }

    // 連続回転処理
    private IEnumerator SpinContinuously()
    {
        isSpinning = true;

        while (!stopRequested)
        {
            MoveReel();
            yield return null;
        }

        if (requestedBonus)
        {
            isBonusSpin = true;
            StartRainbowFrame();

            SetupBonusNumbers();

            if (requestedForce20)
            {
                targetResult = "20";
            }
            else
            {
                int randomIndex = Random.Range(0, numbers.Count);
                targetResult = numbers[randomIndex];
            }
        }
        else
        {
            isBonusSpin = false;

            numbers = new List<string>(normalNumbers);

            numberText.text = string.Join("\n", numbers);
            numberText.ForceMeshUpdate();

            ResetNumberColors();

            int randomIndex = Random.Range(0, numbers.Count);
            targetResult = numbers[randomIndex];
        }

        yield return StartCoroutine(StopAtNumber());

        isContinuousSpin = false;
        isSpinning = false;
    }

    // 通常の時間指定スピン
    private IEnumerator Spin()
    {
        isSpinning = true;

        float spinDuration =
            Mathf.Max(0f, totalDuration - stopDuration);

        float timer = 0f;

        while (timer < spinDuration)
        {
            MoveReel();

            timer += Time.deltaTime;

            yield return null;
        }

        yield return StartCoroutine(StopAtNumber());

        isSpinning = false;
    }

    // リール移動
    private void MoveReel()
    {
        float move = speed * Time.deltaTime;

        currentOffset -= move;

        Vector2 pos = numberRect.anchoredPosition;
        pos.y = currentOffset;

        numberRect.anchoredPosition = pos;

        while (currentOffset <= -lineHeight)
        {
            RotateNumbers();

            currentOffset += lineHeight;

            pos = numberRect.anchoredPosition;
            pos.y = currentOffset;

            numberRect.anchoredPosition = pos;
        }
    }

    // 数字を1行ずつ回転（通常モード軽量化）
    private void RotateNumbers()
    {
        string first = numbers[0];

        numbers.RemoveAt(0);
        numbers.Add(first);

        if (isBonusSpin)
        {
            RefreshBonusNumbers();
        }
        else
        {
            // 通常モードでは不要なメッシュ・色更新を省略
            numberText.text = string.Join("\n", numbers);
        }
    }

    // ボーナス数字の表示
    private void RefreshBonusNumbers()
    {
        numberText.text = string.Join("\n", numbers);

        numberText.ForceMeshUpdate();

        ApplyRainbowGradient();
    }

    // ボーナス数字の色
    // 11～15：赤
    // 16～20：虹色
    private void ApplyRainbowGradient()
    {
        if (!isBonusSpin) return;

        TMP_TextInfo info = numberText.textInfo;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];

            if (!character.isVisible) continue;

            int line = character.lineNumber;

            if (line < 0 || line >= numbers.Count) continue;

            int value = int.Parse(numbers[line]);

            int materialIndex = character.materialReferenceIndex;
            int vertexIndex = character.vertexIndex;

            Color32[] colors =
                info.meshInfo[materialIndex].colors32;

            if (value >= 11 && value <= 15)
            {
                for (int j = 0; j < 4; j++)
                {
                    colors[vertexIndex + j] = Color.red;
                }

                continue;
            }

            if (value >= 16 && value <= 20)
            {
                TMP_LineInfo lineInfo = info.lineInfo[line];

                Vector3[] vertices =
                    info.meshInfo[materialIndex].vertices;

                float minX = lineInfo.lineExtents.min.x;
                float maxX = lineInfo.lineExtents.max.x;

                for (int j = 0; j < 4; j++)
                {
                    float x = vertices[vertexIndex + j].x;

                    float t = Mathf.InverseLerp(minX, maxX, x);

                    Color rainbow = Color.HSVToRGB(
                        Mathf.Lerp(0f, 0.83f, t),
                        1f,
                        1f
                    );

                    colors[vertexIndex + j] = rainbow;
                }
            }
        }

        numberText.UpdateVertexData(
            TMP_VertexDataUpdateFlags.Colors32
        );
    }

    // 通常数字の色に戻す
    private void ResetNumberColors()
    {
        numberText.ForceMeshUpdate();

        TMP_TextInfo info = numberText.textInfo;

        Color32 baseColor = numberText.color;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];

            if (!character.isVisible) continue;

            int materialIndex = character.materialReferenceIndex;
            int vertexIndex = character.vertexIndex;

            Color32[] colors =
                info.meshInfo[materialIndex].colors32;

            for (int j = 0; j < 4; j++)
            {
                colors[vertexIndex + j] = baseColor;
            }
        }

        numberText.UpdateVertexData(
            TMP_VertexDataUpdateFlags.Colors32
        );
    }

    // フレーム虹色アニメーション
    private IEnumerator RainbowFrame()
    {
        float hue = 0f;

        while (true)
        {
            hue += Time.deltaTime * 0.5f;

            if (hue > 1f)
                hue -= 1f;

            frameImage.color = Color.HSVToRGB(
                hue,
                1f,
                1f
            );

            yield return null;
        }
    }

    private void StartRainbowFrame()
    {
        if (rainbowCoroutine == null)
            rainbowCoroutine = StartCoroutine(RainbowFrame());
    }

    private void StopRainbowFrame()
    {
        if (rainbowCoroutine != null)
        {
            StopCoroutine(rainbowCoroutine);
            rainbowCoroutine = null;
        }
    }

    // 停止処理
    private IEnumerator StopAtNumber()
    {
        int centerIndex = numbers.Count / 2;
        int selectedLine = numbers.IndexOf(targetResult);

        while (selectedLine != centerIndex)
        {
            RotateNumbers();

            currentOffset += lineHeight;

            numberRect.anchoredPosition =
                new Vector2(
                    numberRect.anchoredPosition.x,
                    currentOffset
                );

            selectedLine = numbers.IndexOf(targetResult);
        }

        numberText.ForceMeshUpdate();

        TMP_TextInfo info = numberText.textInfo;

        RectTransform viewport =
            numberRect.parent as RectTransform;

        float viewportCenter = viewport.rect.center.y;

        TMP_LineInfo line = info.lineInfo[selectedLine];

        float lineCenter =
            (line.ascender + line.descender) / 2f;

        float worldCenter = currentOffset + lineCenter;

        float correction = viewportCenter - worldCenter;

        float fromY = currentOffset;
        float targetY = currentOffset + correction;

        float elapsed = 0f;

        while (elapsed < stopDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / stopDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);

            currentOffset = Mathf.Lerp(fromY, targetY, eased);

            numberRect.anchoredPosition =
                new Vector2(
                    numberRect.anchoredPosition.x,
                    currentOffset
                );

            yield return null;
        }

        currentOffset = targetY;

        numberRect.anchoredPosition =
            new Vector2(
                numberRect.anchoredPosition.x,
                currentOffset
            );

        if (isBonusSpin)
        {
            ApplyRainbowGradient();
        }

        Result = targetResult;

        Debug.Log("Result: " + Result);

        int resultValue = int.Parse(Result);

        if (isBonusSpin)
        {
            if (resultValue >= 11 && resultValue <= 15)
            {
                StopRainbowFrame();
                frameImage.color = Color.red;
            }
            else if (resultValue >= 16 && resultValue <= 20)
            {
                StartRainbowFrame();
            }
        }
        else
        {
            StopRainbowFrame();

            if (resultValue <= 3)
                frameImage.color = Color.white;
            else if (resultValue <= 6)
                frameImage.color = Color.green;
            else
                frameImage.color = Color.blue;
        }

        int currentPower = int.Parse(powerText.text);

        currentPower += resultValue;

        powerText.text = currentPower.ToString();
    }

    // Power初期化（新しいゲーム開始時）
    public void ResetPower()
    {
        if (powerText != null)
            powerText.text = "00";

        Result = null;
        targetResult = null;
        forcedResult = null;

        Debug.Log(name + "：Powerを00に初期化しました");
    }

    // 強制結果指定
    public void SetForcedResult(int result)
    {
        forcedResult = result;
    }

    private void OnDestroy()
    {
        StopRainbowFrame();
    }

    public bool IsSpinning
    {
        get { return isSpinning; }
    }

    public int Power
    {
        get { return int.Parse(powerText.text); }
    }
}