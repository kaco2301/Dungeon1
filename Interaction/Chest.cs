using System;
using UnityEngine;
/// <summary>
/// 월드에 배치되어 상호작용 가능한 '상자' 오브젝트입니다.
/// IInteractable을 구현하며, 고유한 InventorySO의 복사본(_runtimeStash)을 소유합니다.
/// 상호작용 시, UIManager를 통해 StoragePanel을 열고
/// 패널에 상자 데이터와 InventoryMediator를 주입하는 책임을 가집니다.
/// </summary>
namespace Kaco.UI.Inventory
{
    [RequireComponent(typeof(AudioSource), typeof(Animation))]
    public class Chest : MonoBehaviour, IInteractable
    {
        [Header("Data Template")]
        [SerializeField]
        private InventorySO stashTemplateSO;
        private InventorySO _runtimeStash;

        [SerializeField]
        private InventoryMediator _mediator;

        public float HoldDuration => 3f;

        public event Action<IInteractable> OnRemoved;

        private void Awake()
        {
            _runtimeStash = Instantiate(stashTemplateSO);
            _runtimeStash.Initialize();
        }

        public InteractableData GetData()
        {
            return new InteractableData
            {
                InteractType = Define.InteractionType.Hold,
                UIType = Define.InteractionUIType.Prompt,
                InteractionText = "To Open"
            };
        }

        public bool Interact(PlayerInteractor interactor)
        {
            if (_mediator == null)
            {
                Debug.LogError("InteractionController 참조가 없습니다.");
                return false;
            }

            var storagePanel = UIManager.Instance.ShowChestPanel();

            if (storagePanel != null)
            {
                // 3. 패널에 상자 데이터와 Mediator 주입
                storagePanel.Initialize(_runtimeStash, _mediator);
                Debug.Log("Chest Panel Initialized");

                return true; // 상호작용이 '시작'되었음을 알림
            }
            else
            {
                Debug.LogError("StoragePanel을 여는 데 실패했습니다.");
                return false;
            }
        }

        public bool IsAvailable()
        {
            return true;
        }
    }
}
