using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 技マスターデータを管理するクラス
/// </summary>
public sealed class MoveMasterDataManager : IMasterDataListInitializer<MoveMasterData> {
    private readonly List<MoveMasterData> masterDataList = new();

    private readonly Dictionary<int, MoveMasterData> masterDataTable = new();

    /// <summary>
    /// 技マスターデータ一覧
    /// </summary>
    public IReadOnlyList<MoveMasterData> MasterDataList => masterDataList;

    /// <summary>
    /// マスターデータ一覧を初期化する
    /// </summary>
    public bool Initialize(List<MoveMasterData> sourceList) {
        if (!Validate(sourceList)) {
            return false;
        }

        Build(sourceList);

        Debug.Log($"技マスターデータを初期化しました。件数:{masterDataList.Count}");

        return true;
    }

    /// <summary>
    /// IDから技マスターデータを取得する
    /// </summary>
    public bool TryGetById(int id, out MoveMasterData masterData) {
        if (id <= 0) {
            masterData = null;

            Debug.LogWarning($"不正な技IDが指定されました。ID:{id}");

            return false;
        }

        return masterDataTable.TryGetValue(id, out masterData);
    }

    /// <summary>
    /// マスターデータの内容を検査する
    /// </summary>
    private bool Validate(List<MoveMasterData> sourceList) {
        if (sourceList == null) {
            Debug.LogError("技マスターデータの初期化に失敗しました。リストがnullです。");

            return false;
        }

        if (sourceList.Count == 0) {
            Debug.LogError("技マスターデータが空です。");

            return false;
        }

        HashSet<int> idSet = new();

        foreach (MoveMasterData masterData in sourceList) {

            if (masterData == null) {
                Debug.LogError("技マスターデータにnullデータが含まれています。");

                return false;
            }

            if (Enum.IsDefined(typeof(Define.Type), masterData.Type) == false) {
                Debug.LogError($"技のタイプが不正です。ID:{masterData.Id} Type:{masterData.Type}");
                return false;
            }

            if (masterData.Id <= 0) {
                Debug.LogError($"不正な技IDが含まれています。ID:{masterData.Id}");

                return false;
            }

            if (string.IsNullOrWhiteSpace(masterData.Name)) {
                Debug.LogError($"技名が空です。ID:{masterData.Id}");

                return false;
            }

            if (!idSet.Add(masterData.Id)) {
                Debug.LogError($"重複した技IDが存在します。ID:{masterData.Id}");

                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 検査済みのマスターデータを構築する
    /// </summary>
    private void Build(List<MoveMasterData> sourceList) {
        masterDataList.Clear();
        masterDataTable.Clear();

        foreach (MoveMasterData masterData in sourceList) {
            masterDataList.Add(masterData);
            masterDataTable.Add(masterData.Id, masterData);
        }
    }
}