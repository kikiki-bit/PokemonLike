using System.Collections.Generic;

/// <summary>
/// マスターデータ関連の定義
/// </summary>
public static class MasterDataDefine {
    /// <summary>
    /// マスターデータJSONの保存先
    /// </summary>
    public const string SaveFolder = "Assets/Resources/MasterData";

    /// <summary>
    /// パチモンステータスマスターデータのキー
    /// </summary>
    public const string PatimonStatusKey = "PatimonStatus";

    /// <summary>
    /// 技マスターデータのキー
    /// </summary>
    public const string MoveKey = "Move";

    /// <summary>
    /// パチモンステータスマスターデータ用AppsScriptURL
    /// </summary>
    private const string PatimonStatusBaseUrl = "https://script.google.com/macros/s/AKfycbxZtE-ZrBTe57AO2v2wUMhZM_ShjrUqviMRtUHG3daQb2nwobX5H5eNEPGU_rHefj7t/exec";

    /// <summary>
    /// 技マスターデータ用AppsScriptURL
    /// </summary>
    private const string MoveBaseUrl = "https://script.google.com/macros/s/AKfycby7UhpsS3VhKOL4hH5UiveOESWovl1UNQYxbzAnehoHze3ztF3M3Bt1tkYYN9SYnq-6ow/exec";

    /// <summary>
    /// マスターデータ定義一覧。
    /// </summary>
    public static readonly IReadOnlyList<MasterDataInfo> MasterDataInfos =
        new List<MasterDataInfo> {
            new MasterDataInfo(
                PatimonStatusKey,
                "PatimonData",
                "PatimonData",
                PatimonStatusBaseUrl),

            new MasterDataInfo(
                MoveKey,
                "MoveData",
                "MoveData",
                MoveBaseUrl)
        };
}