/// <summary>
/// ゲーム全体で使用する定義
/// </summary>
public static class Define {
    /// <summary> 最大パーティ数 </summary>
    public const int MaxPartyCount = 6;

    /// <summary> 最小レベル </summary>
    public const int MinLevel = 1;

    /// <summary> 最大レベル </summary>
    public const int MaxLevel = 100;

    /// <summary> タイプ </summary>
    public enum Type {
        Normal = 1,
        Fire = 2,
        Water = 3,
        Grass = 4,
        Electric = 5
    }

    /// <summary>
    /// 技の初期PP
    /// </summary>
    public const int DefaultMovePp = 10;
}