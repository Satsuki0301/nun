using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 外部から使用をするため、クラス外に列挙
/// </summary>
public enum Difficulty
{
    Easy,
    Normal,
    Hard
}

/// <summary>
/// ゲームの難易度を変更するスクリプト
/// </summary>
public class DifficultyManager : MonoBehaviour
{
    //全体で一つの難易度を共有する
    public static DifficultyManager Instance;

    //難易度は初期値Normal
    public Difficulty CurrentDifficulty = Difficulty.Normal;

    //一番最初に実行される
    private void Awake()
    {
        //Instanceが存在しないなら
        if (Instance == null)
        {
            //Instanceはこのスクリプト自身を登録する
            Instance = this;

            //ゲーム全体で共有するために保持
            DontDestroyOnLoad(Instance);
        }
        //Instanceが存在しているなら(すでに生成していたら)
        else
        {
            //このゲームオブジェクトを削除(重複を排除するため)
            Destroy(gameObject);
        }

    }
}
