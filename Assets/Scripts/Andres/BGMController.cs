using UnityEngine;

/// <summary>
/// イントロ再生後にメインBGMを自動でループ再生するスクリプト
/// </summary>
public class BGMController : MonoBehaviour
{
    // イントロ用のBGM
    [SerializeField] private AudioClip IntroClip;

    // ループ用のBGM
    [SerializeField] private AudioClip LoopClip;

    // イントロ再生用オーディオソース
    [SerializeField] private AudioSource IntroAudioSource;

    // ループ再生用オーディオソース
    [SerializeField] private AudioSource LoopAudioSource;

    /// <summary>
    /// シーン読み込み時に実行
    /// </summary>
    private void Start()
    {
        PlayIntroAndLoopBgm();
    }

    /// <summary>
    /// イントロとループBGMの再生をスケジュール予約する
    /// </summary>
    private void PlayIntroAndLoopBgm()
    {
        // AudioClipが設定されていない場合は中断
        if (IntroClip == null || LoopClip == null)
        {
            Debug.LogWarning("BGMのAudioClipが設定されていません。インスペクターを確認してください。");
            return;
        }

        // オーディオソースの設定
        IntroAudioSource.clip = IntroClip;
        IntroAudioSource.loop = false;

        LoopAudioSource.clip = LoopClip;
        LoopAudioSource.loop = true;

        // 再生開始基準時間を取得（0.1秒のバッファを設定）
        double startTime = AudioSettings.dspTime + 0.1;

        // イントロ曲の長さをサンプル数から精密に計算
        double introDuration = (double)IntroClip.samples / IntroClip.frequency;

        // イントロ開始と、イントロ終了直後のループ開始を予約
        IntroAudioSource.PlayScheduled(startTime);
        LoopAudioSource.PlayScheduled(startTime + introDuration);
    }
}