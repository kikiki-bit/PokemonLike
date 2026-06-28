using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// パチモンバトルのUIを管理するクラス。
/// </summary>
public sealed class BattleUI : MonoBehaviour {
    [Header("パチモンのスプライト")]
    [SerializeField] SpriteRenderer playerSprite;
    [SerializeField] SpriteRenderer enemySprite;

    [Header("HPバー")]
    [SerializeField] Slider playerHPBar;
    [SerializeField] Slider enemyHPBar;

    [Header("HP数値テキスト")]
    [SerializeField] TMP_Text playerHPText;
    [SerializeField] TMP_Text enemyHPText;

    [Header("名前テキスト")]
    [SerializeField] TMP_Text playerNameText;
    [SerializeField] TMP_Text enemyNameText;

    [Header("メッセージウィンドウ")]
    [SerializeField] TMP_Text messageText;

    [Header("技ボタン")]
    [SerializeField] Button[] moveButtons;
    [SerializeField] TMP_Text[] moveButtonTexts;

    private const float HpBarSpeed = 2.0f;

    private readonly AddressableSpriteLoader spriteLoader = new();

    /// <summary>
    /// バトルUIを初期化
    /// </summary>
    public async Task<bool> SetupAsync(
        Patimon player,
        Patimon enemy) {
        if (player == null || enemy == null) {
            Debug.LogError("バトルUIの初期化に失敗しました。パチモンがnullです。");
            return false;
        }

        if (playerSprite == null || enemySprite == null) {
            Debug.LogError("バトルUIの初期化に失敗しました。SpriteRendererが設定されていません。");
            return false;
        }

        if (!await spriteLoader.TryLoadSpriteAsync(
            player.BackSpriteAddress,
            sprite => playerSprite.sprite = sprite)) {
            Debug.LogError($"プレイヤーのスプライト読み込みに失敗しました。Address:{player.BackSpriteAddress}");
            return false;
        }

        if (!await spriteLoader.TryLoadSpriteAsync(
            enemy.FrontSpriteAddress,
            sprite => enemySprite.sprite = sprite)) {
            Debug.LogError($"敵のスプライト読み込みに失敗しました。Address:{enemy.FrontSpriteAddress}");
            return false;
        }

        playerNameText.text = player.Name;
        enemyNameText.text = enemy.Name;

        if (playerHPBar != null) {
            playerHPBar.value = 1f;
        }

        if (enemyHPBar != null) {
            enemyHPBar.value = 1f;
        }

        UpdateHPText(playerHPText, player);
        UpdateHPText(enemyHPText, enemy);

        HideMoveButtons();

        return true;
    }

    /// <summary>
    /// 技ボタンを表示
    /// </summary>
    public void ShowMoveButtons(
        Patimon patimon,
        Action<int> onMoveSelected) {
        if (patimon == null) {
            Debug.LogError("技ボタンの表示に失敗しました。パチモンがnullです。");
            return;
        }

        if (moveButtons == null || moveButtonTexts == null) {
            Debug.LogError("技ボタンの表示に失敗しました。ボタン配列またはテキスト配列がnullです。");
            return;
        }

        for (int i = 0; i < moveButtons.Length; i++) {
            if (moveButtons[i] == null) {
                Debug.LogWarning($"技ボタンがnullです。Index:{i}");
                continue;
            }

            if (i < patimon.Moves.Count) {
                moveButtons[i].gameObject.SetActive(true);

                MoveMasterData move = patimon.Moves[i];

                if (move == null) {
                    Debug.LogWarning($"技データがnullです。Index:{i}");
                    moveButtons[i].interactable = false;
                    continue;
                }

                if (i < moveButtonTexts.Length && moveButtonTexts[i] != null) {
                    int currentPp = patimon.GetMovePp(i);
                    int maxPp = Define.DefaultMovePp;
                    moveButtonTexts[i].text = $"{move.Name}\nPP {currentPp}/{maxPp}";
                }

                int index = i;

                moveButtons[i].onClick.RemoveAllListeners();
                moveButtons[i].onClick.AddListener(() => onMoveSelected?.Invoke(index));

                moveButtons[i].interactable = patimon.GetMovePp(i) > 0;
            }
            else {
                moveButtons[i].gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 技ボタンを非表示
    /// </summary>
    public void HideMoveButtons() {
        if (moveButtons == null) {
            Debug.LogWarning("技ボタン配列がnullです。");
            return;
        }

        foreach (Button button in moveButtons) {
            if (button == null) {
                continue;
            }

            button.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// メッセージを表示
    /// </summary>
    public async Task ShowMessageAsync(string message) {
        if (messageText == null) {
            Debug.LogError("メッセージテキストがnullです。");
            return;
        }

        messageText.text = "";

        foreach (char character in message) {
            messageText.text += character;
            await Task.Delay(30);
        }

        await Task.Delay(500);
    }

    /// <summary>
    /// プレイヤーのHP表示を更新
    /// </summary>
    public async Task UpdatePlayerHpAsync(Patimon player) {
        if (player == null) {
            Debug.LogError("プレイヤーHPの更新に失敗しました。パチモンがnullです。");
            return;
        }

        await AnimateHpBarAsync(playerHPBar, player.HpPercentage);
        UpdateHPText(playerHPText, player);
    }

    /// <summary>
    /// 敵のHP表示を更新
    /// </summary>
    public async Task UpdateEnemyHpAsync(Patimon enemy) {
        if (enemy == null) {
            Debug.LogError("敵HPの更新に失敗しました。パチモンがnullです。");
            return;
        }

        await AnimateHpBarAsync(enemyHPBar, enemy.HpPercentage);
        UpdateHPText(enemyHPText, enemy);
    }

    /// <summary>
    /// HPバーをアニメーション
    /// </summary>
    private async Task AnimateHpBarAsync(
        Slider hpBar,
        float targetValue) {
        if (hpBar == null) {
            Debug.LogError("HPバーがnullです。");
            return;
        }

        float startValue = hpBar.value;
        float elapsed = 0f;
        float duration = Mathf.Abs(startValue - targetValue) / HpBarSpeed;

        if (duration <= 0f) {
            hpBar.value = targetValue;
            UpdateHPBarColor(hpBar, targetValue);
            return;
        }

        while (elapsed < duration) {
            elapsed += Time.deltaTime;

            hpBar.value = Mathf.Lerp(startValue, targetValue, elapsed / duration);
            UpdateHPBarColor(hpBar, hpBar.value);

            await Task.Yield();
        }

        hpBar.value = targetValue;
        UpdateHPBarColor(hpBar, targetValue);
    }

    /// <summary>
    /// HPバーの色を更新
    /// </summary>
    private void UpdateHPBarColor(
        Slider hpBar,
        float percentage) {
        if (hpBar == null || hpBar.fillRect == null) {
            Debug.LogWarning("HPバーまたはFillRectがnullです。");
            return;
        }

        Image fillImage = hpBar.fillRect.GetComponent<Image>();

        if (fillImage == null) {
            Debug.LogWarning("HPバーのFill Imageが見つかりません。");
            return;
        }

        if (percentage > 0.5f) {
            fillImage.color = new Color(0.2f, 0.85f, 0.2f);
        }
        else if (percentage > 0.25f) {
            fillImage.color = new Color(0.95f, 0.85f, 0.1f);
        }
        else {
            fillImage.color = new Color(0.9f, 0.15f, 0.1f);
        }
    }

    /// <summary>
    /// HP数値テキストを更新
    /// </summary>
    private void UpdateHPText(
        TMP_Text text,
        Patimon patimon) {
        if (text == null) {
            Debug.LogWarning("HP表示用Textがnullです。");
            return;
        }

        if (patimon == null) {
            Debug.LogWarning("HP表示対象のパチモンがnullです。");
            return;
        }

        text.text = $"{patimon.CurrentHp} / {patimon.MaxHp}";
    }
}