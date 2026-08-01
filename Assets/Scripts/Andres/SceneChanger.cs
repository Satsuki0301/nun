using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    //シーン切り替え
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    //ゲーム終了
    public void Exit()
    {
        Application.Quit();
        Debug.Log("ゲーム終了するわよ！");
    }
}
