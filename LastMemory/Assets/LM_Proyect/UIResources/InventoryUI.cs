using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private RavenInputActions RavenInput;
    [SerializeField] private GameObject UI;

    [Header("InventoryObjects")]
    [SerializeField] private ItemData[] AltarItems;
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _amount;
    [SerializeField] private TextMeshProUGUI _description;
    public int ItemSelect = 0;
    public GameObject[] FarmTerrain;
    public int SlotTerrain;
    public int CurrentAltarSlot;
    public bool CanPlant = false;

    public void OnEnable()
    {
        RavenInput.InventoryPerformed += InventoryActive;
        RefreshUI();
    }
    public void OnDisable()
    {
        RavenInput.InventoryPerformed -= InventoryActive;
    }
    public void InventoryActive()
    {
        bool IsOpen= !UI.activeSelf;
        UI.SetActive(IsOpen);
        if (IsOpen)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
    public void RefreshUI()
    {
        if (AltarItems == null || AltarItems.Length == 0)
            return;

        _name.text = AltarItems[ItemSelect].ID;
        _icon.sprite = AltarItems[ItemSelect].Icon;
        _amount.text = AltarItems[ItemSelect].Amount.ToString();
        _description.text = AltarItems[ItemSelect].Description;
    }
    public bool AddItem(ItemData item, int quantity)
    {
        if (item == null || quantity <= 0)
            return false;

        // Buscar si el recurso ya existe en el inventario
        foreach (ItemData inventoryItem in AltarItems)
        {
            if (inventoryItem == item)
            {
                inventoryItem.Amount += quantity;

                if (AltarItems[ItemSelect] == inventoryItem)
                    RefreshUI();

                Debug.Log($"Se agregaron {quantity} unidades de {item.ID}");

                return true;
            }
        }

        Debug.LogWarning($"El objeto {item.ID} no existe en AltarItems");
        return false;
    }
}
