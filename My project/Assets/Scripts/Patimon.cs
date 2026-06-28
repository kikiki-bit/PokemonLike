using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 戦闘中のパチモンを管理するクラス。
/// </summary>
public sealed class Patimon {
    private readonly PatimonStatusMasterData statusMasterData;
    private readonly List<MoveMasterData> moves = new();
    private readonly int[] currentMovePps;

    /// <summary>
    /// パチモン名。
    /// </summary>
    public string Name => statusMasterData.Name;

    /// <summary>
    /// 最大HP。
    /// </summary>
    public int MaxHp => statusMasterData.Hp;

    /// <summary>
    /// 攻撃力。
    /// </summary>
    public int Attack => statusMasterData.Attack;

    /// <summary>
    /// 防御力。
    /// </summary>
    public int Defense => statusMasterData.Defense;

    /// <summary>
    /// 現在HP。
    /// </summary>
    public int CurrentHp { get; private set; }

    /// <summary>
    /// 技一覧。
    /// </summary>
    public IReadOnlyList<MoveMasterData> Moves => moves;

    /// <summary>
    /// 倒れているか。
    /// </summary>
    public bool IsFainted => CurrentHp <= 0;

    /// <summary>
    /// HP割合。
    /// </summary>
    public float HpPercentage => (float)CurrentHp / MaxHp;

    /// <summary>
    /// 前画像Addressablesアドレス
    /// </summary>
    public string FrontSpriteAddress => statusMasterData.FrontSpriteId;

    /// <summary>
    /// 後画像Addressablesアドレス
    /// </summary>
    public string BackSpriteAddress => statusMasterData.BackSpriteId;

    /// <summary>
    /// パチモンを生成する。
    /// </summary>
    public Patimon(
        PatimonStatusMasterData statusMasterData,
        IReadOnlyList<MoveMasterData> moveMasterDataList) {

        this.statusMasterData = statusMasterData;

        CurrentHp = statusMasterData.Hp;

        foreach (MoveMasterData moveMasterData in moveMasterDataList) {
            moves.Add(moveMasterData);
        }

        currentMovePps = new int[moves.Count];

        for (int i = 0; i < moves.Count; i++) {
            currentMovePps[i] = Define.DefaultMovePp;
        }
    }

    /// <summary>
    /// ダメージを受ける。
    /// </summary>
    public void TakeDamage(int damage) {
        CurrentHp -= damage;

        if (CurrentHp < 0) {
            CurrentHp = 0;
        }
    }

    /// <summary>
    /// 技を使用する。
    /// </summary>
    public void UseMove(int moveIndex) {
        if (moveIndex < 0 || moveIndex >= currentMovePps.Length) {
            Debug.LogWarning($"不正な技Indexが指定されました。Index:{moveIndex}");
            return;
        }

        if (currentMovePps[moveIndex] > 0) {
            currentMovePps[moveIndex]--;
        }
    }

    /// <summary>
    /// 技の残りPPを取得する。
    /// </summary>
    public int GetMovePp(int moveIndex) {
        if (moveIndex < 0 || moveIndex >= currentMovePps.Length) {
            Debug.LogWarning($"不正な技Indexが指定されました。Index:{moveIndex}");
            return 0;
        }

        return currentMovePps[moveIndex];
    }

    /// <summary>
    /// ダメージを計算する。
    /// </summary>
    public static int CalculateDamage(
        Patimon attacker,
        Patimon defender,
        MoveMasterData move) {

        if (attacker == null || defender == null || move == null) {
            Debug.LogError("ダメージ計算に失敗しました。引数にnullが含まれています。");
            return 1;
        }

        float levelFactor = (2f * 50f / 5f + 2f);
        float attackDefenseRatio = (float)attacker.Attack / defender.Defense;
        float baseDamage = (levelFactor * move.Power * attackDefenseRatio / 50f) + 2f;
        float randomFactor = Random.Range(0.85f, 1.0f);

        return Mathf.Max(1, Mathf.FloorToInt(baseDamage * randomFactor));
    }
}