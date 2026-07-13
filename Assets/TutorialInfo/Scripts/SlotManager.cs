using System.Drawing;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

// === スロット管理クラス === //
public class SlotManager : MonoBehaviour
{
    // === スロット管理クラス === //

    public class SlotManager : MonoBehaviour
    {
        // === Inspecyor Parameter
        [Header("* * * Reel Object,")]
        [SerializeField] private Transform[] _reels;
    }

    // === Private Value === //
    private int[,] _slot;　　　　  // スロットの行列　(二次元配列)
    private int _reelStoped;       //停止リール番号 
    private float[] ,,,reelAngles; //リールの角度

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 一元配列では1行のみのデータだが
        // 　　=>　int[] array = int[] (0, 1, 2, 3, 4, );     
        // 二次元配列では行列のデータを持つことができる。
        //　スロットの初期化
        _slot = new int[,] {{0, 0, 0, },   {1, 1 ,1  },{2, 2, 2, },{3, 3, 3, },{4, 4, 4, },

        _reelAngles = new float[ _slot.GetLength(1) ];
    }

    // Update is called once per frame
    void Update()
    {
        PlayingSlot();

        if(Keyboard.current.spaceKey.wasPressedThisFrame
           ll Mouse.current.leftButton.wasPressedThisFrame)
        { // UnityEngine.InputSyatem インターフェイスのボタン押下処理
          // ↓リールのストップ番号を加算
            _reelStoped++;
        }
    }

    // === スロットのメインメソット
    //  2026-07-06 内容にコメントをつけて提出すること
    public void PlayingSlot()
    {
        int reelLength = _slot.GetLength(1);

        for(int x = _reelStoped; x < reelLength; x++)
        {
            ReelLoop(x);
            _reelAngles[x] +=360 / _skot.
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


//
//

private bool GetHitReel(int[.]slot.int row)
{
    bool hit = FakeJsonObject\
}