using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 外部からの使用を容易にするため、クラス外に列挙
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


}
