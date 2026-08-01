using UnityEngine;

/// <summary>
/// 画面上にuかnを生成するスクリプト
/// </summary>
public class ObjectsSpawner : MonoBehaviour
{
    //オブジェクトを呼び出す間隔
    private const float spawnInterval = 5f;

    //経過した時間
    private float timer = 0f;

    //呼び出すオブジェクト
    [SerializeField] private GameObject[] nunObjects;

    //生成するオブジェクトを切り替える変数
    private int changeObjectNum = 1;

    //生成する座標の最大値
    private const int placeMax = 6;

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
        //オブジェクトを交互に生成するために1と0を交互に切り替える
        changeObjectNum = 1 - changeObjectNum;

        //GameObjectの生成(0はn、1はuを生成)
        GameObject nunObject = Instantiate(nunObjects[changeObjectNum]);

        //生成したゲームオブジェクトの座標を変更
        nunObject.transform.position = RandomPlaceSet();
    }

    /// <summary>
    /// 座標をランダムに指定する
    /// </summary>
    /// <returns>ランダムに指定された座標</returns>
    private Vector2 RandomPlaceSet()
    {
        //X座標とY座標をランダムで取得
        int randomX = Random.Range(0, placeMax);
        int randomY = Random.Range(0, placeMax);

        //ランダム座標に格納
        Vector2 randomPlace = new(randomX, randomY);

        //ランダム座標を返す
        return randomPlace;
    }
}
