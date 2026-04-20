using UnityEngine;
using System;

public class EffectManager : SceneSingleton<EffectManager>
{
    [Serializable]
    public struct CardEffect
    {
        public CardType CardType;
        public int CardID;
        public GameObject ParticlePrefab;
    }

    [SerializeField] private CardEffect[] _cardEffects;

    public void PlayEffect(CardType cardType, int cardID, Vector3 position)
    {
        foreach(var effect in _cardEffects)
        {
            if(effect.CardID != 0 && effect.CardID == cardID)
            {
                SpawnEffect(effect.ParticlePrefab, position);

                return;
            }
        }

        foreach(var effect in _cardEffects)
        {
            if(effect.CardType == cardType)
            {
                SpawnEffect(effect.ParticlePrefab, position);

                return;
            }
        }
    }

    private static void SpawnEffect(GameObject prefab, Vector3 position)
    {
        var spawnPosition = new Vector3(position.x, position.y, position.z - 1.0f);

        Instantiate(prefab, spawnPosition, Quaternion.identity);
    }
}
