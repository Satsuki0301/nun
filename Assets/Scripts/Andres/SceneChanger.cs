using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    //シーン名格納用変数
    private string sceneName = "";

    private void Start()
    {
        //現在のシーン名を取得
        sceneName = SceneManager.GetActiveScene().name;
    }

    private void Update()
    {
        //現在のシーンがGameSceneの場合
        if (sceneName == "GameScene")
        {
            //リザルトシーンに移動
            OpenResult();
        }
    }

    //シーン切り替え
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    //プレイ中のゲームを終了して、リザルト表示
    public void OpenResult()
    {
        //現在使用中のキーボードの取得
        var keyboard = Keyboard.current;

        //Tabキーが押されたら
        if (keyboard.tabKey.wasPressedThisFrame)
        {
            SceneManager.LoadSceneAsync("ResultMenu");
        }
    }

    //ゲーム終了
    public void Exit()
    {
        Application.Quit();
        Debug.Log("ゲーム終了するわよ！");
    }
}
