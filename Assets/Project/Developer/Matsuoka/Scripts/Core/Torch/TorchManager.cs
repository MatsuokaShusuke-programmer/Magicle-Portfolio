using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TorchManager:SceneSingleton<TorchManager>
{
    [SerializeField] RectTransform[] _cardPanels;

    [Header("カードパネルのアンカー位置")]
    [SerializeField] RectTransform[] _anchorPanels; // ← 追加。Inspectorで4つアタッチ

    [Header("Sprites")]
    [SerializeField] Sprite _off;
    [SerializeField] Sprite _on;
    [SerializeField] Sprite _offStrong;
    [SerializeField] Sprite _onStrong;

    [Header("溜める時間")]
    [SerializeField] float _chargeTime = 1;

    [Header("カード引きアニメーション")]
    [SerializeField] float _cardSlideDistance = 600f;
    [SerializeField] float _cardSlideDuration = 0.4f;
    [SerializeField] float _cardSlideInterval = 0.1f;

    [Header("カード使用アニメーション")]
    [SerializeField] float _cardFadeOutDistance = 200f;
    [SerializeField] float _cardFadeOutDuration = 0.3f;

    [Header("属性ビジュアル")]
    [SerializeField] CardTypeVisualSO _cardTypeVisual;

    InputManager _inputManager;
    MagicEvaluator _magicEvaluator;

    Dictionary<Direction8Way,CardTorchInfo>[] _torchMaps;

    Direction8Way _lastStickDirL = Direction8Way.Neutral;
    Direction8Way _lastStickDirR = Direction8Way.Neutral;

    int _lStickCount = 0;
    int _rStickCount = 0;

    float _lStayTime = 0;
    float _rStayTime = 0;

    [Header("ヒントの色")]
    [SerializeField] Color _hintColor = new Color(1f,0.2f,0.2f); // 赤系
    [SerializeField] float _hintDuration = 0.5f;

    void Start()
    {
        _inputManager=InputManager.Ins;
        _magicEvaluator=MagicEvaluator.Ins;

        if(_cardTypeVisual==null)
            _cardTypeVisual=Resources.Load<CardTypeVisualSO>("CardTypeVisualSO");
    }

    public void Initialize()
    {
        InitUI();
    }

    void Update()
    {
        MagicCheck();
    }

    void MagicCheck()
    {
        if(SceneLoadingSystem.Instance!=null&&SceneLoadingSystem.Instance.IsLoading) return; // ← 追加
        UpdateStickInput(true);
        UpdateStickInput(false);
    }

    void UpdateStickInput(bool isLeft)
    {
        Direction8Way currentDir
            = isLeft ?
            _inputManager.CurrentLeftStickDirection8Way :
            _inputManager.CurrentRightStickDirection8Way;

        ref Direction8Way lastDir
            = ref (isLeft ? ref _lastStickDirL : ref _lastStickDirR);

        ref float stayTime = ref (isLeft ? ref _lStayTime : ref _rStayTime);
        ref int stickCount = ref (isLeft ? ref _lStickCount : ref _rStickCount);

        if(currentDir==lastDir)
        {
            stayTime+=Time.deltaTime;
            if(stayTime<_chargeTime) return;
            _magicEvaluator.UpgradeInput(isLeft);
            return;
        }

        lastDir=currentDir;
        stayTime=0;
        _magicEvaluator.AddInput(new Spell(isLeft,currentDir,false));
        stickCount++;
    }

    void InitUI()
    {
        var handCards = PlayerInventory.Instance.HandCards;
        _torchMaps=new Dictionary<Direction8Way,CardTorchInfo>[4];

        for(int i = 0;i<4;i++)
        {
            _torchMaps[i]=new Dictionary<Direction8Way,CardTorchInfo>();
            if(handCards[i]==null) continue;
            CardVisualBuilder.Build(
                _cardPanels[i],handCards[i],_cardTypeVisual,
                _off,_on,_offStrong,_onStrong,
                out _torchMaps[i]
            );
        }
        StartCoroutine(PlayDrawAnimation());
        StartCoroutine(ShowHintsAfterDraw());
    }

    IEnumerator PlayDrawAnimation()
    {
        for(int i = 0;i<_cardPanels.Length;i++)
        {
            SlideInPanel(_cardPanels[i],i); // ← i追加
            yield return new WaitForSeconds(_cardSlideInterval);
        }

        yield return new WaitForSeconds(_cardSlideDuration);
    }

    void SlideInPanel(RectTransform panel,int index) // ← index追加
    {
        Vector2 targetPos = _anchorPanels[index].anchoredPosition; // ← アンカーから取得
        panel.anchoredPosition=targetPos+new Vector2(0,-_cardSlideDistance);
        panel.DOAnchorPos(targetPos,_cardSlideDuration).SetEase(Ease.OutQuart);
    }

    public void LightUpTorch(int cardIndex,Direction8Way direction)
    {
        Debug.Log($"LightUpTorch: cardIndex={cardIndex}, direction={direction}, torchMapsLength={_torchMaps.Length}");
        if(cardIndex<0||cardIndex>=_torchMaps.Length)
        {
            Debug.Log("→ インデックス範囲外でreturn");
            return;
        }
        if(_torchMaps[cardIndex].TryGetValue(direction,out var torch))
        {
            Debug.Log("→ トーチ発見、点灯");
            torch.LightUp();
        }
        else
        {
            Debug.Log($"→ torchMapにdirectionなし。Map内のkey数={_torchMaps[cardIndex].Count}");
        }
    }

    public void ClearAllTorches()
    {
        foreach(var map in _torchMaps)
            foreach(var torch in map.Values)
                torch.LightOff();
    }

    public void PlayCardUseAnimation(int cardIndex)
    {
        if(cardIndex<0||cardIndex>=_cardPanels.Length) return;
        _torchMaps[cardIndex]=new Dictionary<Direction8Way,CardTorchInfo>();
        StartCoroutine(FadeOutPanel(_cardPanels[cardIndex],cardIndex));
    }

    IEnumerator FadeOutPanel(RectTransform panel,int cardIndex)
    {
        var images = panel.GetComponentsInChildren<Image>();
        Vector2 currentPos = _anchorPanels[cardIndex].anchoredPosition; // ← アンカーから取得

        panel.DOAnchorPos(currentPos+new Vector2(0,_cardFadeOutDistance),_cardFadeOutDuration)
             .SetEase(Ease.InQuart);

        foreach(var image in images)
            image.DOFade(0f,_cardFadeOutDuration);

        yield return new WaitForSeconds(_cardFadeOutDuration);

        foreach(Transform child in panel)
            Destroy(child.gameObject);

        panel.anchoredPosition=currentPos;
    }

    public void RefreshCardPanel(int cardIndex)
    {
        if(cardIndex<0||cardIndex>=_cardPanels.Length) return;
        StartCoroutine(RefreshAfterFade(cardIndex));
    }

    IEnumerator RefreshAfterFade(int cardIndex)
    {
        yield return new WaitForSeconds(_cardFadeOutDuration);

        // シーン遷移中やTorchManagerが破棄されていたら止める
        if(this==null) yield break;

        var panel = _cardPanels[cardIndex];
        var handCards = PlayerInventory.Instance.HandCards;
        if(handCards==null) yield break;
        if(cardIndex>=handCards.Count) yield break;
        if(handCards[cardIndex]==null) yield break;

        CardVisualBuilder.Build(
            panel,
            handCards[cardIndex],
            _cardTypeVisual,
            _off,_on,_offStrong,_onStrong,
            out _torchMaps[cardIndex]
        );

        SlideInPanel(panel,cardIndex);
        ClearCardTorches(cardIndex);
    }

    public void StartRefillSequence(float waitTime)
    {
        PlayerView.Ins?.PlayReloadAnimation(waitTime);
        StartCoroutine(RefillSequenceCoroutine(waitTime));
    }

    IEnumerator RefillSequenceCoroutine(float waitTime)
    {
        yield return new WaitForSeconds(_cardFadeOutDuration+waitTime);
        PlayerInventory.Instance.OnRefillComplete();
    }

    public void RebuildAllPanels()
    {
        var handCards = PlayerInventory.Instance.HandCards;
        _torchMaps=new Dictionary<Direction8Way,CardTorchInfo>[4];

        for(int i = 0;i<4;i++)
        {
            foreach(Transform child in _cardPanels[i])
                Destroy(child.gameObject);

            // ↓ Destroy直後に即座に画面外へ飛ばす
            _cardPanels[i].anchoredPosition=_anchorPanels[i].anchoredPosition+new Vector2(0,-_cardSlideDistance);

            _torchMaps[i]=new Dictionary<Direction8Way,CardTorchInfo>();
            if(handCards[i]==null) continue;

            CardVisualBuilder.Build(
                _cardPanels[i],
                handCards[i],
                _cardTypeVisual,
                _off,_on,_offStrong,_onStrong,
                out _torchMaps[i]
            );
        }

        StartCoroutine(RebuildDrawAnimation());
    }

    IEnumerator RebuildDrawAnimation()
    {
        for(int i = 0;i<_cardPanels.Length;i++)
        {
            SlideInPanel(_cardPanels[i],i); // ← i追加
            yield return new WaitForSeconds(_cardSlideInterval);
        }

        yield return new WaitForSeconds(_cardSlideDuration);
    }

    public void ClearCardTorches(int cardIndex)
    {
        if(cardIndex<0||cardIndex>=_torchMaps.Length) return;
        foreach(var torch in _torchMaps[cardIndex].Values)
            torch.LightOff();
    }

    public void UpdateHints()
    {
        var handCards = PlayerInventory.Instance.HandCards;

        for(int i = 0;i<4;i++)
        {
            if(handCards[i]==null) continue;
            if(_torchMaps[i]==null) continue;

            // 全トーチのヒントをまず止める
            foreach(var torch in _torchMaps[i].Values)
                torch.StopHint();

            // 次のコマンドのトーチだけ点滅
            int progress = MagicEvaluator.Ins.GetProgress(i);
            var spells = handCards[i].Spells;
            if(progress>=spells.Length) continue;

            var nextDirection = spells[progress].Direction;
            if(_torchMaps[i].TryGetValue(nextDirection,out var torch2))
                torch2.StartHint(_hintColor,_hintDuration);
        }
    }

    IEnumerator ShowHintsAfterDraw()
    {
        // アニメーション完了後にヒント表示
        yield return new WaitForSeconds(_cardSlideDuration+_cardSlideInterval*4);
        UpdateHints();
    }
}