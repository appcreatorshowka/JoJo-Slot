
using System.Collections;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform numberRect; // 数字が表示されるRectTransform

    [Header("Spin Settings")]
    [SerializeField] private float speed = 1200f; // スピンの速度
    [SerializeField] private float totalDuration = 1.2f; // スピンの合計時間
    [SerializeField] private float stopDuration = 0.2f; // スピンを止めるための時間

    [SerializeField] private TMP_Text powerText;

    [SerializeField] private Image frameImage;

    private TMP_Text numberText; // TextMeshProのテキストコンポーネント
    private List<string> numbers = new List<string>(); // 数字のリスト

    private float lineHeight; // 1行の高さ
    private float currentOffset; // 現在のオフセット位置
    private bool isSpinning; // スピン中かどうかのフラグ

    public string Result { get; private set; } // スピンの結果として選ばれた数字

    private void Start()
    {
        numberText = numberRect.GetComponent<TMP_Text>(); // TextMeshProのテキストコンポーネントを取得

        string[] originalNumbers = // 数字のリストを改行で分割して取得
            numberText.text.Trim().Split('\n'); // 改行で分割して配列にする

        numbers = new List<string>(originalNumbers); // 数字のリストを初期化

        numberText.text = string.Join("\n", numbers); // 数字のリストを改行で結合してテキストに設定
        numberText.ForceMeshUpdate(); // メッシュを強制的に更新して、テキストの情報を取得

        TMP_TextInfo info = numberText.textInfo; // テキストの情報を取得

        if (info.lineCount < 2) // 2行以上の数字が必要
        {
            Debug.LogError("数字が2行以上必要です"); // エラーメッセージを表示
            return; // 処理を中断
        }

        lineHeight = Mathf.Abs( // 1行の高さを計算
            info.lineInfo[0].baseline - // 1行目のベースライン
            info.lineInfo[1].baseline // 2行目のベースライン
        );

        currentOffset = 0f; // 現在のオフセット位置を初期化

        Debug.Log("Line Height: " + lineHeight); // 1行の高さをデバッグログに表示
    }

    public void StartSpin(float duration) // スピンを開始するメソッド
    {
        if (isSpinning) return; // すでにスピン中の場合は何もしない

        StartCoroutine(Spin()); // スピンのコルーチンを開始
    }

    private IEnumerator Spin() // スピンのコルーチン
    {
        isSpinning = true; // スピン中フラグを立てる

        float spinDuration = // スピンの合計時間を計算
            Mathf.Max(0f, totalDuration - stopDuration); // スピンの合計時間から止める時間を引いた値

        float timer = 0f; // タイマーを初期化

        while (timer < spinDuration) // スピンの合計時間が経過するまでループ
        {
            float move = speed * Time.deltaTime; // 移動量を計算

            currentOffset -= move; // 現在のオフセット位置を更新

            Vector2 pos = numberRect.anchoredPosition; // RectTransformの位置を取得
            pos.y = currentOffset; // RectTransformの位置を更新
            numberRect.anchoredPosition = pos; // RectTransformの位置を設定

            while (currentOffset <= -lineHeight) // 1行分以上移動した場合
            {
                RotateNumbers(); // 数字を回転させる    

                currentOffset += lineHeight; // 現在のオフセット位置を更新

                pos = numberRect.anchoredPosition; // RectTransformの位置を取得
                pos.y = currentOffset; // RectTransformの位置を更新
                numberRect.anchoredPosition = pos; // RectTransformの位置を設定
            }

            timer += Time.deltaTime;  // タイマーを更新
            yield return null; // 次のフレームまで待機
        }

        yield return StartCoroutine(StopAtNumber()); // スピンを止めるコルーチンを開始

        isSpinning = false; // スピン中フラグを下ろす
    }

    private void RotateNumbers() // 数字を回転させるメソッド
    {
        string first = numbers[0]; // 先頭の数字を取得

        numbers.RemoveAt(0); // 先頭の数字をリストから削除
        numbers.Add(first); // 先頭の数字をリストの末尾に追加

        numberText.text = string.Join("\n", numbers); // 数字のリストを改行で結合してテキストに設定
        numberText.ForceMeshUpdate(); // メッシュを強制的に更新して、テキストの情報を取得
    }

    private IEnumerator StopAtNumber() //  スピンを止めるコルーチン  

    {
        numberText.ForceMeshUpdate(); // メッシュを強制的に更新して、テキストの情報を取得

        TMP_TextInfo info = numberText.textInfo; // テキストの情報を取得

        RectTransform viewport = // ビューポートのRectTransformを取得
            numberRect.parent as RectTransform; //  ビューポートのRectTransformを取得

        float viewportCenter = viewport.rect.center.y; // ビューポートの中心位置を取得

        float closestDistance = float.MaxValue; // 最も近い距離を初期化
        float correction = 0f; // 補正値を初期化
        int selectedLine = 0; // 選択された行のインデックスを初期化  

        for (int i = 0; i < info.lineCount; i++) // 各行の情報をループ
        {
            TMP_LineInfo line = info.lineInfo[i]; // 行の情報を取得

            float lineCenter = //   行の中心位置を計算
                (line.ascender + line.descender) / 2f; //   行の上端と下端の平均値を計算

            float worldCenter = // 行の中心位置をワールド座標に変換
                currentOffset + lineCenter; // 現在のオフセット位置を加算

            float distance = //     ビューポートの中心位置と行の中心位置の距離を計算
                Mathf.Abs(worldCenter - viewportCenter); // 絶対値を計算    

            if (distance < closestDistance) // 最も近い距離を更新
            {
                closestDistance = distance; // 最も近い距離を更新
                correction = viewportCenter - worldCenter; // 補正値を更新
                selectedLine = i; //    選択された行のインデックスを更新

                int value = int.Parse(numbers[i]);

                if (value <= 3)
                {
                    frameImage.color = Color.white;
                }
                else if (value <= 6)
                {
                    frameImage.color = Color.green;
                }
                else
                {
                    frameImage.color = Color.blue;
                }
            }
        }

        float fromY = currentOffset; // 現在のオフセット位置を保存
        float targetY = currentOffset + correction; // 補正後のオフセット位置を計算

        float elapsed = 0f; // 経過時間を初期化

        while (elapsed < stopDuration) // スピンを止めるための時間が経過するまでループ    
        {
            elapsed += Time.deltaTime; // 経過時間を更新

            float t = Mathf.Clamp01(elapsed / stopDuration); //     経過時間を0から1の範囲に正規化
            float eased = Mathf.SmoothStep(0f, 1f, t); // イージング関数を使用して補正値を計算

            currentOffset = Mathf.Lerp(fromY, targetY, eased); // 現在のオフセット位置を補正値に基づいて更新

            numberRect.anchoredPosition = // RectTransformの位置を更新
                new Vector2( 
                    numberRect.anchoredPosition.x, // x座標はそのまま
                    currentOffset // y座標は現在のオフセット位置に設定
                );

            yield return null; // 次のフレームまで待機
        }

        currentOffset = targetY; // 現在のオフセット位置を補正後の位置に設定

        numberRect.anchoredPosition = // RectTransformの位置を更新
            new Vector2(
                numberRect.anchoredPosition.x, //   x座標はそのまま
                currentOffset //  y座標は現在のオフセット位置に設定
            );

        if (selectedLine < numbers.Count) // 選択された行のインデックスが数字のリストの範囲内である場合  
        {
            Result = numbers[selectedLine]; // スピンの結果として選ばれた数字を設定

        }

        Debug.Log("Result: " + Result); // スピンの結果をデバッグログに表示

        // スロットで出た数字をパワーに加算する処理
        int resultValue = int.Parse(Result); // スピンの結果を整数に変換
        int currentPower = int.Parse(powerText.text); // 現在のパワーを整数に変換

        currentPower += resultValue; // スピンの結果を現在のパワーに加算

        powerText.text = currentPower.ToString(); // パワーのテキストを更新
    }
}
