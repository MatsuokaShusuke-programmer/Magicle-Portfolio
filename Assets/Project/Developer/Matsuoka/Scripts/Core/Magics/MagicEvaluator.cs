using System.Collections.Generic;
using UnityEngine;

public class MagicEvaluator:PersistentSingleton<MagicEvaluator>
{
    [Header("許容ミス回数")]
    [SerializeField] int _maxMistakeCount = 2;

    BattleManager _battleManager;
    int[] _spellProgress;
    int[] _mistakeCount;
    List<Spell> _inputHistory = new List<Spell>();
    int _lastLIndex = -1;
    int _lastRIndex = -1;

    void Start()
    {
        _battleManager=BattleManager.Ins;
    }

    // BattleManager.Start()のDrawFromDeck()後に呼ぶ
    public void Initialize()
    {
        _inputHistory=new List<Spell>();
        _lastLIndex=-1;
        _lastRIndex=-1;
        // HandCardsのCountではなく固定4
        _spellProgress=new int[4];
        _mistakeCount=new int[4];

    }

    public void AddInput(Spell spell)
    {
        _inputHistory.Add(spell);
        if(spell.IsLeft) _lastLIndex=_inputHistory.Count-1;
        else _lastRIndex=_inputHistory.Count-1;
        EvaluateMagic(spell);
    }

    public void UpgradeInput(bool isLeft)
    {
        int targetIndex = isLeft ? _lastLIndex : _lastRIndex;
        if(targetIndex<0||targetIndex>=_inputHistory.Count) return;
        Spell targetSpell = _inputHistory[targetIndex];
        if(targetSpell.IsStrong) return;
        targetSpell.IsStrong=true;
        _inputHistory[targetIndex]=targetSpell;
        EvaluateMagic(targetSpell);
    }

    void EvaluateMagic(Spell latestSpell)
    {
        if(_spellProgress==null)
        {
            Debug.LogWarning("EvaluateMagic: _spellProgress がまだ初期化されていません");
            return;
        }

        var handCards = PlayerInventory.Instance.HandCards;
        for(int i = 0;i<handCards.Count;i++)
        {
            Debug.Log($"EvaluateMagic i={i}, handCards[i]={handCards[i]?.DisplayName??"null"}, progress={_spellProgress[i]}");

            if(handCards[i]==null) continue; // ←追加
            Spell[] spells = handCards[i].Spells;
            int progress = _spellProgress[i];
            if(progress>=spells.Length) continue;

            if(IsSameSpell(latestSpell,spells[progress]))
            {
                _spellProgress[i]++;
                TorchManager.Ins.LightUpTorch(i,latestSpell.Direction);

                if(_spellProgress[i]>=spells.Length)
                {
                    Debugger.Log($"<color=yellow>魔法発動!:{handCards[i].DisplayName}</color>");
                    // 先にリセット
                    _spellProgress[i]=0;
                    _mistakeCount[i]=0;
                    TorchManager.Ins.ClearCardTorches(i);

                    SoundManager.Ins.PlayOneShotSE(handCards[i].CardId);


                    // 最後にカード使用（HandCardsが変わるのでここで呼ぶ）
                    _battleManager.PlayerUseCard(i);
                }
            }
            else
            {
                for(int j = 0;j<progress;j++)
                {
                    if(IsSameSpell(latestSpell,spells[j]))
                    {
                        _mistakeCount[i]++;
                        if(_mistakeCount[i]>_maxMistakeCount)
                        {
                            _spellProgress[i]=0;
                            _mistakeCount[i]=0;
                            TorchManager.Ins.ClearCardTorches(i);
                        }
                        break;
                    }
                }
            }
        }

        TorchManager.Ins.UpdateHints();
    }

    public bool IsLatestInputValidForCard(CardData card)
    {
        var handCards = PlayerInventory.Instance.HandCards;
        int cardIndex = handCards.IndexOf(card);
        if(cardIndex<0||cardIndex>=_spellProgress.Length) return false;
        return _spellProgress[cardIndex]>0;
    }

    bool IsSameSpell(Spell input,Spell recipe)
    {
        if(input.IsLeft!=recipe.IsLeft) return false;
        if(input.Direction!=recipe.Direction) return false;
        if(!input.IsStrong&&recipe.IsStrong) return false;
        return true;
    }

    public int GetProgress(int index)
    {
        if(_spellProgress==null||index>=_spellProgress.Length) return 0;
        return _spellProgress[index];
    }
}