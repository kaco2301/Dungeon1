using UnityEngine;

namespace Kaco.UI.Inventory
{
    [CreateAssetMenu(fileName = "HealEffect", menuName = "Stats/ItemEffect/Heal Effect")]
    public class HealEffectSO : ConsumableEffectSO
    {
        public override void ExecuteEffect(GameObject user, float value)
        {
            PlayerStat playerStat = user.GetComponent<PlayerStat>();
            if (playerStat != null)
            {
                Debug.Log($"{value}만큼 체력을 회복합니다.");
                playerStat.CurrentStats.Hp += (int)value;
                // 최대 체력을 넘지 않도록 보정
                playerStat.CurrentStats.Hp = Mathf.Clamp(playerStat.CurrentStats.Hp, 0, playerStat.CurrentStats.MaxHp);
            }
        }
    }
}