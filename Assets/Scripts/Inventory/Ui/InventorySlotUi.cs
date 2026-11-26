using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUi : MonoBehaviour
{
    [SerializeField] private Image _iconImage;

    [SerializeField] private TMP_Text _nametext;
    [SerializeField] private GameObject _dropButton;
    [SerializeField] private TMP_Text _priceText;

    private Item item;

    private InventoryUi owner;

    public void Setup(Item item, InventoryUi owner, bool showDropButton, int price)
    {
        this.item = item;
        this.owner = owner;
        _iconImage.sprite = item.Icon;
        _nametext.text = item.name;
        _dropButton.SetActive(showDropButton);
        _priceText.text = price+"";
    }

    public void HandleClick()
    {
        owner.HandleSlotClicked(item);
    }

    public void HandleDropClick()
    {
        owner.HandleDropClicked(item);
    }    
}
