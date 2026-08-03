using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// メインメニューとチュートリアル間で切れ目なくBGMを再生し、
/// 初回のみジングルを流してから以降はループ曲のみを再生するスクリプト
/// </summary>
public class MenuBGMController : MonoBehaviour
{
    // シングルトンインスタンス
    public static MenuBGMController Instance { get; private set; }

    // イントロ再生済みフラグ（静的変数のためシーン移動やオブジェクト破棄後も保持される）
    private static bool HasPlayedIntro = false;

    // BGMを継続して再生するシーンの名前
    [SerializeField] private string MainMenuSceneName = "MainMenu";
    [SerializeField] private string TutorialSceneName = "Tutorial";

    // イントロ（ジングル）用のBGM
    [SerializeField] private AudioClip IntroClip;

    // ループ用のBGM
    [SerializeField] private AudioClip LoopClip;

    // イントロ再生用オーディオソース
    [SerializeField] private AudioSource IntroAudioSource;

    // ループ再生用オーディオソース
    [SerializeField] private AudioSource LoopAudioSource;

    /// <summary>
    /// インスタンスの重複チェックと永続化設定
    /// </summary>
    private void Awake()
    {
        // 既に同種のBGMコントローラーが存在する場合は重複生成を防ぐ
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // メインメニューとチュートリアルの間を移動してもオブジェクトを保持する
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// シーン遷移時に自動でチェックする処理
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // メインメニューでもチュートリアルでもないシーン（ゲーム本編など）へ移動した場合
        if (scene.name != MainMenuSceneName && scene.name != TutorialSceneName)
        {
            // メニューBGMを停止して自身を破棄
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// シーン読み込み時に実行
    /// </summary>
    private void Start()
    {
        PlayIntroAndLoopBgm();
    }

    /// <summary>
    /// ジングルまたはループBGMの再生制御を行う
    /// </summary>
    public void PlayIntroAndLoopBgm()
    {
        // LoopClipが設定されていない場合は中断
        if (LoopClip == null)
        {
            Debug.LogWarning("LoopClipがインスペクターで設定されていません。");
            return;
        }

        // メインメニューとチュートリアル間を移動中で、既に再生されている場合は途切れさせないよう復帰
        if ((LoopAudioSource != null && LoopAudioSource.isPlaying) ||
            (IntroAudioSource != null && IntroAudioSource.isPlaying))
        {
            return;
        }

        // 既にジングルを再生済み（ゲームから戻った時など）、またはジングル用Clipが無い場合はループ曲のみを再生
        if (HasPlayedIntro || IntroClip == null)
        {
            PlayLoopOnly();
            return;
        }

        // 初回起動時：ジングルからループへとスケジュール予約再生
        IntroAudioSource.clip = IntroClip;
        IntroAudioSource.loop = false;

        LoopAudioSource.clip = LoopClip;
        LoopAudioSource.loop = true;

        double startTime = AudioSettings.dspTime + 0.1;
        double introDuration = (double)IntroClip.samples / IntroClip.frequency;

        IntroAudioSource.PlayScheduled(startTime);
        LoopAudioSource.PlayScheduled(startTime + introDuration);

        // ジングル再生完了フラグを立てる
        HasPlayedIntro = true;
    }

    /// <summary>
    /// ループBGMのみを再生する
    /// </summary>
    private void PlayLoopOnly()
    {
        LoopAudioSource.clip = LoopClip;
        LoopAudioSource.loop = true;
        LoopAudioSource.Play();
    }
}