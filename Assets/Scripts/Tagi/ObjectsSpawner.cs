using UnityEngine;

/// <summary>
/// 画面上にuかnを生成するスクリプト
/// </summary>
public class ObjectsSpawner : MonoBehaviour
{
    //オブジェクトを呼び出す間隔
    [SerializeField] private float spawnInterval;

    //経過した時間
    private float timer = 0f;

    //呼び出すオブジェクト
    [SerializeField] private GameObject[] nunObjects;

    //生成するオブジェクトを切り替える変数
    private int changeObjectNum = 1;

    //生成する座標の最大値
    private const int placeMax = 6;
    
    //盤面保持用のスクリプト
    [SerializeField] private BoardManager boardManager;

    /// <summary>
    /// シーン読み込み時に実行
    /// </summary>
    private void Start()
    {
        //FPSを60で固定する
        Application.targetFrameRate = 60;
    }

    /// <summary>
    /// Startで指定したフレームレートで実行
    /// </summary>
    private void Update()
    {
        //経過した時間をカウント
        timer += Time.deltaTime;

        //経過した時間がspawnIntervalを超えたら
        if (timer >= spawnInterval)
        {
            //nunObjectsを交互に生成
            GenerateNunObject();

            //経過した時間を初期化
            timer = 0f;
        }
    }

    /// <summary>
    /// nunObjectsの配列を利用して、交互にnとuを生成する
    /// </summary>
    private void GenerateNunObject()
    {
        //ランダム生成した座標を格納
        Vector2 randomPlace = RandomPlaceSet();

        //10回ループしても配置できる場所が見つからなかったら
        if (randomPlace.x == -1 && randomPlace.y == -1)
        {
            //何も返さずに終わる
            return;
        }

        //オブジェクトを交互に生成するために1と0を交互に切り替える
        changeObjectNum = 1 - changeObjectNum;

        //盤面に座標と、何が配置されているかをセットする
        boardManager.SetBoard(randomPlace, changeObjectNum);

        //GameObjectの生成(0はn、1はuを生成)
        GameObject nunObject = Instantiate(nunObjects[changeObjectNum]);

        //生成したゲームオブジェクトの座標を変更
        nunObject.transform.position = randomPlace;
    }

    /// <summary>
    /// 座標をランダムに指定する
    /// </summary>
    /// <returns>ランダムに指定された座標</returns>
    private Vector2 RandomPlaceSet()
    {
        //最新の盤面を受け取って配置可能な場所を検索
        int[,] nowBoard = boardManager.GetBoard();

        //ランダムなマスの座標の宣言(初期値は(-1, -1))
        Vector2 randomPlace = new Vector2(-1, -1);

        //最大ループ回数の指定
        int maxLoopCount = 10;
        int loopCount = 0;

        //do-while文で、10回連続で失敗するまで回す
        do
        {
            //X座標とY座標をランダムで取得
            int randomX = Random.Range(0, placeMax);
            int randomY = Random.Range(0, placeMax);

            //配置可能な場所が選択された場合
            if (nowBoard[randomX, randomY] == -1)
            {
                //ランダム座標に格納
                randomPlace = new(randomX, randomY);

                //ループを強制退出
                break;
            }

            //ループ回数をインクリメント
            loopCount++;

        } while (maxLoopCount > loopCount);

        //ランダム座標を返す
        //10回ループしても見つからなかったら(-1, -1)を返す
        return randomPlace;
    }
}
