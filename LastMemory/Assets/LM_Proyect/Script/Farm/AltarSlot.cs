using UnityEngine;

public class AltarSlot : MonoBehaviour
{
    [SerializeField] private InventoryUI Inventory;
    [SerializeField] private Transform SpawnPoint;

    [SerializeField] private Category RequiredCategory;

    private GameObject CurrentObject;

    public bool PlaceItem(ItemData item)
    {
        if (/*IsOccupied ||*/ item == null || item.Amount <= 0)
        return false;

        if (item.CurrentResource != RequiredCategory)
        return false;

        if (item.ModelPrefab == null)
        return false;

        CurrentObject = Instantiate(
        item.ModelPrefab,
        SpawnPoint.position,
        SpawnPoint.rotation
        );

        if (CurrentObject == null)
        return false;

        //CurrentItem = item;
        item.Amount--;

        return true;
    }
}