using Kaco.UI.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum LootCategory
{
    None,
    Weapon,
    Armor,
    Potion,
    Material,
    Quest
}

[System.Serializable]
public class LootEntry
{
    public ItemSO Item;
    public float BaseWeight = 10f;
    public int minAmount = 1;
    public int maxAmount = 1;

}

[Serializable]
public struct CategoryModifier
{
    public LootCategory Category;
    [Tooltip("가중치 배수 (예: 2.0이면 확률 2배)")]
    public float Multiplier;
}

[CreateAssetMenu(menuName = "Game/Loot/Loot Table")]
public class LootTableSO : ScriptableObject
{
    public List<LootEntry> Entries = new List<LootEntry>();

    /// <summary>
    /// 지역 보정치를 받아 최종 가중치가 적용된 아이템 하나를 뽑습니다.
    /// </summary>
    public ItemSO GetItem(Dictionary<LootCategory, float> modifiers)
    {
        float totalWeight = 0f;

        // 2. 랜덤 뽑기
        float randomValue = UnityEngine.Random.Range(0, totalWeight);
        float currentWeight = 0f;

        foreach (var entry in Entries)
        {
            float multiplier = 1f;
            if (modifiers != null && modifiers.TryGetValue(entry.Item.LootCategory, out float mod))
            {
                multiplier = mod;
            }

            float effectiveWeight = entry.BaseWeight * multiplier;
            currentWeight += effectiveWeight;

            if (randomValue <= currentWeight)
            {
                return entry.Item;
            }
        }

        return null; // 예외 상황 (보통 여기 오기 전 리턴됨)
    }
}
