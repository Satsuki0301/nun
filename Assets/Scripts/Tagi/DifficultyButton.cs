using UnityEngine;

/// <summary>
/// 押されたボタンによって、難易度を変更するスクリプト
/// </summary>
public class DifficultyButton : MonoBehaviour
{
    /// <summary>
    /// 押されたボタンによって、難易度を変更する
    /// </summary>
    /// <param name="difficulty">0=easy、1=normal、2=hard</param>
    public void SelectedDifficulty(int difficulty)
    {
        //Instanceがもつ、現在の難易度を押されたボタンの設定で更新する
        DifficultyManager.Instance.CurrentDifficulty = (Difficulty)difficulty;

        Debug.Log(DifficultyManager.Instance.CurrentDifficulty);
        Debug.Log("難易度の変更を行いました");
    }
}
