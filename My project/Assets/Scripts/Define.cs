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
        Grass = 1,
        Fire = 2,
        Water = 3,
        Electric = 4,
        Normal = 5,
        Ice = 6,
        Fighting = 7,
        Poison = 8,
        Ground = 9,
        Flying = 10,
        Psychic = 11,
        Bug = 12,
        Rock = 13,
        Ghost = 14,
        Dragon = 15,
        Dark = 16,
        Steel = 17,
        Fairy = 18
    }
}