using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// パチモンステータスマスターデータを管理するクラス
/// </summary>
public sealed class PatimonStatusMasterDataManager : IMasterDataListInitializer<PatimonStatusMasterData> {
    private readonly List<PatimonStatusMasterData> masterDataList = new();

    private readonly Dictionary<int, PatimonStatusMasterData> masterDataTable = new();

    /// <summary>
    /// パチモンステータスマスターデータ一覧
    /// </summary>
    public IReadOnlyList<PatimonStatusMasterData> MasterDataList => masterDataList;

    /// <summary>
    /// マスターデータを初期化する。
    /// </summary>
    public bool Initialize(List<PatimonStatusMasterData> sourceList) {
        if (!Validate(sourceList)) {
            return false;
        }

        Build(sourceList);

        Debug.Log($"パチモンステータスマスターデータを初期化しました。件数:{masterDataList.Count}");

        return true;
    }

    /// <summary>
    /// IDからパチモンステータスマスターデータを取得する。
    /// </summary>
    public bool TryGetById(int id, out PatimonStatusMasterData masterData) {
        if (id <= 0) {
            masterData = null;

            Debug.LogWarning($"不正なIDが指定されました。ID:{id}");

            return false;
        }

        return masterDataTable.TryGetValue(id, out masterData);
    }

    private bool Validate(List<PatimonStatusMasterData> sourceList) {
        if (sourceList == null) {
            Debug.LogError("パチモンステータスマスターデータの初期化に失敗しました。リストがnullです。");

            return false;
        }

        if (sourceList.Count == 0) {
            Debug.LogError("パチモンステータスマスターデータが空です。");

            return false;
        }

        HashSet<int> idSet = new();

        foreach (PatimonStatusMasterData masterData in sourceList) {
            if (masterData == null) {
                Debug.LogError("パチモンステータスマスターデータにnullデータが含まれています。");

                return false;
            }

            if (masterData.Id <= 0) {
                Debug.LogError($"不正なIDが含まれています。ID:{masterData.Id}");

                return false;
            }

            if (!idSet.Add(masterData.Id)) {
                Debug.LogError($"重複したIDが存在します。ID:{masterData.Id}");

                return false;
            }
        }

        return true;
    }

    private void Build(
        List<PatimonStatusMasterData> sourceList) {

        masterDataList.Clear();
        masterDataTable.Clear();

        foreach (PatimonStatusMasterData masterData in sourceList) {
            masterDataList.Add(masterData);
            masterDataTable.Add(masterData.Id, masterData);
        }
    }
}