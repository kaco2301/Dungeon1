using UnityEngine;

namespace Kaco.UI.Inventory
{
    public abstract class ConsumableEffectSO : ScriptableObject
    {
        [Header("UI Display Info")]
        public Sprite Icon; // (예: 하트 아이콘)
        public string EffectName; // (예: "HP")
        /// <summary>
        /// 아이템 사용 시 효과를 실행합니다.
        /// </summary>
        /// <param name="user">아이템을 사용한 캐릭터</param>
        /// <param name="value">적용할 값</param>
        public abstract void ExecuteEffect(GameObject user, float value);
    }
}
    