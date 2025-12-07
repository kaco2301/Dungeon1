using Kaco.UI.Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemSO/EdibleItemSO", fileName = "EdibleItem")]
public class EdibleItemSO : ItemSO, IItemAction, IHasDisplayableModifiers
{
    [SerializeField] private List<ItemEffectData> effects = new();

    [field: SerializeField]
    public AudioClip actionSFX { get; private set; }

    public string ActionName => "Consume";

    public bool PerformAction(GameObject character, List<ItemParameter> itemState = null)
    {
        foreach (var effectData in effects)
        {
            effectData.effect.ExecuteEffect(character, effectData.value);
        }
        return true;
    }

    public List<DisplayableModifier> GetModifiersForDisplay()
    {
        List<DisplayableModifier> modifiers = new List<DisplayableModifier>();

        foreach (var effectData in effects)
        {
            if (effectData.effect == null) continue;

            modifiers.Add(new DisplayableModifier
            {
                Icon = effectData.effect.Icon,
                // 예: "HP 회복 +50" 처럼 표시
                DisplayText = $"{effectData.effect.EffectName} +{effectData.value}"
            });
        }

        return modifiers;
    }
}

[Serializable]
public struct ItemEffectData
{
    public ItemEffectSO effect; // 위에서 만든 HealEffectSO 등을 넣음
    public float value;         // 회복량 (예: 50)
}


