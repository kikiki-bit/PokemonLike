/// <summary>
/// バトルシーンへ渡す一時データを管理するクラス
/// </summary>
public static class BattleTransitionData {
    /// <summary>
    /// 敵パチモンID
    /// </summary>
    public static int EnemyPatimonId { get; private set; }

    /// <summary>
    /// バトル終了後に戻るシーン名
    /// </summary>
    public static string ReturnSceneName { get; private set; }

    /// <summary>
    /// バトル情報を設定する
    /// </summary>
    public static bool TrySetBattleData(
        int enemyPatimonId,
        string returnSceneName) {
        if (enemyPatimonId <= 0) {
            UnityEngine.Debug.LogError($"敵パチモンIDが不正です。ID:{enemyPatimonId}");
            return false;
        }

        if (string.IsNullOrWhiteSpace(returnSceneName)) {
            UnityEngine.Debug.LogError("戻り先のシーン名が空です。");
            return false;
        }

        EnemyPatimonId = enemyPatimonId;
        ReturnSceneName = returnSceneName;

        return true;
    }

    /// <summary>
    /// バトル情報を初期化する
    /// </summary>
    public static void Clear() {
        EnemyPatimonId = 0;
        ReturnSceneName = string.Empty;
    }
}