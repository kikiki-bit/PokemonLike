using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 全マスターデータを管理するクラス
/// </summary>
public sealed class MasterDataManager {
    private readonly PatimonStatusMasterDataManager patimonStatusMasterDataManager = new();

    private readonly MoveMasterDataManager moveMasterDataManager = new();

    /// <summary>
    /// パチモンステータスマスターデータ管理
    /// </summary>
    public PatimonStatusMasterDataManager PatimonStatus => patimonStatusMasterDataManager;

    /// <summary>
    /// 技マスターデータ管理
    /// </summary>
    public MoveMasterDataManager Move => moveMasterDataManager;

    /// <summary>
    /// マスターデータJSONを読み込む
    /// </summary>
    public bool LoadFromJson(MasterDataInfo info, string json) {
        if (info == null) {
            Debug.LogError("マスターデータ情報がnullです。");
            return false;
        }

        if (string.IsNullOrWhiteSpace(json)) {
            Debug.LogError($"マスターデータJSONが空です。Key:{info.Key}");
            return false;
        }

        switch (info.Key) {
            case MasterDataDefine.PatimonStatusKey:
                return LoadPatimonStatusFromJson(json);

            case MasterDataDefine.MoveKey:
                return LoadMoveFromJson(json);

            default:
                Debug.LogError($"未対応のマスターデータキーです。Key:{info.Key}");
                return false;
        }
    }

    /// <summary>
    /// パチモンステータスマスターデータJSONを読み込む
    /// </summary>
    private bool LoadPatimonStatusFromJson(string json) {
        PatimonStatusMasterDataResponse response;

        try {
            response = JsonUtility.FromJson<PatimonStatusMasterDataResponse>(json);
        }
        catch (Exception exception) {
            Debug.LogError($"パチモンステータスマスターデータのJSON解析に失敗しました。\n{exception}");
            return false;
        }

        if (response == null || response.data == null) {
            Debug.LogError("パチモンステータスマスターデータのJSON解析結果がnullです。");
            return false;
        }

        return patimonStatusMasterDataManager.Initialize(
            new List<PatimonStatusMasterData>(response.data));
    }

    /// <summary>
    /// 技マスターデータJSONを読み込む
    /// </summary>
    private bool LoadMoveFromJson(string json) {
        MoveMasterDataResponse response;

        try {
            response = JsonUtility.FromJson<MoveMasterDataResponse>(json);
        }
        catch (Exception exception) {
            Debug.LogError($"技マスターデータのJSON解析に失敗しました。\n{exception}");
            return false;
        }

        if (response == null || response.data == null) {
            Debug.LogError("技マスターデータのJSON解析結果がnullです。");
            return false;
        }

        return moveMasterDataManager.Initialize(
            new List<MoveMasterData>(response.data));
    }

    /// <summary>
    /// パチモンステータスマスターデータJSONレスポンス
    /// </summary>
    [Serializable]
    private sealed class PatimonStatusMasterDataResponse {
        public PatimonStatusMasterData[] data;
    }

    /// <summary>
    /// 技マスターデータJSONレスポンス
    /// </summary>
    [Serializable]
    private sealed class MoveMasterDataResponse {
        public MoveMasterData[] data;
    }
}