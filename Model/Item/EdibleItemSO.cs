using JetBrains.Annotations;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//섭취형 능력치 아이템 SO
namespace Kaco.UI.Inventory
{
    [CreateAssetMenu(menuName = "ItemSO/EdibleItemSO", fileName ="EdibleItem")]
    public class EdibleItemSO : ItemSO, IDestroyableItem, IItemAction, IHasDisplayableModifiers
    {
        [SerializeField]
        private List<EffectData> modifiersData = new List<EffectData>();

        public string ActionName => "Consume";

        [field: SerializeField]
        public AudioClip actionSFX { get; private set; }

        public List<DisplayableModifier> GetModifiersForDisplay()
        {
            var displayList = new List<DisplayableModifier>();
            if (modifiersData == null) return displayList;

            foreach (var effectData in modifiersData)
            {
                if (effectData.effect == null) continue;
                displayList.Add(new DisplayableModifier
                {
                    Icon = effectData.effect.Icon,
                    DisplayText = $"+{effectData.value} {effectData.effect.EffectName}"
                });
            }
            return displayList;
        }

        public bool PerformAction(GameObject character, List<ItemParameter> itemState = null)
        {
            foreach(EffectData data in modifiersData)
            {
                data.effect.ExecuteEffect(character, data.value);
            }
            return true;
        }
    }

    public interface IItemAction
    {
        public string ActionName { get; }
        public AudioClip actionSFX { get; }
        bool PerformAction(GameObject character, List<ItemParameter> itemState);
    }

    [System.Serializable]
    public class EffectData
    {
        public ConsumableEffectSO effect;
        public float value;
    }
}

