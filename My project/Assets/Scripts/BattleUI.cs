using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// パチモンバトルのUIを管理するクラス
/// </summary>
public class BattleUI : MonoBehaviour {
    [Header("パチモンのスプライト")]
    [SerializeField] private SpriteRenderer playerSprite;     // 自分のキャラクター（後ろ姿）
    [SerializeField] private SpriteRenderer enemySprite;      // 敵のキャラクター（正面）

    [Header("HPバー")]
    [SerializeField] private Slider playerHPBar;              // 自分のHPバー
    [SerializeField] private Slider enemyHPBar;               // 敵のHPバー

    [Header("HP数値テキスト")]
    [SerializeField] private TMP_Text playerHPText;           // 自分のHP
    [SerializeField] private TMP_Text enemyHPText;            // 敵のHP

    [Header("名前テキスト")]
    [SerializeField] private TMP_Text playerNameText;         // 自分のキャラクター名
    [SerializeField] private TMP_Text enemyNameText;          // 敵のキャラクター名

    [Header("メッセージウィンドウ")]
    [SerializeField] private TMP_Text messageText;            // メッセージ欄

    [Header("技ボタン（4つ）")]
    [SerializeField] private Button[] moveButtons;            // 技ボタン
    [SerializeField] private TMP_Text[] moveButtonTexts;      // 技名テキスト

    // HPバーの速度
    private const float hpSpeed = 2.0f;

    public void Setup(Patimon player, Patimon enemy) {
        playerSprite.sprite = player.Status.backSprite;   // 後ろ姿
        enemySprite.sprite = enemy.Status.frontSprite;    // 正面

        playerNameText.text = player.Status.patimonName;
        enemyNameText.text = enemy.Status.patimonName;

        // HPバー
        playerHPBar.value = 1f;
        enemyHPBar.value = 1f;

        UpdateHPText(playerHPText, player);
        UpdateHPText(enemyHPText, enemy);

        // 技ボタンを非表示にしておく
        HideMoveButtons();
    }

    // 技ボタンを表示して技の名前とイベントを設定
    public void ShowMoveButtons(Patimon patimon, Action<int> onMoveSelected) {
        for (int i = 0; i < moveButtons.Length; i++) {
            if (i < patimon.Status.moves.Length) {
                moveButtons[i].gameObject.SetActive(true);

                // 技名を表示
                string moveName = patimon.Status.moves[i].moveName;
                int pp = patimon.GetMovePP(i);
                int maxPP = patimon.Status.moves[i].pp;
                moveButtonTexts[i].text = $"{moveName}\nPP {pp}/{maxPP}";

                int index = i;
                moveButtons[i].onClick.RemoveAllListeners();
                moveButtons[i].onClick.AddListener(() => onMoveSelected(index));

                // PPが0の場合はボタンをグレーアウト
                moveButtons[i].interactable = (pp > 0);
            } else {
                // 技が4つない場合は余りのボタンを非表示
                moveButtons[i].gameObject.SetActive(false);
            }
        }
    }


    public void HideMoveButtons() {
        foreach (var btn in moveButtons)
            btn.gameObject.SetActive(false);
    }

    // メッセージを1文字ずつ表示
    public IEnumerator ShowMessage(string message) {
        messageText.text = "";
        foreach (char c in message) {
            messageText.text += c;
            yield return new WaitForSeconds(0.03f);  // 文字の表示速度
        }
        yield return new WaitForSeconds(0.5f);
    }

    // 自分のHPバーの更新
    public IEnumerator UpdatePlayerHP(Patimon player) {
        yield return AnimateHPBar(playerHPBar, player.HPPercentage);
        UpdateHPText(playerHPText, player);
    }

    // 敵のHPバーの更新
    public IEnumerator UpdateEnemyHP(Patimon enemy) {
        yield return AnimateHPBar(enemyHPBar, enemy.HPPercentage);
        UpdateHPText(enemyHPText, enemy);
    }

    // HPバーのアニメーション
    private IEnumerator AnimateHPBar(Slider hpBar, float targetValue) {
        float startValue = hpBar.value;
        float elapsed = 0f;
        float duration = Mathf.Abs(startValue - targetValue) / hpSpeed;

        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            hpBar.value = Mathf.Lerp(startValue, targetValue, elapsed / duration);

            UpdateHPBarColor(hpBar, hpBar.value);

            yield return null;
        }

        hpBar.value = targetValue;
        UpdateHPBarColor(hpBar, targetValue);
    }

    // HPの残量に応じてバーの色変更
    private void UpdateHPBarColor(Slider hpBar, float percentage) {
        Image fillImage = hpBar.fillRect.GetComponent<Image>();
        if (fillImage == null) return;

        if (percentage > 0.5f) {
            fillImage.color = new Color(0.2f, 0.85f, 0.2f);       // 緑（HP多い）

        } else if (percentage > 0.25f) {

            fillImage.color = new Color(0.95f, 0.85f, 0.1f);      // 黄（HP半分以下）
        } else {

            fillImage.color = new Color(0.9f, 0.15f, 0.1f);       // 赤（HP少ない）
        }
    }

    // HP数値テキスト
    private void UpdateHPText(TMP_Text text, Patimon patimon) {
        if (text != null) {
            text.text = $"{patimon.CurrentHP} / {patimon.Status.maxHP}";
        }
    }
}
