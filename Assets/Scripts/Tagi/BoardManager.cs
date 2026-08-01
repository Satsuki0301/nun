using UnityEngine;

public class BoardManager : MonoBehaviour
{
    //6~6‚Ì”Õ–Ê‚ğ’è‹`
    private int[,] board = new int[6, 6];

    private void Start()
    {
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                board[i, j] = 0;
            }
        }
    }

    public void SetBoard(Vector2 position)
    {
        Debug.Log(board[1,1]);

        board[((int)position.x), ((int)position.y)] = 0;
    }
}
