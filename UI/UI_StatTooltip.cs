using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_StatTooltip : UI_Panel, ITooltipUI
{
    protected enum Images
    {
        StatIcon
    }

    protected enum Texts
    {
        StatName,
        Description,
        DerivedStat
    }

    private Image StatIcon => Get<Image>((int)Images.StatIcon);
    private TMP_Text StatName => Get<TMP_Text>((int)Texts.StatName);
    private TMP_Text Description => Get<TMP_Text>((int)Texts.Description);
    private TMP_Text DerivedStat => Get<TMP_Text>((int)Texts.DerivedStat);

    public Type HandledDataType => typeof(StatTooltipData);
    
    
    public override void Init()
    {
        base.Init();
        Bind<Image>(typeof(Images));
        Bind<TMP_Text>(typeof(Texts));
        Hide();
        ResetInfo();
    }


    public void SetData(object data)
    {
        if(data is StatTooltipData statData)
        {
            SetStatInfo(statData);
        }
        else
        {
            HideTooltip();
        }
    }

    public void SetStatInfo(StatTooltipData data)
    {

        if (data == null)
        {
            Debug.Log("statdata is null");
            HideTooltip();
            return;
        }

        Debug.Log("set data info");
        StatDataSO def = data.Definition; // '정의' (이름, 아이콘, 설명)
        Stat stats = data.RuntimeStats;   // '런타임' (계산된 보너스 값)

        if (StatIcon != null) StatIcon.sprite = def.icon;
        if (StatName != null) StatName.text = def.statName;
        if (Description != null) Description.text = def.description; 
        if (DerivedStat != null)
        {
            string derivedText = "";
            // StatDataSO의 statType을 기준으로 어떤 보너스 값을 표시할지 결정
            switch (def.statType)
            {
                case Define.PrimaryStats.Strength:
                    // 툴팁이 계산하지 않고, Stat 객체에 저장된 값을 읽음
                    derivedText = $"∙ 물리 피해 보너스: +{stats.PhysicalDmgBonus * 100f:F0}%";
                    break;
                case Define.PrimaryStats.Dexterity:
                    derivedText = $"∙ 공격 속도: +{stats.AttackSpeed * 100f:F0}%\n";
                    derivedText += $"∙ 행동 속도: +{stats.ActionSpeed * 100f:F0}%";
                    break;
                case Define.PrimaryStats.Intelligence:
                    derivedText = $"∙ 주문 피해: +{stats.SpellDmgBonus:F1}\n";
                    derivedText += $"∙ 최대 마나: +{stats.MaxMana:F0}";
                    break;
                case Define.PrimaryStats.Vitality:
                    derivedText = $"∙ 최대 체력: +{stats.MaxHp:F0}";
                    break;
                case Define.PrimaryStats.Agility:
                    derivedText = $"∙ 이동 속도: +{stats.MoveSpeed:F2}\n";
                    break;
            }
            DerivedStat.text = derivedText;
        }

    }

    private void ResetInfo()
    {
        if(StatIcon != null) StatIcon.sprite = null;
        if (StatName != null) StatName.text = "";
        if (Description != null) Description.text = "";
        if (DerivedStat != null) DerivedStat.text = "";
    }

    public void ShowTooltip(Vector2 screenPosition)
    {
        transform.position = screenPosition;
        base.Show();
    }

    public void HideTooltip()
    {
        base.Hide();
        ResetInfo();
    }

    
}
