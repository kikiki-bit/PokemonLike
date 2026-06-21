using System.Collections.Generic;

/// <summary>
/// Listから初期化できるマスターデータManager
/// </summary>
public interface IMasterDataListInitializer<TData> {
    /// <summary>
    /// マスターデータ一覧を初期化する
    /// </summary>
    bool Initialize(List<TData> sourceList);
}