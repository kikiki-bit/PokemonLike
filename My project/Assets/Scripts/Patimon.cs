using UnityEngine;

// 戦闘中のパチモンを管理するクラス
public class Patimon {
    public PatimonData Status { get; private set; }

    // 現在のHP
    public int CurrentHP { get; set; }

    // 技の残りPP
    private int[] currentPPs;

    // パチモンが倒れているか確認する
    public bool IsFainted => CurrentHP <= 0;

    // HPの割合
    public float HPPercentage => (float)CurrentHP / Status.maxHP;

    // パチモンを初期化
    public Patimon(PatimonData patimonData) {
        Status = patimonData;
        CurrentHP = patimonData.maxHP;

        // 技のPPを初期化
        currentPPs = new int[patimonData.moves.Length];
        for (int i = 0; i < patimonData.moves.Length; i++) {
            currentPPs[i] = patimonData.moves[i].pp;
        }
    }

    // ダメージ処理
    public void TakeDamage(int damage) {
        CurrentHP -= damage;
        if (CurrentHP < 0) {
            CurrentHP = 0;
        }
    }

    // 技を使ったときにPPを1減らす
    public void UseMove(int moveIndex) {
        if (moveIndex >= 0 && moveIndex < currentPPs.Length) {
            if (currentPPs[moveIndex] > 0)
                currentPPs[moveIndex]--;
        }
    }

    // 技の残りPPを取得する
    public int GetMovePP(int moveIndex) {
        if (moveIndex >= 0 && moveIndex < currentPPs.Length) {
            return currentPPs[moveIndex];
        }
        return 0;
    }

    // ダメージ計算
    public static int CalculateDamage(Patimon attacker, Patimon defender, MoveData move) {
        // 基本的なダメージ計算式
        float levelFactor = (2f * 50f / 5f + 2f);  // レベル50固定
        float attackDefenseRatio = (float)attacker.Status.attack / defender.Status.defense;
        float baseDamage = (levelFactor * move.power * attackDefenseRatio / 50f) + 2f;

        // ランダム変動（85%?100%のどこか、パチモンと同じ）
        float randomFactor = Random.Range(0.85f, 1.0f);

        return Mathf.Max(1, Mathf.FloorToInt(baseDamage * randomFactor));
    }
}
