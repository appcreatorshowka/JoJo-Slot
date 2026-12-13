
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
    [SerializeField] private float stopDuration = 0.2f;

    private float totalDuration;

    private TMP_Text numberText;

    private List<string> numbers = new List<string>();
    private List<string> normalNumbers = new List<string>();

    private float lineHeight;
    private float currentOffset;

    // ★状態管理
    private bool isSpinning;
    private bool isBonusSpin;

    private Coroutine rainbowCoroutine;

    // ★当選数字
    private string targetResult;

    // ★リールの初期位置
    private float initialY;

    private int? forcedResult = null;

    public string Result { get; private set; }


    // ========================================
    // 初期設定
    // ========================================

    private void Start()
    {
        numberText = numberRect.GetComponent<TMP_Text>();

        // ★通常モードは必ず00～10
        normalNumbers.Clear();

        for (int i = 0; i <= 10; i++)
        {
            normalNumbers.Add(i.ToString("00"));
        }

        numbers = new List<string>(normalNumbers);

        // 通常数字を表示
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

        // ★初期位置を保存
        initialY = numberRect.anchoredPosition.y;
        currentOffset = initialY;

        Debug.Log("Line Height: " + lineHeight);
    }


    // ========================================
    // リール位置リセット
    // ========================================

    private void ResetReelPosition()
    {
        currentOffset = initialY;

        Vector2 pos = numberRect.anchoredPosition;
        pos.y = initialY;

        numberRect.anchoredPosition = pos;
    }


    // ========================================
    // 通常スピン
    // ========================================

    public void StartSpin(float duration)
    {
        if (isSpinning) return;

        StopRainbowFrame();

        // 通常モードに切り替え
        isBonusSpin = false;

        // フレームを通常色に戻す
        frameImage.color = Color.white;

        // ★通常数字だけを使用
        numbers = new List<string>(normalNumbers);

        // 通常数字から抽選
        int randomIndex = Random.Range(0, numbers.Count);
        targetResult = numbers[randomIndex];

        Debug.Log("[通常モード] 当選数字：" + targetResult);

        // 数字を表示
        numberText.text = string.Join("\n", numbers);
        numberText.ForceMeshUpdate();

        // ★リール位置を初期位置へ
        ResetReelPosition();

        // 数字色を通常色に戻す
        ResetNumberColors();

        // ★通常スピン時間：1.1～1.3秒
        totalDuration = Random.Range(1.1f, 1.3f);

        StartCoroutine(Spin());
    }


    // ========================================
    // ボーナススピン
    // ========================================

    public void StartBonusSpin(float duration)
    {
        if (isSpinning) return;

        StopRainbowFrame();

        // ボーナスモードに切り替え
        isBonusSpin = true;

        // フレームをいったん白に戻す
        frameImage.color = Color.white;

        // ★ボーナス数字は11～20だけ
        numbers = new List<string>
        {
            "20", "11", "19", "12", "18", "13", "17", "14", "16", "15"
        };

        // ボーナス数字を抽選（強制指定があれば優先）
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

        // ボーナス数字と色を表示
        RefreshBonusNumbers();

        // ★リール位置を初期位置へ
        ResetReelPosition();

        // ★ボーナススピン時間：2.1～2.3秒
        totalDuration = Random.Range(2.1f, 2.3f);

        StartCoroutine(Spin());
    }


    // ========================================
    // ボーナス数字の表示
    // ========================================

    private void RefreshBonusNumbers()
    {
        numberText.text = string.Join("\n", numbers);

        numberText.ForceMeshUpdate();

        ApplyRainbowGradient();
    }


    // ========================================
    // ボーナス数字の色
    // 11～15：赤
    // 16～20：虹色
    // ========================================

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

            // 11～15は赤
            if (value >= 11 && value <= 15)
            {
                for (int j = 0; j < 4; j++)
                {
                    colors[vertexIndex + j] = Color.red;
                }

                continue;
            }

            // 16～20は虹色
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


    // ========================================
    // 通常数字の色に戻す
    // ========================================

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


    // ========================================
    // フレーム虹色アニメーション
    // ========================================

    private IEnumerator RainbowFrame()
    {
        float hue = 0f;

        while (true)
        {
            hue += Time.deltaTime * 0.5f;

            if (hue > 1f)
            {
                hue -= 1f;
            }

            frameImage.color = Color.HSVToRGB(
                hue,
                1f,
                1f
            );

            yield return null;
        }
    }


    // ========================================
    // 虹色フレーム停止
    // ========================================

    private void StopRainbowFrame()
    {
        if (rainbowCoroutine != null)
        {
            StopCoroutine(rainbowCoroutine);
            rainbowCoroutine = null;
        }
    }


    // ========================================
    // 回転処理
    // ========================================

    private IEnumerator Spin()
    {
        isSpinning = true;

        float spinDuration =
            Mathf.Max(0f, totalDuration - stopDuration);

        float timer = 0f;

        while (timer < spinDuration)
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

            timer += Time.deltaTime;

            yield return null;
        }

        yield return StartCoroutine(StopAtNumber());

        // ★重要：
        // ボーナス終了時に数字リストを変更しない。
        // 次の通常スピン開始時に01～10へ切り替える。

        isSpinning = false;
    }


    // ========================================
    // 数字を1行ずつ回転
    // ========================================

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
            numberText.text = string.Join("\n", numbers);

            numberText.ForceMeshUpdate();

            ResetNumberColors();
        }
    }


    // ========================================
    // 停止処理
    // ========================================


    private IEnumerator StopAtNumber()
    {
        // ★追加：当選数字を中央の行へ移動
        int centerIndex = numbers.Count / 2;
        int selectedLine = numbers.IndexOf(targetResult);

        while (selectedLine != centerIndex)
        {
            // 数字を1行分回転
            RotateNumbers();

            // ★重要：リール位置も同時に補正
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

        // ★追加：停止後にボーナス数字の色を再適用
        if (isBonusSpin)
        {
            ApplyRainbowGradient();
        }

        // 当選結果
        Result = targetResult;

        Debug.Log("Result: " + Result);

        int resultValue = int.Parse(Result);

        // フレーム演出
        if (isBonusSpin)
        {
            if (resultValue >= 11 && resultValue <= 15)
            {
                StopRainbowFrame();
                frameImage.color = Color.red;
            }
            else if (resultValue >= 16 && resultValue <= 20)
            {
                StopRainbowFrame();
                rainbowCoroutine = StartCoroutine(RainbowFrame());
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

        // パワー加算
        int currentPower = int.Parse(powerText.text);

        currentPower += resultValue;

        powerText.text = currentPower.ToString();

    }

    public void SetForcedResult(int result)
    {
        forcedResult = result;
    }


    // ========================================
    // 終了処理
    // ========================================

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
        get
        {
            return int.Parse(powerText.text);
        }
    }

}
