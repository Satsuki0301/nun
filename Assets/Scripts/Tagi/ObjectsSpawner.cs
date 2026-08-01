using UnityEngine;

/// <summary>
/// 画面上にuかnを生成するスクリプト
/// </summary>
public class ObjectsSpawner : MonoBehaviour
{
    //オブジェクトを呼び出す間隔
    private float spawnInterval = 5f;

    //経過した時間
    private float timer = 0f;

    //呼び出すオブジェクトの種類数
    private const int objectNum = 2;

    //呼び出すオブジェクト
    [SerializeField] private GameObject[] objects;

    //生成する座標の最大値
    private const int randomMax = 6;

    /// <summary>
    /// ゲームの開始時にロードされる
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
            //ゲームオブジェクトの生成
            //(nかuの二種類からランダムに選択)
            GameObject nunObject = Instantiate(objects[Random.Range(0, objectNum)]);

            //生成したゲームオブジェクトの座標を変更
            nunObject.transform.position = RandomPlaceSet();

            //経過した時間を初期化
            timer = 0f;
        }
    }

    /// <summary>
    /// 座標をランダムに指定する
    /// </summary>
    /// <returns>ランダムに指定された座標</returns>
    private Vector2 RandomPlaceSet()
    {
        //X座標とY座標をランダムで取得
        int randomX = Random.Range(0, randomMax);
        int randomY = Random.Range(0, randomMax);

        //ランダム座標に格納
        Vector2 randomPlace = new(randomX, randomY);

        //ランダム座標を返す
        return randomPlace;
    }
}
