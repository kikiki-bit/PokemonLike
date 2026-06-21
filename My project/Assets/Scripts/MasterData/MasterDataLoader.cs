using System;
using System.Threading.Tasks;
using UnityEngine.Networking;

/// <summary>
/// マスターデータJSONをダウンロードするクラス。
/// </summary>
public static class MasterDataLoader {
    /// <summary>
    /// 指定したマスターデータのJSONをダウンロードする。
    /// </summary>
    public static async Task<bool> TryDownloadJsonAsync(
        MasterDataInfo info,
        Action<string> onSuccess,
        Action<string> onFailed) {

        if (info == null) {
            onFailed?.Invoke("マスターデータ情報がnullです。");
            return false;
        }

        if (string.IsNullOrWhiteSpace(info.BaseUrl)) {
            onFailed?.Invoke($"BaseUrlが空です。Key:{info.Key}");
            return false;
        }

        if (string.IsNullOrWhiteSpace(info.SheetName)) {
            onFailed?.Invoke($"シート名が空です。Key:{info.Key}");
            return false;
        }

        string url = $"{info.BaseUrl}?sheet={UnityWebRequest.EscapeURL(info.SheetName)}";

        using UnityWebRequest request = UnityWebRequest.Get(url);

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();

        while (!operation.isDone) {
            await Task.Yield();
        }

        if (request.result != UnityWebRequest.Result.Success) {
            onFailed?.Invoke($"マスターデータのダウンロードに失敗しました。Key:{info.Key} Error:{request.error}");
            return false;
        }

        string json = request.downloadHandler.text;

        if (string.IsNullOrWhiteSpace(json)) {
            onFailed?.Invoke($"ダウンロードしたJSONが空です。Key:{info.Key}");
            return false;
        }

        if (json.TrimStart().StartsWith("<")) {
            onFailed?.Invoke($"JSONではなくHTMLが返されました。Apps Scriptの公開設定を確認してください。Key:{info.Key}");
            return false;
        }

        onSuccess?.Invoke(json);
        return true;
    }
}