using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Trade : MonoBehaviour
{
    [SerializeField] private ItemData MonsterResource;
    [SerializeField] private ItemData FarmResource;
    [SerializeField] private Image MonsterImage;
    [SerializeField] private Image FarmImage;
    [SerializeField] private int FarmRAm;
    [SerializeField] private int MonstRAm;
    [SerializeField] private InventoryUI InventUI;
    public GameObject UI;
    private void OnEnable()
    {
        Refresh();
    }
    public void ItemChange()
    {
        MonsterResource.Amount--;
        FarmResource.Amount++;
        InventUI.RefreshUI();
    }
    public void Refresh()
    {
        MonsterImage.sprite = MonsterResource.Icon;
        FarmImage.sprite = FarmResource.Icon;
        MonstRAm = MonsterResource.Amount;
        FarmRAm = FarmResource.Amount;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            UI.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            UI.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
