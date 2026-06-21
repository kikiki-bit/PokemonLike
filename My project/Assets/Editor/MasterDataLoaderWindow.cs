using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// マスターデータをダウンロードするEditorWindow。
/// </summary>
public sealed class MasterDataLoaderWindow : EditorWindow {
    /// <summary>
    /// ウィンドウを開く。
    /// </summary>
    [MenuItem("Tools/Master Data/Downloader")]
    private static void Open() {
        GetWindow<MasterDataLoaderWindow>("Master Data Downloader");
    }

    private void OnGUI() {
        EditorGUILayout.LabelField("Master Data Downloader", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        foreach (MasterDataInfo info in MasterDataDefine.MasterDataInfos) {
            if (GUILayout.Button($"Download {info.Key}")) {
                Download(info);
            }
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("Download All")) {
            DownloadAll();
        }
    }

    /// <summary>
    /// 指定したマスターデータをダウンロードする。
    /// </summary>
    private async void Download(MasterDataInfo info) {
        bool success = await MasterDataLoader.TryDownloadJsonAsync(info, json => {
            SaveJson(info, json);
            AssetDatabase.Refresh();
            Debug.Log($"マスターデータをダウンロードしました。Key:{info.Key}");
        },
            errorMessage => {
                Debug.LogError(errorMessage);
            });

        if (!success) {
            Debug.LogError($"マスターデータのダウンロードに失敗しました。Key:{info.Key}");
        }
    }

    /// <summary>
    /// 全マスターデータをダウンロードする。
    /// </summary>
    private async void DownloadAll() {
        foreach (MasterDataInfo info in MasterDataDefine.MasterDataInfos) {
            await MasterDataLoader.TryDownloadJsonAsync(info, json => {
                SaveJson(info, json);
            },
                errorMessage => {
                    Debug.LogError(errorMessage);
                });
        }

        AssetDatabase.Refresh();
        Debug.Log("全マスターデータをダウンロードしました。");
    }

    /// <summary>
    /// JSONを保存する。
    /// </summary>
    private static void SaveJson(MasterDataInfo info, string json) {
        if (info == null) {
            Debug.LogError("マスターデータ情報がnullのため保存できません。");
            return;
        }

        if (string.IsNullOrWhiteSpace(json)) {
            Debug.LogError($"JSONが空のため保存できません。Key:{info.Key}");
            return;
        }

        if (!Directory.Exists(MasterDataDefine.SaveFolder)) {
            Directory.CreateDirectory(MasterDataDefine.SaveFolder);
        }

        string path = $"{MasterDataDefine.SaveFolder}/{info.FileName}.json";

        File.WriteAllText(path, json);

        Debug.Log($"JSONを保存しました。Path:{path}");
    }
}