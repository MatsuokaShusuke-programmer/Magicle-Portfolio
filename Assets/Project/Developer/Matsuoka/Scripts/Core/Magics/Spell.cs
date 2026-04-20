using System;
using UnityEngine;

/// <summary>
///ô•¶
/// </summary>
[Serializable]
public struct Spell
{
    public bool IsLeft;
    public Direction8Way Direction;
    public bool IsStrong;

    /// <summary>
    /// ‰Šú‰»
    /// </summary>
    public Spell(bool isL,Direction8Way direction,bool isStr)
    {
        IsLeft=isL;
        Direction=direction;
        IsStrong=isStr;
    }
}
