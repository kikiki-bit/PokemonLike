using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 草むらでのランダムエンカウントを管理するクラス
/// </summary>
public sealed class EncounterArea : MonoBehaviour {
    [SerializeField] int enemyPatimonId = 2;

    [SerializeField] string battleSceneName = "BattleScene";

    [SerializeField]
    [Range(0f, 1f)]
    float encounterRate = 0.15f;

    [SerializeField] float encounterCheckDistance = 1.0f;

    private FieldPlayer fieldPlayer;

    private Vector3 lastCheckPosition;

    private bool isPlayerInside;

    private bool isTransitioning;

    private void Update() {
        if (isPlayerInside == false || isTransitioning || fieldPlayer == null) {
            return;
        }

        CheckEncounter();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.TryGetComponent(out FieldPlayer player) == false) {
            return;
        }

        fieldPlayer = player;
        isPlayerInside = true;
        lastCheckPosition = fieldPlayer.transform.position;
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.TryGetComponent(out FieldPlayer player) == false) {
            return;
        }

        if (fieldPlayer != player) {
            return;
        }

        fieldPlayer = null;
        isPlayerInside = false;
    }

    /// <summary>
    /// エンカウント判定を行う
    /// </summary>
    private void CheckEncounter() {
        float movedDistance = Vector3.Distance(lastCheckPosition, fieldPlayer.transform.position);

        if (movedDistance < encounterCheckDistance) {
            return;
        }

        lastCheckPosition = fieldPlayer.transform.position;

        float randomValue = Random.value;

        Debug.Log($"エンカウント抽選を行いました。確率:{encounterRate} 抽選値:{randomValue}");

        if (randomValue > encounterRate) {
            return;
        }

        StartBattle();
    }

    /// <summary>
    /// バトルを開始する
    /// </summary>
    private void StartBattle() {
        if (enemyPatimonId <= 0) {
            Debug.LogError($"敵パチモンIDが不正です。ID:{enemyPatimonId}");
            return;
        }

        if (string.IsNullOrWhiteSpace(battleSceneName)) {
            Debug.LogError("バトルシーン名が設定されていません。");
            return;
        }

        string currentSceneName = SceneManager.GetActiveScene().name;

        if (BattleTransitionData.TrySetBattleData(enemyPatimonId, currentSceneName) == false) {
            return;
        }

        isTransitioning = true;

        Debug.Log($"野生のパチモンとエンカウントしました。敵ID:{enemyPatimonId}");

        SceneManager.LoadScene(battleSceneName);
    }
}