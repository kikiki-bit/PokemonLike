using System;
using UnityEngine;

/// <summary>
/// 技マスターデータ
/// </summary>
[Serializable]
public sealed class MoveMasterData {
    [SerializeField] int a;
    [SerializeField] string b;
    [SerializeField] Define.Type c;
    [SerializeField] int d;
    [SerializeField] float e;
    [SerializeField] int f;

    /// <summary>
    /// 技ID
    /// </summary>
    public int Id => a;

    /// <summary>
    /// 技名
    /// </summary>
    public string Name => b;

    /// <summary>
    /// タイプ
    /// </summary>
    public Define.Type Type => c;

    /// <summary>
    /// 威力
    /// </summary>
    public int Power => d;

    /// <summary>
    /// 命中率
    /// </summary>
    public float Accuracy => e;

    /// <summary>
    /// 最大PP
    /// </summary>
    public int MaxPp => f;
}