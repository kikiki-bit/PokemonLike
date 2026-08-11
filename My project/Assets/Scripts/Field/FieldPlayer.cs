using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// フィールド上のプレイヤーを操作するクラス
/// </summary>
public sealed class FieldPlayer : MonoBehaviour {
    [SerializeField] float moveSpeed = 5.0f;

    private Rigidbody2D rigidBody;
    private Vector2 moveDirection;

    private void Awake() {
        rigidBody = GetComponent<Rigidbody2D>();

        if (rigidBody == null) {
            Debug.LogError("Rigidbody2Dが設定されていません。");
        }
    }

    private void Update() {
        UpdateMoveDirection();
    }

    private void FixedUpdate() {
        Move();
    }

    /// <summary>
    /// 移動方向を更新する
    /// </summary>
    private void UpdateMoveDirection() {
        if (Keyboard.current == null) {
            moveDirection = Vector2.zero;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) {
            horizontal -= 1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) {
            horizontal += 1f;
        }

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) {
            vertical -= 1f;
        }

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) {
            vertical += 1f;
        }

        moveDirection = new Vector2(horizontal, vertical).normalized;
    }

    /// <summary>
    /// プレイヤーを移動する
    /// </summary>
    private void Move() {
        if (rigidBody == null) {
            return;
        }

        rigidBody.linearVelocity = moveDirection * moveSpeed;
    }
}