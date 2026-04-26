using UnityEngine;

[System.Serializable]
public class PatimonData {
    [Header("基本情報")]
    public string patimonName;        // キャラクターの名前
    public Sprite frontSprite;        // 敵側に表示するスプライト（正面）
    public Sprite backSprite;         // 自分側に表示するスプライト（後ろ姿）

    [Header("ステータス")]
    public int maxHP;                 // 最大HP
    public int attack;                // こうげき
    public int defense;               // ぼうぎょ
    public int speed;                 // すばやさ

    [Header("技（最大4つ）")]
    public MoveData[] moves;          // 覚えている技
}

// 技のデータ
[System.Serializable]
public class MoveData {
    public string moveName;           // 技の名前
    public int power;                 // 威力
    public int pp;                    // 使える回数
    public MoveType moveType;         // タイプ
}

public enum MoveType {
    Normal,
    Fire,
    Water,
    Electric,
    Grass
}
