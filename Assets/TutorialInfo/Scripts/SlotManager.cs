using UnityEngine;

// === スロット管理クラス === //
public class SlotManager : MonoBehaviour
{
    // === Private Value === //
    private int[,] _slot;　　　　// スロットの行列　(二次元配列)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 一元配列では1行のみのデータだが
        // 　　=>　int[] array = int[] (0, 1, 2, 3, 4, );     
        // 二次元配列では行列のデータを持つことができる。
        _slot = new int[,] //　スロットの初期化
        {
            {0, 0, 0, },
            {1, 1 ,1  },
            {2, 2, 2, },
            {3, 3, 3, },
            {4, 4, 4, },
        };
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // === スロットのメインメソット
    // 
    public void PlayingSlot()
    {
        int reelLength = _slot.GetLength(1);

        for(int x = 0; x < reelLength; x++)
        {
            ReelLoop(x);
        }
    }
    
    // === スロットリールのループ処理 === //
    // * 配列の中身を入れ替えてループを再現する
    public void ReelLoop ()
    {
        int length = _slot.GetLength(0);
        int temp = _slot[length - 1, ReelLoop];

        // *
        // ①　 int型のｙを宣言します。
        // ②　(行数　-1)をｙに代入します。
        // ③　(y > 0) --- yが0より大きいならくり返します」
        // ④　 yから1減らしながら繰り返します。
        for (int y = length - 1; y > 0; y--)
        {
            _slot[y. reelIndex] = _slot[y -1. reelIndex]
        }

        _slot[0, reelIndex] = temp;
    }
}
