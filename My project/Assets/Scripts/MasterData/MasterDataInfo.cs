/// <summary>
/// マスターデータ1件分の定義情報。
/// </summary>
public sealed class MasterDataInfo {
    /// <summary>
    /// マスターデータ識別キー。
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// スプレッドシート内のシート名。
    /// </summary>
    public string SheetName { get; }

    /// <summary>
    /// 保存するJSONファイル名。
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// Apps ScriptのWebアプリURL。
    /// </summary>
    public string BaseUrl { get; }

    /// <summary>
    /// マスターデータ情報を生成する。
    /// </summary>
    public MasterDataInfo(
        string key,
        string sheetName,
        string fileName,
        string baseUrl) {
        Key = key;
        SheetName = sheetName;
        FileName = fileName;
        BaseUrl = baseUrl;
    }
}