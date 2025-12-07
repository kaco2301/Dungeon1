using Kaco.InputSystem;
using Kaco.UI.Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;
using static Define;
using static UnityEngine.UI.InputField;

public interface IPanelData { }

public interface IDataPanel<T> where T : IPanelData
{
    void SetData(T data);
}

[System.Serializable]
public struct InteractionPanelEntry
{
    public InteractionUIType type;
    public UI_Interaction panel;
}
//1. Found / Lost UI 처리

//Tap/Hold UI 처리(프로그레스 바)

//Interaction 패널 표시/숨김
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Method Managers")]
    private InteractionManager _interaction;
    private PopupManager _popup;
    private ModalManager _modal;

    [SerializeField] private List<InteractionPanelEntry> interactionPanels;

    [Header("Core Systems")]
    [SerializeField] private InputReader inputReader;
    [SerializeField] private MouseFollower _mouseFollower;

    [Header("Managed Scene UI")]

    [Header("Modal Panels")]
    [SerializeField] private DialogueController _dialogueController;


    [Header("All Panels Registry")]
    [SerializeField] private List<UI_Panel> _managedPanels;
    private Dictionary<Type, UI_Panel> _panelLookup = new Dictionary<Type, UI_Panel>();
    [Header("Event Channels (Input from PlayerInteractor)")]
    [SerializeField] private EventBusSO _interactionEventBus; 
    [SerializeField] private EventBusSO _holdingEventBus;

    private InteractionStartedEventChannel _startedEvent;
    private InteractableFoundEventChannel _foundEvent;
    private InteractionLostEventChannel _lostEvent;
    private InteractionEndedEventChannel _endedEvent;

    private InteractionHoldingEventChannel holdProgressEvent;
    private InteractionHoldCanceledEventChannel holdCanceledEvent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _modal = new ModalManager();
        _popup = new PopupManager();
        _interaction = new InteractionManager(interactionPanels);

        _startedEvent = _interactionEventBus.GetChannel<InteractionStartedEventChannel>();
        _foundEvent = _interactionEventBus.GetChannel<InteractableFoundEventChannel>();
        _lostEvent = _interactionEventBus.GetChannel<InteractionLostEventChannel>();
        _endedEvent = _interactionEventBus.GetChannel<InteractionEndedEventChannel>();

        holdProgressEvent = _holdingEventBus.GetChannel<InteractionHoldingEventChannel>();
        holdCanceledEvent = _holdingEventBus.GetChannel<InteractionHoldCanceledEventChannel>();
    }

    private void OnEnable()
    {
        if (inputReader != null)
        {
            inputReader.onInventoryPerformed += ToggleCharacterUI;
            inputReader.onEscPerformed += HandleEscPressed;
        } // 1번 항목에서 수정된 핸들러

        if (_dialogueController != null)
        {
            _dialogueController.OnShowDialogueNode += HandleShowDialogue;
            _dialogueController.OnHideDialogue += HandleHideDialogue;
        }

        if (_foundEvent != null) _foundEvent.Register(_interaction.Show);
        if (_lostEvent != null) _lostEvent.Register(_interaction.Hide);
        if (holdProgressEvent != null) holdProgressEvent.Register(_interaction.UpdateFill);
        if (holdCanceledEvent != null) holdCanceledEvent.Register(_interaction.CancelFill);
        if (_startedEvent != null) _startedEvent.Register(OnInteractionStarted); 
        if (_endedEvent != null) _endedEvent.Register(HandleInteractionEnded);
    }

    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.onInventoryPerformed -= ToggleCharacterUI;
            inputReader.onEscPerformed -= HandleEscPressed;
        }
        if (_dialogueController != null)
        {
            _dialogueController.OnShowDialogueNode -= HandleShowDialogue;
            _dialogueController.OnHideDialogue -= HandleHideDialogue;
        }

        if (_foundEvent != null) _foundEvent.Unregister(_interaction.Show);
        if (_lostEvent != null) _lostEvent.Unregister(_interaction.Hide);
        if (holdProgressEvent != null) holdProgressEvent.Unregister(_interaction.UpdateFill);
        if (holdCanceledEvent != null) holdCanceledEvent.Unregister(_interaction.CancelFill);
        if (_startedEvent != null) _startedEvent.Unregister(OnInteractionStarted); 
        if (_endedEvent != null) _endedEvent.Unregister(HandleInteractionEnded);
    }

    private void Start()
    {
        _mouseFollower.Toggle(false);
        _interaction.HideAll();

        foreach (var panel in _managedPanels)
        {
            if (panel == null) continue;

            // 예: UI_Chest 타입을 키로 저장
            _panelLookup[panel.GetType()] = panel;

            // 초기화 및 숨김 처리
            panel.Hide();
        }
    }

    public void ShowMouseFollower(InventoryItem item)
    {
        if (item.IsEmpty)
            return;

        _mouseFollower.SetData(item);
        _mouseFollower.Toggle(true);
    }

    public void HideMouseFollower() => _mouseFollower.Toggle(false);

    private void HandleEscPressed()
    {
        if (_popup.Current == null) return;

        // [!!] 닫기 전에 닫히는 팝업이 무엇인지 받아옵니다. [!!]
        UI_Popup closedPopup = _popup.CloseCurrentPopup(); //

        // [!!] 닫힌 팝업이 상호작용 팝업(_chest)인지 확인합니다. [!!]
        if (closedPopup != null && closedPopup.IsInteractionPopup) //
        {
            // [!!] PlayerInteractor에게 상호작용이 끝났다고 알립니다. [!!]
            if (_endedEvent != null)
            {
                _endedEvent.RaiseEvent(); //
            }
            else
            {
                Debug.LogWarning("UIManager에 endedEvent가 할당되지 않았습니다.");
            }
        }
    }

    private void HandleInteractionEnded()
    {
        // 1. 상호작용 프롬프트 숨김
        _interaction.Hide();

        // 2. 열려있는 팝업(상자 등) 모두 닫기
        _popup.CloseAllPopup();
    }

    private void OnInteractionStarted(InteractableData data)
    {
        _interaction.Hide();
    }

    public T Show<T>() where T : UI_Panel
    {
        if (_panelLookup.TryGetValue(typeof(T), out UI_Panel panel))
        {
            // 패널의 레이어 설정(Define.UILayer)에 따라 적절한 매니저 사용
            switch (panel.layer)
            {
                case UILayer.Popup:
                    _popup.ShowPopup(panel as UI_Popup);
                    break;
                case UILayer.Modal:
                    _modal.ShowModal(panel as UI_Modal);
                    break;
                case UILayer.Scene:
                    // Scene UI(캐릭터창 등)는 단순히 토글하거나 켤 수 있음
                    // 여기서는 단순히 켜는 것으로 구현하거나, 별도 로직 추가 가능
                    if (panel is UI_Scene scenePanel)
                    {
                        if (!scenePanel.IsOpen) scenePanel.Show();
                    }
                    else
                    {
                        panel.Show();
                    }
                    break;
                default:
                    panel.Show();
                    break;
            }
            return panel as T;
        }

        Debug.LogWarning($"UIManager: {typeof(T)} 패널을 찾을 수 없습니다. _managedPanels에 등록되었는지 확인하세요.");
        return null;
    }
    public T GetPanel<T>() where T : UI_Panel
    {
        if (_panelLookup.TryGetValue(typeof(T), out UI_Panel panel))
            return panel as T;
        return null;
    }

    public UI_Chest ShowChestPanel()
    {
        return Show<UI_Chest>();
    }

    private void HandleShowDialogue(DialogueData data)
    {
        // _modal.ShowModal<DialogueData>(_dialogueUI, data); 대신:
        // 제네릭 Show 혹은 GetPanel 사용
        var dialogueUI = GetPanel<UI_Dialogue>();
        if (dialogueUI != null)
            _modal.ShowModal(dialogueUI, data);
    }

    public void ToggleCharacterUI()
    {
        // _characterUI.Toggle(); 대신:
        var charUI = GetPanel<UI_Character>();
        if (charUI != null) charUI.Toggle();
    }

    private void HandleHideDialogue()
    {
        _modal.CloseCurrentModalPanel();
        _endedEvent.RaiseEvent(); //
    }


    
}