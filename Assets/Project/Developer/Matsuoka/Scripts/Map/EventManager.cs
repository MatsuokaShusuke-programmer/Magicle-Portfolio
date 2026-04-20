using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class EventManager:MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI _messageText;

    // ---インスタンス---
    MapController _mapController;
    Player _player;
    PlayerInventory _playerInventory;

    // ---キャッシュ---
    EventSO _eventSO;
    int _currentMessageIndex = 0;

    // フェーズ定数
    // 0: Message1
    // 1: Message2（カード名入り・カード消費）
    // 2: Message3
    // 3: Message4
    // 4: 報酬内訳表示 → 2秒後に自動遷移

    void Start()
    {
        SetIns();
        SetupEventData();
    }

    void Update()
    {
        // デバッグ用キーボード or コントローラーのSouthボタン
        if(Input.GetKeyDown(KeyCode.X)||InputManager.Ins.IsSouthButtonDown)
        {
            NextMessage();
        }
    }

    void SetIns()
    {
        _mapController=MapController.Ins;
        _player=PlayerManager.Ins.Player;
        _playerInventory=PlayerInventory.Instance;
    }

    void SetupEventData()
    {
        _eventSO=_mapController.CurrentNode.EventData;
        _messageText.text=_eventSO.Message1;
    }

    /// <summary>
    /// Xボタンで次のフェーズへ進む
    /// </summary>
    async void NextMessage()
    {
        _currentMessageIndex++;

        switch(_currentMessageIndex)
        {
            case 1:
                // カードを消費してMessage2のカード名を差し込む
                _playerInventory.TryLoseRandomCard(out CardData lostCard);
                _messageText.text=_eventSO.Message2
                    .Replace("{cardName}",lostCard!=null ? lostCard.DisplayName : "魔法");
                break;

            case 2:
                _messageText.text=_eventSO.Message3;
                break;

            case 3:
                _messageText.text=_eventSO.Message4;
                break;

            case 4:
                // 報酬を付与して内訳を表示 → 2秒後にマップへ
                _messageText.text=BuildRewardMessage();
                await System.Threading.Tasks.Task.Delay(2000);
                await _mapController.ReturnToMapAsync();
                break;
        }
    }

    /// <summary>
    /// 報酬をランダムに2つ選んで実行し、結果メッセージを返す
    /// </summary>
    string BuildRewardMessage()
    {
        List<(Action action, Func<string> getMessage)> rewardPool = new()
        {
            (
                () => _player.GetExp(_eventSO.RewardExp),
                () => "大量の経験値を手に入れた。"
            ),
            (
                () => _player.ReceiveHeal(_player.MaxHp),
                () => "HPが全回復した。"
            ),
            (
                () =>
                {
                    foreach (CardData card in _eventSO.RewardCards)
                        _playerInventory.AddCardData(card);
                },
                () =>
                {
                    string cardNames = string.Join("」、「",
                        _eventSO.RewardCards.Select(c => c.DisplayName));
                    return $"「{cardNames}」を手に入れた。";
                }
            ),
        };

        var selected = rewardPool.OrderBy(_ => UnityEngine.Random.value).Take(2).ToList();

        // 報酬を実行
        foreach(var reward in selected) reward.action();

        // メッセージをまとめて返す
        StringBuilder sb = new();
        foreach(var reward in selected) sb.AppendLine(reward.getMessage());
        return sb.ToString().TrimEnd();
    }
}