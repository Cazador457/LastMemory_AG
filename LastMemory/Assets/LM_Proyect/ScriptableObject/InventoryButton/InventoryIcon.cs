using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryIcon : MonoBehaviour
{
    [SerializeField] private InventoryUI Inventory;
    [SerializeField] private int _buttonValue;
    [SerializeField] private ItemData _item;
    [SerializeField] private Button _iconButtonRefresh;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TextMeshProUGUI _IconAmount;
    [SerializeField] private Button _IconButtonFarm;

    private void Awake()
    {
        _iconButtonRefresh = GetComponent<Button>();
        _iconImage = GetComponent<Image>();
        _IconAmount = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        _IconButtonFarm = transform.GetChild(1).GetComponent<Button>();
    }
    void Start()
    {
        
        _iconImage.sprite = _item.Icon;
        _IconAmount.text = _item.Amount.ToString();
    }
    public void OnEnable()
    {
        _iconButtonRefresh.onClick.AddListener(Icon);
        _IconButtonFarm.onClick.AddListener(Farm);
    }
    public void OnDisable()
    {
        _iconButtonRefresh.onClick.RemoveListener(Icon);
        _IconButtonFarm.onClick.RemoveListener(Farm);
    }

    public void Icon()
    {
        Inventory.ItemSelect = _buttonValue;
        Inventory.RefreshUI();
        Debug.Log("InfoUpdate");
    }
    public void UseItem()
    {
        if (_item == null || _item.Amount <= 0)
            return;

        if (_item.CurrentResource == Category.Farm_Resources)
        {
            Farm();
        }
        else
        {
            Place();
        }
    }
    public void Farm()
    {
        if (!Inventory.CanPlant || _item ==null)
            return;
        if (_item.CurrentResource != Category.Farm_Resources)
            return;
        if (_item.Amount <= 0)
            return;
        if (Inventory.SlotTerrain < 0 || Inventory.SlotTerrain >= Inventory.FarmTerrain.Length)
            return;
        SlotFarm planted = Inventory.FarmTerrain[Inventory.SlotTerrain].GetComponent<SlotFarm>();

        if (planted == null)
            return;

        if (planted.Planting(_item.Tag))
        {
            _item.Amount--;
            _IconAmount.text = _item.Amount.ToString();
            Inventory.RefreshUI();
            Debug.Log("Plantando");
        }
    }
    public void Place()
    {
        if (_item == null || _item.Amount <= 0)
        return;

        if (Inventory.CurrentAltarSlot == null)
        return;

        /*if (Inventory.CurrentAltarSlot.PlaceItem(_item))
        {
            _IconAmount.text = _item.Amount.ToString();
            Inventory.RefreshUI();

            Debug.Log("Objeto colocado en el altar");
        }*/
    }
}
