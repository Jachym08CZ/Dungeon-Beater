using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryScreen : MonoBehaviour
{
    [SerializeField] SimplifiedFPSController _playercontroller;
    InputAction _openInventory;
    //InputAction _AltClose;
    [SerializeField] GameObject _inventory;
    [SerializeField] InventoryController _inventoryController;

    [SerializeField] GameObject _equipmentInventory;
    [SerializeField] GameObject _containerInventory;

    [SerializeField] InventoryUi _inventoryUi;
    [SerializeField] TMP_Text _containerName;

    [Header("Shop")]
    [SerializeField] private GameObject _shopInventory;
    [SerializeField] private InventoryUi _shopUi;
    [SerializeField] private TMP_Text _shopName;
    [SerializeField] private TMP_Text _shopPrompt;

    private void Awake()
    {
        _openInventory = InputSystem.actions.FindAction("OpenInventory");
        //_AltClose = InputSystem.actions.FindAction("Interact"); -- musí se vypnout raycast, zavøeto a pak to hned otevøe
    }

    private void Start()
    {
        _inventoryController.OnContainerOpened += HandleContainerOpened;
        _inventoryController.OnContainerClosed += HandleContainerClosed;
        _inventoryController.OnNotEnoughCash += ShowNegativePrompt;
        CloseAll();
    }
    private void Update()
    {
        if (_openInventory.WasPressedThisFrame())
        {
            if (_inventory.activeSelf || _containerInventory.activeSelf || _shopInventory.activeSelf)
            {
                CloseAll();
            }
            else
            {
                OpenInventory();
            }
        }
    }
    void OpenInventory()
    {
        _playercontroller.enabled = false;
        _inventory.SetActive(true);
    }

    private void HandleContainerOpened(Container container)
    {
        _inventory.SetActive(false);
        _containerInventory.SetActive(false);
        _shopInventory.SetActive(false);

        if (container.IsShop)
        {
            _shopName.text = container.Name;
            _shopUi.SetInventory(container.Inventory);
            _shopInventory.SetActive(true);
            _shopPrompt.alpha = 0f;
        }
        else
        {
            _inventoryUi.SetInventory(container.Inventory);
            _containerName.text = container.Name;
            _containerInventory.SetActive(true);
        }

        _playercontroller.enabled = false;
    }

    private void HandleContainerClosed()
    {
        _containerInventory.SetActive(false);
        _shopInventory.SetActive(false);
    }
    private void CloseAll()
    {
        _inventoryController.CloseContainer();
        _inventory.SetActive(false);
        HandleContainerClosed();
        _playercontroller.enabled = true;
    }
    private void ShowNegativePrompt()
    {
        _shopPrompt.text = "Not Enough Money!";
        _shopPrompt.color = Color.red;
        _shopPrompt.GetComponent<CanvasRenderer>().SetAlpha(1f);
        _shopPrompt.CrossFadeAlpha(0, 2f, false);
    }
    private void OnDestroy()
    {
        _inventoryController.OnContainerOpened -= HandleContainerOpened;
        _inventoryController.OnContainerClosed -= HandleContainerClosed;
        _inventoryController.OnNotEnoughCash -= ShowNegativePrompt;
    }
}
