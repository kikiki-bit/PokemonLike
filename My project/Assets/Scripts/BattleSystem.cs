using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// バトル全体を管理するクラス
/// </summary>
public sealed class BattleSystem : MonoBehaviour {
    [Header("マスターデータ")]
    [SerializeField] MasterDataComponent masterDataComponent;

    [Header("使用するパチモンID")]
    [SerializeField] int playerPatimonId = 1;
    [SerializeField] int enemyPatimonId = 2;

    [Header("使用する技ID")]
    [SerializeField] int[] playerMoveIds;
    [SerializeField] int[] enemyMoveIds;

    [Header("BattleUI")]
    [SerializeField] BattleUI battleUI;

    private enum BattleState {
        Start,
        PlayerTurn,
        EnemyTurn,
        Won,
        Lost
    }

    private BattleState state;

    private Patimon playerPatimon;
    private Patimon enemyPatimon;

    private async void Start() {
        await SetupBattleAsync();
    }

    /// <summary>
    /// 戦闘を初期化する
    /// </summary>
    private async Task SetupBattleAsync() {
        state = BattleState.Start;

        if (masterDataComponent == null) {
            Debug.LogError("MasterDataComponentが設定されていません。");
            return;
        }

        if (battleUI == null) {
            Debug.LogError("BattleUIが設定されていません。");
            return;
        }

        MasterDataManager masterDataManager = masterDataComponent.MasterDataManager;

        if (!CreatePatimon(masterDataManager, playerPatimonId, playerMoveIds, out playerPatimon)) {
            return;
        }

        if (!CreatePatimon(masterDataManager, enemyPatimonId, enemyMoveIds, out enemyPatimon)) {
            return;
        }

        if (!await battleUI.SetupAsync(playerPatimon, enemyPatimon)) {
            Debug.LogError("BattleUIの初期化に失敗しました。");
            return;
        }

        await battleUI.ShowMessageAsync($"野生の{enemyPatimon.Name}が\nとびだしてきた！");
        await Task.Delay(1000);

        await battleUI.ShowMessageAsync($"ゆけ！{playerPatimon.Name}！");
        await Task.Delay(1000);

        PlayerTurn();
    }

    /// <summary>
    /// マスターデータからバトル用パチモンを生成する
    /// </summary>
    private bool CreatePatimon(
        MasterDataManager masterDataManager,
        int patimonId,
        int[] moveIds,
        out Patimon patimon) {

        patimon = null;

        if (masterDataManager == null) {
            Debug.LogError("MasterDataManagerがnullです。");
            return false;
        }

        if (!masterDataManager.PatimonStatus.TryGetById(patimonId, out PatimonStatusMasterData statusMasterData)) {
            Debug.LogError($"パチモンステータスマスターデータが見つかりません。ID:{patimonId}");
            return false;
        }

        if (moveIds == null || moveIds.Length == 0) {
            Debug.LogError($"技IDが設定されていません。PatimonId:{patimonId}");
            return false;
        }

        MoveMasterData[] moveMasterDataArray = new MoveMasterData[moveIds.Length];

        for (int i = 0; i < moveIds.Length; i++) {
            if (!masterDataManager.Move.TryGetById(moveIds[i], out MoveMasterData moveMasterData)) {
                Debug.LogError($"技マスターデータが見つかりません。MoveId:{moveIds[i]}");
                return false;
            }

            moveMasterDataArray[i] = moveMasterData;
        }

        patimon = new Patimon(statusMasterData, moveMasterDataArray);
        return true;
    }

    /// <summary>
    /// プレイヤーターンを開始する
    /// </summary>
    private void PlayerTurn() {
        state = BattleState.PlayerTurn;

        _ = battleUI.ShowMessageAsync("どうする？");
        battleUI.ShowMoveButtons(playerPatimon, OnMoveSelected);
    }

    /// <summary>
    /// 技選択時の処理
    /// </summary>
    private async void OnMoveSelected(int moveIndex) {
        if (state != BattleState.PlayerTurn) {
            return;
        }

        battleUI.HideMoveButtons();
        await PlayerAttackAsync(moveIndex);
    }

    /// <summary>
    /// プレイヤーの攻撃処理
    /// </summary>
    private async Task PlayerAttackAsync(int moveIndex) {
        MoveMasterData move = playerPatimon.Moves[moveIndex];

        playerPatimon.UseMove(moveIndex);

        await battleUI.ShowMessageAsync($"{playerPatimon.Name}の\n{move.Name}！");
        await Task.Delay(500);

        int damage = Patimon.CalculateDamage(playerPatimon, enemyPatimon, move);
        enemyPatimon.TakeDamage(damage);

        await battleUI.UpdateEnemyHpAsync(enemyPatimon);

        if (enemyPatimon.IsFainted) {
            await battleUI.ShowMessageAsync($"敵の{enemyPatimon.Name}は\nたおれた！");

            state = BattleState.Won;

            await Task.Delay(1000);
            await battleUI.ShowMessageAsync("あなたの勝ちです！");
            return;
        }

        await Task.Delay(500);
        await EnemyTurnAsync();
    }

    /// <summary>
    /// 敵ターンを処理する
    /// </summary>
    private async Task EnemyTurnAsync() {
        state = BattleState.EnemyTurn;

        int moveIndex = Random.Range(0, enemyPatimon.Moves.Count);
        MoveMasterData move = enemyPatimon.Moves[moveIndex];

        await battleUI.ShowMessageAsync($"敵の{enemyPatimon.Name}の\n{move.Name}！");
        await Task.Delay(500);

        int damage = Patimon.CalculateDamage(enemyPatimon, playerPatimon, move);
        playerPatimon.TakeDamage(damage);

        await battleUI.UpdatePlayerHpAsync(playerPatimon);

        if (playerPatimon.IsFainted) {
            await battleUI.ShowMessageAsync($"{playerPatimon.Name}は\nたおれた…");

            state = BattleState.Lost;

            await Task.Delay(1000);
            await battleUI.ShowMessageAsync("あなたの負けです…");
            return;
        }

        await Task.Delay(500);
        PlayerTurn();
    }
}