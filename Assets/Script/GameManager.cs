using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Reel reel;

    public void OnSlotButton() // スロットボタンが押されたときに呼び出されるメソッド
    {
        reel.StartSpin(2f); // スピンを開始する
    }
}