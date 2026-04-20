using UnityEngine;

/// <summary>
/// 魔法の構成
/// </summary>
[CreateAssetMenu(
    fileName = "MagicData",menuName = "ScriptableObjects/MagicData"
)]
public class MagicRecipe:ScriptableObject
{
    [Tooltip("名前\n"+
        "プログラムでは使わない")]
    [SerializeField]
    string _name;

    [Header("呪文")]
    public Spell[] Spells
        = new Spell[] { new Spell(true,Direction8Way.Neutral,false) };

    [Header("回復か")]
    public bool IsHeal;
}
