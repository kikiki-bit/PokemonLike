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
    /// パチモン名
    /// </summary>
    public string Name => statusMasterData.Name;

    /// <summary>
    /// タイプ
    /// </summary>
    public Define.Type Type => statusMasterData.Type;

    /// <summary>
    /// 最大HP
    /// </summary>
    public int MaxHp => statusMasterData.Hp;

    /// <summary>
    /// 攻撃力
    /// </summary>
    public int Attack => statusMasterData.Attack;

    /// <summary>
    /// 防御力
    /// </summary>
    public int Defense => statusMasterData.Defense;

    /// <summary>
    /// 素早さ
    /// </summary>
    public int Speed => statusMasterData.Speed;

    /// <summary>
    /// 現在HP
    /// </summary>
    public int CurrentHp { get; private set; }

    /// <summary>
    /// 技一覧
    /// </summary>
    public IReadOnlyList<MoveMasterData> Moves => moves;

    /// <summary>
    /// 倒れているか
    /// </summary>
    public bool IsFainted => CurrentHp <= 0;

    /// <summary>
    /// HP割合
    /// </summary>
    public float HpPercentage => MaxHp > 0 ? (float)CurrentHp / MaxHp : 0f;

    /// <summary>
    /// 前画像Addressablesアドレス
    /// </summary>
    public string FrontSpriteAddress => statusMasterData.FrontSpriteId;

    /// <summary>
    /// 後画像Addressablesアドレス
    /// </summary>
    public string BackSpriteAddress => statusMasterData.BackSpriteId;

    /// <summary>
    /// パチモンを生成する
    /// </summary>
    public Patimon(PatimonStatusMasterData statusMasterData, IReadOnlyList<MoveMasterData> moveMasterDataList) {
        if (statusMasterData == null) {
            throw new System.ArgumentNullException(
                nameof(statusMasterData),
                "ステータスマスターデータがnullです。");
        }

        if (moveMasterDataList == null) {
            throw new System.ArgumentNullException(
                nameof(moveMasterDataList),
                "技一覧がnullです。");
        }

        this.statusMasterData = statusMasterData;

        CurrentHp = statusMasterData.Hp;

        foreach (MoveMasterData moveMasterData in moveMasterDataList) {
            if (moveMasterData == null) {
                Debug.LogWarning("技一覧にnullが含まれているため除外しました。");
                continue;
            }

            moves.Add(moveMasterData);
        }

        currentMovePps = new int[moves.Count];

        for (int i = 0; i < moves.Count; i++) {
            currentMovePps[i] = moves[i].MaxPp;
        }
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    public void TakeDamage(int damage) {
        if (damage < 0) {
            Debug.LogWarning(
                $"ダメージが不正です。Damage:{damage}");
            return;
        }

        CurrentHp = Mathf.Max(0, CurrentHp - damage);
    }

    /// <summary>
    /// 技のPPを1消費する
    /// </summary>
    public bool TryUseMove(int moveIndex) {
        if (moveIndex < 0 ||
            moveIndex >= currentMovePps.Length) {
            Debug.LogWarning(
                $"技の使用に失敗しました。技Indexが不正です。Index:{moveIndex}");
            return false;
        }

        if (currentMovePps[moveIndex] <= 0) {
            Debug.LogWarning(
                $"技の使用に失敗しました。PPが残っていません。Index:{moveIndex}");
            return false;
        }

        currentMovePps[moveIndex]--;

        return true;
    }

    /// <summary>
    /// 技の残りPPを取得する
    /// </summary>
    public int GetMovePp(int moveIndex) {
        if (moveIndex < 0 || moveIndex >= currentMovePps.Length) {
            Debug.LogWarning($"不正な技Indexが指定されました。Index:{moveIndex}");
            return 0;
        }

        return currentMovePps[moveIndex];
    }

    /// <summary>
    /// ダメージを計算する
    /// </summary>
    public static int CalculateDamage(
        Patimon attacker,
        Patimon defender,
        MoveMasterData move,
        out float typeMultiplier,
        out float stabMultiplier) {

        typeMultiplier = 1f;
        stabMultiplier = 1f;

        if (attacker == null || defender == null || move == null) {
            Debug.LogError("ダメージ計算に失敗しました。引数にnullが含まれています。");
            return 1;
        }

        if (defender.Defense <= 0) {
            Debug.LogError($"防御力が不正です。Defense:{defender.Defense}");
            return 1;
        }

        typeMultiplier = TypeEffectiveness.GetMultiplier(move.Type, defender.Type);

        if (attacker.Type == move.Type) {
            stabMultiplier = 1.5f;
        }

        float levelFactor = 2f * 50f / 5f + 2f;
        float attackDefenseRatio = (float)attacker.Attack / defender.Defense;
        float baseDamage = levelFactor * move.Power * attackDefenseRatio / 50f + 2f;
        float randomFactor = Random.Range(0.85f, 1.0f);
        float finalDamage = baseDamage * randomFactor * stabMultiplier * typeMultiplier;

        if (typeMultiplier <= 0f) {
            return 0;
        }

        return Mathf.Max(1, Mathf.FloorToInt(finalDamage));
    }
}