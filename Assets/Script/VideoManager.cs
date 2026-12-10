
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class VideoManager : MonoBehaviour
{
    public static VideoManager Instance { get; private set; }

    [Serializable]
    public class VideoEntry
    {
        [Tooltip("動画を識別するID")]
        public string id;

        [Tooltip("再生する動画")]
        public VideoClip clip;

        [Range(0f, 100f)]
        [Tooltip("抽選確率（%）。全動画の合計は100以下を推奨")]
        public float probability = 10f;

        [Tooltip("動画終了後に返す番号")]
        public int resultNumber;
    }

    [Header("Video Components")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RawImage videoImage;

    [Header("Video List")]
    [SerializeField] private VideoEntry[] videoEntries;

    [Header("Display Settings")]
    [SerializeField] private bool hideImageOnAwake = true;

    // 再生終了時の通知
    private Action<string, int> onVideoFinished;

    // 再生エラー時の通知
    private Action<string> onVideoError;

    // 現在再生中の動画情報
    private VideoEntry currentEntry;

    // 再生状態
    private bool isPreparing;
    private bool isPlaying;

    public bool IsPlaying => isPreparing || isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (videoPlayer == null || videoImage == null)
        {
            Debug.LogError("VideoManager: VideoPlayerまたはRawImageが未設定です。");
            enabled = false;
            return;
        }

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;

        videoImage.texture = videoPlayer.targetTexture;

        if (hideImageOnAwake)
        {
            videoImage.gameObject.SetActive(false);
        }

        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinishedInternal;
        videoPlayer.errorReceived += OnVideoErrorInternal;
    }

    // ---------------------------------
    // 抽選して動画を再生
    // ---------------------------------

    public bool TryPlayRandom(
        Action<string, int> finishedCallback = null,
        Action<string> errorCallback = null)
    {
        if (IsPlaying)
        {
            Debug.LogWarning("VideoManager: 既に動画を再生中です。");
            return false;
        }

        if (videoEntries == null || videoEntries.Length == 0)
        {
            Debug.LogWarning("VideoManager: 動画が登録されていません。");
            return false;
        }

        float randomValue = UnityEngine.Random.Range(0f, 100f);
        float cumulativeProbability = 0f;

        foreach (VideoEntry entry in videoEntries)
        {
            if (entry == null || entry.clip == null)
                continue;

            cumulativeProbability += Mathf.Max(0f, entry.probability);

            if (randomValue < cumulativeProbability)
            {
                return PlayVideo(
                    entry.id,
                    finishedCallback,
                    errorCallback);
            }
        }

        Debug.Log("VideoManager: 抽選に当選しませんでした。");
        return false;
    }

    // ---------------------------------
    // IDを指定して動画を再生
    // ---------------------------------

    public bool PlayVideo(
        string videoId,
        Action<string, int> finishedCallback = null,
        Action<string> errorCallback = null)
    {
        if (IsPlaying)
        {
            Debug.LogWarning("VideoManager: 既に動画を再生中です。");
            return false;
        }

        VideoEntry entry = Array.Find(
            videoEntries,
            x => x != null && x.id == videoId
        );

        if (entry == null || entry.clip == null)
        {
            Debug.LogError("VideoManager: 指定された動画が見つかりません。ID: " + videoId);
            return false;
        }

        return StartPlayback(entry, finishedCallback, errorCallback);
    }

    // ---------------------------------
    // 動画再生開始
    // ---------------------------------

    private bool StartPlayback(
        VideoEntry entry,
        Action<string, int> finishedCallback,
        Action<string> errorCallback)
    {
        if (videoPlayer == null || videoImage == null)
            return false;

        if (videoPlayer.targetTexture == null)
        {
            Debug.LogError("VideoManager: Target Textureが設定されていません。");
            return false;
        }

        currentEntry = entry;
        onVideoFinished = finishedCallback;
        onVideoError = errorCallback;

        isPreparing = true;
        isPlaying = false;

        videoImage.gameObject.SetActive(true);

        videoPlayer.Stop();
        videoPlayer.clip = entry.clip;

        videoPlayer.Prepare();

        Debug.Log("VideoManager: 動画準備開始 - " + entry.id);

        return true;
    }

    // ---------------------------------
    // 動画準備完了
    // ---------------------------------

    private void OnVideoPrepared(VideoPlayer vp)
    {
        if (!isPreparing)
            return;

        isPreparing = false;
        isPlaying = true;

        Debug.Log("VideoManager: 動画再生開始 - " + currentEntry.id);

        videoPlayer.Play();
    }

    // ---------------------------------
    // 動画再生終了
    // ---------------------------------

    private void OnVideoFinishedInternal(VideoPlayer vp)
    {
        if (!isPlaying)
            return;

        string finishedId = currentEntry.id;
        int resultNumber = currentEntry.resultNumber;

        Debug.Log("VideoManager: 動画再生終了 - " + finishedId);

        FinishPlayback();

        onVideoFinished?.Invoke(finishedId, resultNumber);

        ClearCallbacks();
    }

    // ---------------------------------
    // 動画エラー
    // ---------------------------------

    private void OnVideoErrorInternal(VideoPlayer vp, string message)
    {
        Debug.LogError("VideoManager: 再生エラー - " + message);

        Action<string> callback = onVideoError;

        FinishPlayback();
        ClearCallbacks();

        callback?.Invoke(message);
    }

    // ---------------------------------
    // 再生終了処理
    // ---------------------------------

    private void FinishPlayback()
    {
        isPreparing = false;
        isPlaying = false;

        videoPlayer.Stop();

        videoImage.gameObject.SetActive(false);

        currentEntry = null;
    }

    // ---------------------------------
    // 強制停止
    // ---------------------------------

    public void StopVideo()
    {
        if (!IsPlaying)
            return;

        Debug.Log("VideoManager: 動画を強制停止しました。");

        FinishPlayback();
        ClearCallbacks();
    }

    // ---------------------------------
    // コールバック初期化
    // ---------------------------------

    private void ClearCallbacks()
    {
        onVideoFinished = null;
        onVideoError = null;
    }

    // ---------------------------------
    // 終了処理
    // ---------------------------------

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.loopPointReached -= OnVideoFinishedInternal;
            videoPlayer.errorReceived -= OnVideoErrorInternal;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
