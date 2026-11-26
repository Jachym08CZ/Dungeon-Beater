using UnityEngine;

[RequireComponent(typeof(Inventory))]
public class Container : MonoBehaviour, IInteractable
{
    [Header("Container")]
    private Inventory _inventory;
    [SerializeField] private string _name;
    public Inventory Inventory { get { return _inventory; } }
    public string Name { get { return _name; }}

    [Header("Store")]
    [SerializeField] private bool _isShop;
    [SerializeField] private float _sellMultiplier = 0.75f;

    public bool IsShop {get { return _isShop; } }
    public float SellMultiplier { get { return _sellMultiplier; } }

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
    }
    public string GetPrompt()
    {
        if (_isShop)
        {
        return $"Press E to trade with {Name} shopkeeper";
        }
        else
        {
            return $"Press E to Open {Name}";
        }
    }

    public void Interact(GameObject player)
    {
        player.GetComponent<InventoryController>().OpenContainer(this);
    }
}
