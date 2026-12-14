using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private AnimeController animeController;
    [SerializeField] private TMP_Text dayText;

    [Header("背景設定")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite venetiaBackground;
    [SerializeField] private Sprite romeBackground;

    private int day = 1;
    private bool isSpinning = false; // 停止中
    private bool firstSpin = true; // 初回スピン前

    public void OnSlotButton() // スロットボタンが押されたときの処理
    {
        // 回転中は連打を受け付けない
        if (isSpinning) return; // 回転中は処理を中断

        isSpinning = true; // 回転中フラグを立てる

        // 2回目以降はDayを進める
        if (!firstSpin) // 初回のスピンではDayを進めない
        {
            day++;
            dayText.text = day.ToString("0"); // Dayのテキストを更新

            if (day == 8) // Dayが8になったら背景を変更する
            {
                backgroundImage.sprite = venetiaBackground; // 背景をVenetiaに変更
            } 
            else if (day == 9) // Dayが9になったら背景を変更する
            {
                backgroundImage.sprite = romeBackground; // 背景をRomeに変更
            }
        }

        firstSpin = false; // 初回のスピンが終わったので、初回ではない状態にする

        animeController.PlayAnime(); // アニメーション再生を開始
    }

    // 全リール停止後に呼び出す 
    public void OnAllReelsStopped() // 全リール停止後の処理
    {
        Debug.Log("全リール停止通知を受信");

        isSpinning = false; // 回転中フラグを下ろす
    }
}