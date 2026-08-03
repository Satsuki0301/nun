using UnityEngine;

/// <summary>
/// 画面上にuかnを生成するスクリプト
/// </summary>
public class ObjectsSpawner : MonoBehaviour
{
    // オブジェクトを呼び出す間隔
    [SerializeField] private float SpawnInterval = 2.0f;

    // 最小の生成間隔
    [SerializeField] private float MinSpawnInterval = 0.5f;

    // 指定個数生成ごとに短縮する時間
    [SerializeField] private float SpeedUpAmount = 0.15f;

    // スピードアップに必要な生成個数
    [SerializeField] private int SpawnsPerSpeedUp = 10;

    // 経過した時間
    private float Timer = 0f;

    // 生成したオブジェクトの総数
    private int SpawnCount = 0;

    // 呼び出すオブジェクト
    [SerializeField] private GameObject[] NunObjects;

    // 生成するオブジェクトを切り替える変数
    private int ChangeObjectNum = 1;

    // 生成する座標の最大値
    private const int PlaceMax = 6;

    // 盤面保持用のスクリプト
    [SerializeField] private BoardManager BoardManagerScript;

    /// <summary>
    /// シーン読み込み時に実行
    /// </summary>
    private void Start()
    {
        // FPSを60で固定する
        Application.targetFrameRate = 60;

        //InstanceのcurrentDifficultyを利用して難易度を変更する処理
        DifficultySet();

        // インスペクターで未設定の場合は自動でシーン内から取得
        if (BoardManagerScript == null)
        {
            BoardManagerScript = FindFirstObjectByType<BoardManager>();
        }
    }

    /// <summary>
    /// Startで指定したフレームレートで実行
    /// </summary>
    private void Update()
    {
        // 経過した時間をカウント
        Timer += Time.deltaTime;

        // 経過した時間がSpawnIntervalを超えたら
        if (Timer >= SpawnInterval)
        {
            // NunObjectsを交互に生成
            GenerateNunObject();

            // 経過した時間を初期化
            Timer = 0f;
        }
    }

    /// <summary>
    /// タイトル画面で押されたボタンの難易度によって、初期値を変更する
    /// </summary>
    private void DifficultySet()
    {
        //何らかの不具合で、Instanceがnullだった場合
        if (DifficultyManager.Instance == null)
        {
            //初期値がNormalになっているため、そのままreturn
            return;
        }

        //選択された難易度
        switch (DifficultyManager.Instance.CurrentDifficulty)
        {
            //Easyの場合
            case Difficulty.Easy:

                //Easy用の設定
                SpawnInterval = 3.0f;
                MinSpawnInterval = 0.6f;
                SpeedUpAmount = 0.2f;
                SpawnsPerSpeedUp = 10;

                break;

            //Normalの場合
            case Difficulty.Normal:

                //Normal用の設定
                SpawnInterval = 2.0f;
                MinSpawnInterval = 0.5f;
                SpeedUpAmount = 0.15f;
                SpawnsPerSpeedUp = 10;

                break;

            //Hardの場合
            case Difficulty.Hard:

                //Hard用の設定
                SpawnInterval = 1.0f;
                MinSpawnInterval = 0.3f;
                SpeedUpAmount = 0.1f;
                SpawnsPerSpeedUp = 10;
                break;
        }
    }

    /// <summary>
    /// NunObjectsの配列を利用して、交互にnとuを生成する
    /// </summary>
    private void GenerateNunObject()
    {
        // NunObjectsの要素数が不足している場合は処理を中断
        if (NunObjects == null || NunObjects.Length < 2)
        {
            Debug.LogWarning("NunObjectsの要素数が足りません。インスペクターでElement 0と1を設定してください。");
            return;
        }

        // ランダム生成した座標を格納
        Vector2 randomPlace = RandomPlaceSet();

        // 10回ループしても配置できる場所が見つからなかったら
        if (randomPlace.x == -1 && randomPlace.y == -1)
        {
            // 何も返さずに終わる
            return;
        }

        // オブジェクトを交互に生成するために1と0を交互に切り替える
        ChangeObjectNum = 1 - ChangeObjectNum;

        // 盤面に座標と、何が配置されているかをセットする
        BoardManagerScript.SetBoard(randomPlace, ChangeObjectNum);

        // GameObjectの生成(0はn、1はuを生成)
        GameObject nunObject = Instantiate(NunObjects[ChangeObjectNum]);

        // 生成したゲームオブジェクトの座標を変更
        nunObject.transform.position = randomPlace;

        // 生成直後の物理位置を同期
        Physics2D.SyncTransforms();

        // 生成数をカウント
        SpawnCount++;

        // 指定した個数が生成されるごとに生成間隔を短縮
        if (SpawnCount % SpawnsPerSpeedUp == 0)
        {
            SpawnInterval = Mathf.Max(MinSpawnInterval, SpawnInterval - SpeedUpAmount);
            Debug.Log("生成スピードアップ！ 現在の間隔: " + SpawnInterval);
        }
    }

    /// <summary>
    /// 座標をランダムに指定する
    /// </summary>
    /// <returns>ランダムに指定された座標</returns>
    private Vector2 RandomPlaceSet()
    {
        // 最新のクローン位置を盤面配列に同期
        BoardManagerScript.UpdateBoardFromClones();

        // 最新の盤面を受け取って配置可能な場所を検索
        int[,] nowBoard = BoardManagerScript.GetBoard();

        // ランダムなマスの座標の宣言(初期値は(-1, -1))
        Vector2 randomPlace = new Vector2(-1, -1);

        // 最大ループ回数の指定
        int maxLoopCount = 25;
        int loopCount = 0;

        // do-while文で、10回連続で失敗するまで回す
        do
        {
            // X座標とY座標をランダムで取得
            int randomX = Random.Range(0, PlaceMax);
            int randomY = Random.Range(0, PlaceMax);

            Vector2 testPosition = new Vector2(randomX, randomY);

            // 物理判定でもその位置にオブジェクトが存在しないか確認
            Collider2D hit = Physics2D.OverlapBox(testPosition, new Vector2(0.8f, 0.8f), 0f);

            // 配列データと物理判定の両方で空いている場合のみ配置
            if (nowBoard[randomX, randomY] == -1 && hit == null)
            {
                // ランダム座標に格納
                randomPlace = testPosition;

                // ループを強制退出
                break;
            }

            // ループ回数をインクリメント
            loopCount++;

        } while (maxLoopCount > loopCount);

        // ランダム座標を返す
        // 10回ループしても見つからなかったら(-1, -1)を返す
        return randomPlace;
    }
}