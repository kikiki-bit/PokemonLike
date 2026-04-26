using System.Collections;
using UnityEngine;

public class BattleSystem : MonoBehaviour {
    [Header("キャラクターのデータ")]
    [SerializeField] private PatimonData playerPatimonData;   // 自分のキャラクター
    [SerializeField] private PatimonData enemyPatimonData;    // 敵のキャラクター

    [Header("BattleUI")]
    [SerializeField] private BattleUI battleUI;               // UIスクリプト

    // 戦闘中の状態
    private enum BattleState {
        Start,          // 戦闘開始
        PlayerTurn,     // プレイヤーのターン
        EnemyTurn,      // 敵のターン
        Won,            // 勝利
        Lost            // 敗北
    }

    // 現在の状態
    private BattleState state;

    private Patimon playerPatimon;
    private Patimon enemyPatimon;

    // ゲーム開始時に戦闘を初期化
    private void Start() {
        StartCoroutine(SetupBattle());
    }

    // 戦闘の初期設定（コルーチンで順番に処理します）
    private IEnumerator SetupBattle() {
        state = BattleState.Start;

        playerPatimon = new Patimon(playerPatimonData);
        enemyPatimon = new Patimon(enemyPatimonData);

        // UIを初期化
        battleUI.Setup(playerPatimon, enemyPatimon);

        // 戦闘開始メッセージ
        yield return battleUI.ShowMessage($"野生の{enemyPatimon.Status.patimonName}が\nとびだしてきた！");
        yield return new WaitForSeconds(1f);
        yield return battleUI.ShowMessage($"ゆけ！{playerPatimon.Status.patimonName}！");
        yield return new WaitForSeconds(1f);

        PlayerTurn();
    }

    // プレイヤーのターン
    private void PlayerTurn() {
        state = BattleState.PlayerTurn;
        battleUI.ShowMessage("どうする？");
        battleUI.ShowMoveButtons(playerPatimon, OnMoveSelected);
    }

    private void OnMoveSelected(int moveIndex) {
        // プレイヤーのターンでなければ無効
        if (state != BattleState.PlayerTurn) {
            return;
        }

        battleUI.HideMoveButtons();
        StartCoroutine(PlayerAttack(moveIndex));
    }

    // プレイヤーの攻撃処理
    private IEnumerator PlayerAttack(int moveIndex) {
        MoveData move = playerPatimon.Status.moves[moveIndex];
        playerPatimon.UseMove(moveIndex);

        // 攻撃メッセージ
        yield return battleUI.ShowMessage($"{playerPatimon.Status.patimonName}の\n{move.moveName}！");
        yield return new WaitForSeconds(0.5f);

        // ダメージ計算
        int damage = Patimon.CalculateDamage(playerPatimon, enemyPatimon, move);
        enemyPatimon.TakeDamage(damage);
        yield return battleUI.UpdateEnemyHP(enemyPatimon);

        // 敵が倒れたか確認
        if (enemyPatimon.IsFainted) {
            yield return battleUI.ShowMessage($"敵の{enemyPatimon.Status.patimonName}は\nたおれた！");

            state = BattleState.Won;

            yield return new WaitForSeconds(1f);
            yield return battleUI.ShowMessage("あなたの勝ちです！");
            yield break;
        }

        // 敵のターンへ
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(EnemyTurn());
    }

    // 敵のターン
    private IEnumerator EnemyTurn() {
        state = BattleState.EnemyTurn;

        // 使える技からランダムに選ぶ
        int moveIndex = Random.Range(0, enemyPatimon.Status.moves.Length);
        MoveData move = enemyPatimon.Status.moves[moveIndex];

        yield return battleUI.ShowMessage(
            $"敵の{enemyPatimon.Status.patimonName}の\n{move.moveName}！");
        yield return new WaitForSeconds(0.5f);

        // ダメージ計算
        int damage = Patimon.CalculateDamage(enemyPatimon, playerPatimon, move);
        playerPatimon.TakeDamage(damage);
        yield return battleUI.UpdatePlayerHP(playerPatimon);

        // プレイヤーが倒れたか確認
        if (playerPatimon.IsFainted) {
            yield return battleUI.ShowMessage($"{playerPatimon.Status.patimonName}は\nたおれた…");

            state = BattleState.Lost;

            yield return new WaitForSeconds(1f);
            yield return battleUI.ShowMessage("あなたの負けです…");
            yield break;
        }

        // プレイヤーのターンへ戻る
        yield return new WaitForSeconds(0.5f);
        PlayerTurn();
    }
}
