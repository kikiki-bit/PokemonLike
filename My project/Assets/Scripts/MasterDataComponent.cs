using UnityEngine;

/// <summary>
/// マスターデータをUnityシーン上で保持するコンポーネント
/// </summary>
public sealed class MasterDataComponent : MonoBehaviour {
    private readonly MasterDataManager masterDataManager = new();

    /// <summary>
    /// マスターデータ管理
    /// </summary>
    public MasterDataManager MasterDataManager => masterDataManager;

    private void Awake() {
        LoadAll();
    }

    /// <summary>
    /// 全マスターデータを読み込む
    /// </summary>
    private void LoadAll() {
        foreach (MasterDataInfo info in MasterDataDefine.MasterDataInfos) {
            TextAsset json = Resources.Load<TextAsset>($"MasterData/{info.FileName}");

            if (json == null) {
                Debug.LogError($"マスターデータJSONが見つかりません。FileName:{info.FileName}");
                continue;
            }

            if (!masterDataManager.LoadFromJson(info, json.text)) {
                Debug.LogError($"マスターデータの読み込みに失敗しました。Key:{info.Key}");
            }
        }
    }
}