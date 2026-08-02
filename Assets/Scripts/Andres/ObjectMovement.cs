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

            // 自身のオブジェクトを破棄
            Destroy(gameObject);
        }
    }

    // 指定された方向に移動を試みるメソッド
    public void TryMove(Vector3 movement)
    {
        Vector3 targetPosition = transform.position + movement;

        // グリッド範囲外への移動を防ぐ
        if (!IsWithinGridBounds(targetPosition)) return;

        // 移動先の位置に他のオブジェクトが存在しない場合のみ移動
        if (!IsPositionOccupied(targetPosition))
        {
            transform.position = targetPosition;

            // コライダーの物理位置を即座に更新する
            Physics2D.SyncTransforms();
        }
    }

    // 移動先が6x6の盤面内におさまっているか判定するメソッド
    private bool IsWithinGridBounds(Vector3 targetPos)
    {
        // 浮動小数点誤差を防ぐために四捨五入して整数インデックスで判定
        int x = Mathf.RoundToInt(targetPos.x);
        int y = Mathf.RoundToInt(targetPos.y);

        return x >= 0 && x <= 5 && y >= 0 && y <= 5;
    }

    // 指定した座標に他のオブジェクトが存在するか判定するメソッド
    private bool IsPositionOccupied(Vector3 targetPos)
    {
        Collider2D hitCollider = Physics2D.OverlapBox(targetPos, new Vector2(0.8f, 0.8f), 0f, obstacleLayer);

        // 自分以外のコライダーが存在する場合は移動不可
        if (hitCollider != null && hitCollider.gameObject != gameObject)
        {
            return true;
        }

        return false;
    }
}