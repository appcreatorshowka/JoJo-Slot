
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
    [SerializeField] private float giornoStartDelay = 1.0f; // Giorno画像表示までの遅延時間
    [SerializeField] private float giornoDisplayTime = 2.0f; // Giorno画像表示時間
    [SerializeField] private float giorno1DisplayTime = 2.0f; // Giorno(1)画像表示時間

    [Header("通常回転時間")]
    [SerializeField] private float normalSpinMin = 1.2f; // 最小回転時間
    [SerializeField] private float normalSpinMax = 1.4f; // 最大回転時間

    [Header("リール設定")]
    [SerializeField] private ReelManager reelManager; // リールマネージャーの参照

    private bool isPlaying;

    private void Awake() // 初期化処理
    {
        ClearAnime(); // 初期化時に画像を非表示にする
    }

    public void PlayAnime() // アニメーション再生を開始するメソッド
    {
        if (isPlaying) // すでに再生中の場合は処理を中断
            return;

        StartCoroutine(CharacterSequence()); // キャラクター演出のシーケンスを開始
    }

    private IEnumerator CharacterSequence() // キャラクター演出のシーケンスを管理するコルーチン
    {
        isPlaying = true; // 再生中フラグを立てる
        ClearAnime(); // 画像を非表示にする

        if (dayText == null || // dayTextが設定されていない場合のエラーハンドリング
            !int.TryParse(dayText.text.Trim(), out int day)) // dayTextのテキストを整数に変換できない場合のエラーハンドリング
        {
            Debug.LogError("Dayの値を読み取れません");
            isPlaying = false; // 再生中フラグを下ろす
            yield break; // コルーチンを終了
        }

        Debug.Log("AnimeController開始 Day：" + day); // デバッグログにDayの値を出力

        reelManager.SetBonusReelByDay(day); // Dayに応じたボーナスリールを設定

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

    private IEnumerator GiornoSequence() // Giorno演出のシーケンスを管理するコルーチン
    {
        bool giornoHit = // Giorno抽選
            Random.Range(0f, 100f) < giornoProbability; // Giorno抽選確率に基づいて当選かどうかを判定

        if (!giornoHit) // Giornoが当選しなかった場合の処理
        {
            Debug.Log("Giorno：ハズレ"); // デバッグログにハズレを出力

            reelManager.StartAllReels( // 全リールを通常状態で回転
                Random.Range(normalSpinMin, normalSpinMax) // ランダムな回転時間を設定
            );

            yield break; // コルーチンを終了
        }

        Debug.Log("Giorno：当選"); // デバッグログに当選を出力

        reelManager.StartAllReelsContinuous(); // 全リールを通常状態で連続回転

        yield return new WaitForSeconds(giornoStartDelay); // Giorno画像表示までの遅延時間を待機

        // Giorno画像表示
        ShowImage(giornoImage);

        // Giorno画像表示と同時にボーナス回転開始
        reelManager.BeginCharacterBonus();

        yield return new WaitForSeconds(giornoDisplayTime); // Giorno画像表示時間を待機

        // Giorno(1)抽選
        bool giorno1Hit = // Giorno(1)抽選
            Random.Range(0f, 100f) < giorno1Probability; // Giorno(1)抽選確率に基づいて当選かどうかを判定

        if (giorno1Hit) // Giorno(1)が当選した場合の処理
        {
            Debug.Log("Giorno(1)：当選"); // デバッグログに当選を出力

            ClearAnime(); // Giorno画像を非表示にする
            ShowImage(giorno1Image); // Giorno(1)画像を表示する

            yield return new WaitForSeconds(giorno1DisplayTime); // Giorno(1)画像表示時間を待機
        }
        else
        {
            Debug.Log("Giorno(1)：ハズレ"); // デバッグログにハズレを出力
        }

        ClearAnime(); // Giorno(1)画像を非表示にする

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
