using System.Threading.Tasks;
using UnityEngine.SceneManagement;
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
        ProcessingTurn,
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

        if (BattleTransitionData.EnemyPatimonId > 0) {
            enemyPatimonId = BattleTransitionData.EnemyPatimonId;

            Debug.Log($"フィールドから敵パチモンIDを受け取りました。ID:{enemyPatimonId}");
        }

        MasterDataManager masterDataManager = masterDataComponent.MasterDataManager;

        if (CreatePatimon(masterDataManager, playerPatimonId, playerMoveIds, out playerPatimon) == false) {
            return;
        }

        if (CreatePatimon(masterDataManager, enemyPatimonId, enemyMoveIds, out enemyPatimon) == false) {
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

        state = BattleState.ProcessingTurn;

        battleUI.HideMoveButtons();

        await ExecuteTurnAsync(moveIndex);
    }

    /// <summary>
    /// プレイヤーと敵の1ターンを処理する
    /// </summary>
    private async Task ExecuteTurnAsync(int playerMoveIndex) {
        if (playerMoveIndex < 0 ||
            playerMoveIndex >= playerPatimon.Moves.Count) {
            Debug.LogError($"プレイヤーの技Indexが不正です。Index:{playerMoveIndex}");
            PlayerTurn();
            return;
        }

        if (playerPatimon.GetMovePp(playerMoveIndex) <= 0) {
            await battleUI.ShowMessageAsync("技のPPが残っていません。");
            PlayerTurn();
            return;
        }

        if (!TryGetEnemyMoveIndex(out int enemyMoveIndex)) {
            await battleUI.ShowMessageAsync($"敵の{enemyPatimon.Name}は\n使える技がない！");
            PlayerTurn();
            return;
        }

        bool playerActsFirst;

        if (playerPatimon.Speed == enemyPatimon.Speed) {
            playerActsFirst = Random.value < 0.5f;
        }
        else {
            playerActsFirst =
                playerPatimon.Speed > enemyPatimon.Speed;
        }

        if (playerActsFirst) {
            await PlayerAttackAsync(playerMoveIndex);

            if (enemyPatimon.IsFainted) {
                return;
            }

            await EnemyAttackAsync(enemyMoveIndex);

            if (playerPatimon.IsFainted) {
                return;
            }
        }
        else {
            await EnemyAttackAsync(enemyMoveIndex);

            if (playerPatimon.IsFainted) {
                return;
            }

            await PlayerAttackAsync(playerMoveIndex);

            if (enemyPatimon.IsFainted) {
                return;
            }
        }

        await Task.Delay(500);
        PlayerTurn();
    }

    /// <summary>
    /// プレイヤーの攻撃処理
    /// </summary>
    private async Task PlayerAttackAsync(int moveIndex) {
        if (moveIndex < 0 ||
            moveIndex >= playerPatimon.Moves.Count) {
            Debug.LogError($"プレイヤーの技Indexが不正です。Index:{moveIndex}");
            return;
        }

        MoveMasterData move = playerPatimon.Moves[moveIndex];

        if (playerPatimon.TryUseMove(moveIndex) == false) {
            Debug.LogError($"プレイヤーの技PP消費に失敗しました。Index:{moveIndex}");
            return;
        }

        await battleUI.ShowMessageAsync($"{playerPatimon.Name}の\n{move.Name}！");
        await Task.Delay(500);

        if (IsMoveHit(move) == false) {
            await battleUI.ShowMessageAsync($"{move.Name}は\nはずれた！");
            await Task.Delay(500);
            return;
        }

        int damage = Patimon.CalculateDamage(
            playerPatimon,
            enemyPatimon,
            move,
            out float typeMultiplier,
            out _);

        enemyPatimon.TakeDamage(damage);

        await battleUI.UpdateEnemyHpAsync(enemyPatimon);
        await ShowTypeEffectivenessMessageAsync(typeMultiplier);

        if (enemyPatimon.IsFainted) {
            await battleUI.ShowMessageAsync($"敵の{enemyPatimon.Name}は\nたおれた！");

            state = BattleState.Won;

            await battleUI.ShowMessageAsync("あなたの勝ちです！");
            await Task.Delay(1000);

            ReturnToField();

            return;
        }

        await Task.Delay(500);
    }

    /// <summary>
    /// 敵の攻撃を処理する
    /// </summary>
    private async Task EnemyAttackAsync(int moveIndex) {
        state = BattleState.EnemyTurn;

        if (moveIndex < 0 ||
            moveIndex >= enemyPatimon.Moves.Count) {
            Debug.LogError($"敵の技Indexが不正です。Index:{moveIndex}");
            return;
        }

        MoveMasterData move = enemyPatimon.Moves[moveIndex];

        if (enemyPatimon.TryUseMove(moveIndex) == false) {
            Debug.LogWarning($"敵の技のPPが残っていません。Index:{moveIndex}");
            return;
        }

        await battleUI.ShowMessageAsync($"敵の{enemyPatimon.Name}の\n{move.Name}！");
        await Task.Delay(500);

        if (IsMoveHit(move) == false) {
            await battleUI.ShowMessageAsync($"{move.Name}は\nはずれた！");
            await Task.Delay(500);
            return;
        }

        int damage = Patimon.CalculateDamage(
            enemyPatimon,
            playerPatimon,
            move,
            out float typeMultiplier,
            out _);

        playerPatimon.TakeDamage(damage);

        await battleUI.UpdatePlayerHpAsync(playerPatimon);
        await ShowTypeEffectivenessMessageAsync(typeMultiplier);

        if (playerPatimon.IsFainted) {
            await battleUI.ShowMessageAsync($"{playerPatimon.Name}は\nたおれた…");

            state = BattleState.Lost;

            await battleUI.ShowMessageAsync("あなたの負けです…");
            await Task.Delay(1000);

            ReturnToField();
        }
    }

    /// <summary>
    /// 技が命中するか判定する
    /// </summary>
    private bool IsMoveHit(MoveMasterData move) {
        if (move == null) {
            Debug.LogError("命中判定に失敗しました。技データがnullです。");
            return false;
        }

        float accuracy = Mathf.Clamp01(move.Accuracy);
        float randomValue = Random.value;

        return randomValue <= accuracy;
    }

    /// <summary>
    /// 敵が使用可能な技をランダムに取得する
    /// </summary>
    private bool TryGetEnemyMoveIndex(out int moveIndex) {
        moveIndex = -1;

        int usableMoveCount = 0;

        for (int i = 0; i < enemyPatimon.Moves.Count; i++) {
            if (enemyPatimon.GetMovePp(i) > 0) {
                usableMoveCount++;
            }
        }

        if (usableMoveCount == 0) {
            Debug.LogWarning("敵が使用可能な技を持っていません。");
            return false;
        }

        int randomIndex = Random.Range(0, usableMoveCount);
        int currentIndex = 0;

        for (int i = 0; i < enemyPatimon.Moves.Count; i++) {
            if (enemyPatimon.GetMovePp(i) <= 0) {
                continue;
            }

            if (currentIndex == randomIndex) {
                moveIndex = i;
                return true;
            }

            currentIndex++;
        }

        return false;
    }

    /// <summary>
    /// タイプ相性のメッセージを表示する
    /// </summary>
    private async Task ShowTypeEffectivenessMessageAsync(float multiplier) {
        if (multiplier > 1f) {
            await battleUI.ShowMessageAsync(
                "こうかは ばつぐんだ！");
            return;
        }

        if (multiplier > 0f &&
            multiplier < 1f) {
            await battleUI.ShowMessageAsync(
                "こうかは いまひとつのようだ。");
            return;
        }

        if (multiplier <= 0f) {
            await battleUI.ShowMessageAsync(
                "こうかが ないようだ……");
        }
    }

    /// <summary>
    /// バトル終了後にフィールドへ戻る
    /// </summary>
    private void ReturnToField() {
        string returnSceneName = BattleTransitionData.ReturnSceneName;

        if (string.IsNullOrWhiteSpace(returnSceneName)) {
            Debug.LogError("戻り先のシーン名が設定されていません。");
            return;
        }

        BattleTransitionData.Clear();

        SceneManager.LoadScene(returnSceneName);
    }
}