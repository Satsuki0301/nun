//using UnityEngine;
//using UnityEngine.InputSystem;

//public class BoardManager : MonoBehaviour
//{
//    //6×6の盤面を定義
//    private int[,] board = new int[6, 6];

//    //ゲーム中に獲得したポイント
//    private int points = 0;

//    /// <summary>
//    /// boardの初期化
//    /// </summary>
//    private void Start()
//    {
//        //二重for文でboardの初期化
//        for (int x = 0; x < board.GetLength(0); x++)
//        {
//            for (int y = 0; y < board.GetLength(1); y++)
//            {
//                //nを0、uを1として扱うため、初期値は-1
//                board[x, y] = -1;
//            }
//        }
//    }

//    private void Update()
//    {
//        //Jキーが押されたときにニコちゃんマーク判定を行う
//        if (Keyboard.current.jKey.wasPressedThisFrame)
//        {
//            //左からX座標が0～3の部分を見ていって、その場所が0(n)なら右を確認
//            //0の右が1(u)ならさらに右を確認して、そこが0(n)なら三か所をDestoryしてポイントプラス
//            int maxWidth = 4;

//            //0～5までのY座標を確認する
//            for (int y = 0; y < board.GetLength(1); y++)
//            {
//                //0～3までのX座標を確認する
//                for (int x = 0; x < maxWidth; x++)
//                {
//                    //一つ目の座標を確認して0(n)じゃないならループを進める
//                    if (!(board[x, y] == 0))
//                    {
//                        continue;
//                    }

//                    //その右隣の座標を確認して1(u)じゃないならループを進める
//                    if (!(board[x + 1, y] == 1))
//                    {
//                        continue;
//                    }

//                    //その右隣の座標を確認して0(n)じゃないならループを進める
//                    if (!(board[x + 2, y] == 0))
//                    {
//                        continue;
//                    }

//                    //ここまで到達したらニコちゃんマークができているので、その三か所のオブジェクトを削除
//                    Vector2 leftEyePosition = new(x, y);
//                    Vector2 mouthPosition = new(x + 1, y);
//                    Vector2 rightEyePosition = new(x + 2, y);

//                    DeleteObject(leftEyePosition);
//                    DeleteObject(mouthPosition);
//                    DeleteObject(rightEyePosition);

//                    //また、boardの要素も-1に変更する(初期化)
//                    board[x, y] = -1;
//                    board[x + 1, y] = -1;
//                    board[x + 2, y] = -1;

//                    //ポイントの加算
//                    points++;

//                    Debug.Log("ポイント:" + points);
//                }
//            }
//        }
//    }

//    /// <summary>
//    /// 指定した座標に当たり判定を追加し、衝突したオブジェクトを削除
//    /// </summary>
//    /// <param name="position">指定座標</param>
//    private void DeleteObject(Vector2 position)
//    {
//        //指定座標にあるオブジェクトを取得
//        Collider2D hit = Physics2D.OverlapBox(position, new Vector2(0.8f, 0.8f), 0f);

//        //衝突したオブジェクトを削除
//        Destroy(hit.gameObject);
//    }

//    /// <summary>
//    /// 盤面を更新する
//    /// </summary>
//    /// <param name="position">配置する位置</param>
//    /// <param name="brockType">0=n、1=u</param>
//    public void SetBoard(Vector2 position, int brockType)
//    {
//        //配置できていれば盤面に何が置かれているかを登録
//        board[(int)position.x, (int)position.y] = brockType;
//    }

//    /// <summary>
//    /// 外部に盤面を受け渡す
//    /// </summary>
//    /// <returns>現在の盤面</returns>
//    public int[,] GetBoard()
//    {
//        //変化した盤面を返す
//        return board;
//    }
//}
