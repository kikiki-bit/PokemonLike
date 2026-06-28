using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

/// <summary>
/// AddressablesからSpriteを読み込むクラス
/// </summary>
public sealed class AddressableSpriteLoader {
    private readonly Dictionary<string, Sprite> spriteCache = new();

    /// <summary>
    /// Spriteを読み込む
    /// </summary>
    public async Task<bool> TryLoadSpriteAsync(string address, System.Action<Sprite> onLoaded) {

        if (string.IsNullOrWhiteSpace(address)) {
            Debug.LogError("SpriteのAddressablesアドレスが空です。");
            return false;
        }

        if (spriteCache.TryGetValue(address, out Sprite cachedSprite)) {
            onLoaded?.Invoke(cachedSprite);
            return true;
        }

        Sprite sprite;

        try {
            sprite = await Addressables.LoadAssetAsync<Sprite>(address).Task;
            Debug.Log($"Sprite読込成功 Address:{address}");
        }
        catch (System.Exception exception) {
            Debug.LogError($"Spriteの読み込みに失敗しました。Address:{address}\n{exception}");
            return false;
        }

        if (sprite == null) {
            Debug.LogError($"Spriteの読み込み結果がnullです。Address:{address}");
            return false;
        }

        spriteCache.Add(address, sprite);
        onLoaded?.Invoke(sprite);

        return true;
    }
}