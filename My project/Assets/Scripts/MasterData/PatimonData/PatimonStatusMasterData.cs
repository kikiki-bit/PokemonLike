using System;
using UnityEngine;

/// <summary>
/// パチモンステータスマスターデータ。
/// </summary>
[Serializable]
public sealed class PatimonStatusMasterData {
    [SerializeField] int a;
    [SerializeField] string b;
    [SerializeField] Define.Type c;
    [SerializeField] int d;
    [SerializeField] int e;
    [SerializeField] int f;
    [SerializeField] int g;
    [SerializeField] int h;
    [SerializeField] int i;

    /// <summary> ID </summary>
    public int Id => a;

    /// <summary> 名前 </summary>
    public string Name => b;

    /// <summary> タイプ </summary>
    public Define.Type Type => c;

    /// <summary> HP </summary>
    public int Hp => d;

    /// <summary> 攻撃 </summary>
    public int Attack => e;

    /// <summary> 防御 </summary>
    public int Defense => f;

    /// <summary> 素早さ </summary>
    public int Speed => g;

    /// <summary> 前画像 </summary>
    public int FrontSpriteId => h;

    /// <summary> 後画像 </summary>
    public int BackSpriteId => i;
}