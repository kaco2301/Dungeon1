using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Define;

public class UI_PlayerStat : UI_Base
{
    [SerializeField] private PlayerStat playerStat;
    private Dictionary<PrimaryStats, TMP_Text> statTextDict = new Dictionary<PrimaryStats, TMP_Text>(); 
    private Dictionary<PrimaryStats, UI_StatTooltipTrigger> statTooltipDict = new Dictionary<PrimaryStats, UI_StatTooltipTrigger>();

    [Header("Derived Stats Texts")]
    [SerializeField] private TMP_Text combatPowerText;

    public override void Init()
    {
        BindChildren();
    }

    private void OnEnable()
    {
        if (playerStat != null)
        {
            playerStat.OnStatsUpdated += UpdateStatUI;
            UpdateStatUI(playerStat.CurrentStats);

            playerStat.OnCombatPowerUpdated += UpdateCombatPowerUI;
            UpdateCombatPowerUI(playerStat.CurrentCombatPower);
        }
    }

    private void OnDisable()
    {
        if (playerStat != null)
        {
            playerStat.OnStatsUpdated -= UpdateStatUI;
            playerStat.OnCombatPowerUpdated -= UpdateCombatPowerUI;
        }
    }

    private void UpdateCombatPowerUI(float newCombatPower)
    {
        if (combatPowerText)
        {
            combatPowerText.text = $"{newCombatPower:F1}";
        }

    }

    private void BindChildren()
    {
        foreach (PrimaryStats type in Enum.GetValues(typeof(PrimaryStats)))
        {
            string parentName = type.ToString();
            GameObject parentGO = Util.FindChild(gameObject, parentName, true); //

            if (parentGO != null)
            {
                TMP_Text valueText = Util.FindChild<TMP_Text>(parentGO, "Value");
                if (valueText != null)
                {
                    statTextDict[type] = valueText;
                }

                // 5. [NEW] Find the trigger on that same GameObject
                UI_StatTooltipTrigger trigger = parentGO.GetComponent<UI_StatTooltipTrigger>();
                if (trigger != null)
                {
                    statTooltipDict[type] = trigger;
                }
            }
        }
    }

    private void UpdateStatUI(Stat stat)
    {

        if (statTextDict.TryGetValue(PrimaryStats.Strength, out TMP_Text strValue))
            strValue.text = $"{stat.Strength}";

        if (statTextDict.TryGetValue(PrimaryStats.Dexterity, out TMP_Text dexValue))
            dexValue.text = $"{stat.Dexterity}";

        if (statTextDict.TryGetValue(PrimaryStats.Intelligence, out TMP_Text intValue))
            intValue.text = $"{stat.Intelligence}";

        if (statTextDict.TryGetValue(PrimaryStats.Vitality, out TMP_Text vitValue))
            vitValue.text = $"{stat.Vitality}";

        if (statTextDict.TryGetValue(PrimaryStats.Agility, out TMP_Text agiValue))
            agiValue.text = $"{stat.Agility}";

        foreach (var trigger in statTooltipDict.Values)
        {
            trigger.UpdateRuntimeStats(stat);
        }
    }

   
}
