/// <summary>
/// タイプ相性を管理するクラス
/// </summary>
public static class TypeEffectiveness {
    /// <summary>
    /// タイプ相性倍率を取得する
    /// </summary>
    public static float GetMultiplier(
        Define.Type attackType,
        Define.Type defenseType) {

        if (attackType == Define.Type.Fire) {
            if (defenseType == Define.Type.Grass) {
                return 2f;
            }

            if (defenseType == Define.Type.Fire ||
                defenseType == Define.Type.Water) {
                return 0.5f;
            }
        }

        if (attackType == Define.Type.Water) {
            if (defenseType == Define.Type.Fire) {
                return 2f;
            }

            if (defenseType == Define.Type.Water ||
                defenseType == Define.Type.Grass) {
                return 0.5f;
            }
        }

        if (attackType == Define.Type.Grass) {
            if (defenseType == Define.Type.Water) {
                return 2f;
            }

            if (defenseType == Define.Type.Fire ||
                defenseType == Define.Type.Grass) {
                return 0.5f;
            }
        }

        if (attackType == Define.Type.Electric) {
            if (defenseType == Define.Type.Water) {
                return 2f;
            }

            if (defenseType == Define.Type.Electric ||
                defenseType == Define.Type.Grass) {
                return 0.5f;
            }
        }

        return 1f;
    }
}