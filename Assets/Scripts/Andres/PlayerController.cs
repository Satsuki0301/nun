using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float stepDistance = 1.0f;

    // プレイヤー移動処理
    private void Update()
    {
        // キーボードが存在しない場合は処理を行わない
        if (Keyboard.current == null) return;

        // スペースキーが押された場合はプレハブを入れ替える
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SwapAllClones();
            return;
        }

        bool UDown = Keyboard.current.uKey.isPressed;
        bool NDown = Keyboard.current.nKey.isPressed;

        // UかNのどちらも押されていない場合は制御を受け付けない
        if (!UDown && !NDown) return;

        Vector3 movement = GetMovementInput();

        // 移動キーが押されていない場合は処理をスキップ
        if (movement == Vector3.zero) return;

        movement *= stepDistance;

        ProcessCloneMovement(UDown, NDown, movement);
    }

    // すべてのクローンのプレハブを入れ替えるメソッド
    private void SwapAllClones()
    {
        // ループ中にリストが変更されるため ToList() でコピーしてループ処理を行う
        List<ObjectMovement> cloneSnapshot = ObjectMovement.AllClones.ToList();

        foreach (ObjectMovement clone in cloneSnapshot)
        {
            clone.SwapType();
        }
    }

    // WASDと矢印キーで移動方向を決定するメソッド
    private Vector3 GetMovementInput()
    {
        var k = Keyboard.current;

        bool up = k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame;
        bool down = k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame;
        bool left = k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame;
        bool right = k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame;

        int x = (right ? 1 : 0) - (left ? 1 : 0);
        int y = (up ? 1 : 0) - (down ? 1 : 0);

        return new Vector3(x, y, 0);
    }

    // UキーまたはNキーに応じてタグを指定して移動処理を呼び出すメソッド
    private void ProcessCloneMovement(bool UDown, bool NDown, Vector3 movement)
    {
        // Uキーを押しながらWASDでUオブジェクトを移動
        if (UDown)
        {
            MoveClonesByTag("UObject", movement);
        }
        // Nキーを押しながらWASDでNオブジェクトを移動
        else if (NDown)
        {
            MoveClonesByTag("NObject", movement);
        }
    }

    // 生成されたクローンオブジェクトを検索して移動方向順にソートして移動を指示するメソッド
    private void MoveClonesByTag(string tagName, Vector3 movement)
    {
        // 静的リストから指定タグのオブジェクトを抽出
        IEnumerable<ObjectMovement> targetClones = ObjectMovement.AllClones.Where(clone => clone.CompareTag(tagName));

        // 移動方向に合わせて先頭のオブジェクトから順にソートする
        if (movement.x > 0)
        {
            targetClones = targetClones.OrderByDescending(clone => clone.transform.position.x);
        }
        else if (movement.x < 0)
        {
            targetClones = targetClones.OrderBy(clone => clone.transform.position.x);
        }
        else if (movement.y > 0)
        {
            targetClones = targetClones.OrderByDescending(clone => clone.transform.position.y);
        }
        else if (movement.y < 0)
        {
            targetClones = targetClones.OrderBy(clone => clone.transform.position.y);
        }

        foreach (ObjectMovement clone in targetClones)
        {
            clone.TryMove(movement);
        }
    }
}