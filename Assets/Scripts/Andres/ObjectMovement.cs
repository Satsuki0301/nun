using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private GameObject swapPrefab;

    // アクティブなすべてのクローンを保持する静的リスト
    public static List<ObjectMovement> AllClones = new List<ObjectMovement>();

    private void OnEnable()
    {
        AllClones.Add(this);
    }

    private void OnDisable()
    {
        AllClones.Remove(this);
    }

    // 異なるプレハブへと入れ替えるメソッド
    public void SwapType()
    {
        if (swapPrefab != null)
        {
            // 同じ位置と回転で新しいプレハブを生成
            Instantiate(swapPrefab, transform.position, transform.rotation);

            // 自身のオブジェクトを破棄 (OnDisable で AllClones から自動削除されます)
            Destroy(gameObject);
        }
    }

    // 指定された方向に移動を試みるメソッド
    public void TryMove(Vector3 movement)
    {
        Vector3 targetPosition = transform.position + movement;

        // 移動先の位置に他のオブジェクトが存在しない場合のみ移動
        if (!IsPositionOccupied(targetPosition))
        {
            transform.position = targetPosition;

            // コライダーの物理位置を即座に更新する
            Physics2D.SyncTransforms();
        }
    }

    // 指定した座標に他のオブジェクトが存在するか判定するメソッド
    private bool IsPositionOccupied(Vector3 targetPos)
    {
        // 0.8f は stepDistance 1.0f に合わせた判定サイズ
        Collider2D hitCollider = Physics2D.OverlapBox(targetPos, new Vector2(0.8f, 0.8f), 0f, obstacleLayer);

        // 自分以外のコライダーが存在する場合は移動不可
        if (hitCollider != null && hitCollider.gameObject != gameObject)
        {
            return true;
        }

        return false;
    }
}