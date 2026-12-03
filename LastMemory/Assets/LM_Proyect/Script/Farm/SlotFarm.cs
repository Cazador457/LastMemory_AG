using System.Collections;
using UnityEngine;

public class SlotFarm : MonoBehaviour
{
    [SerializeField] private InventoryUI Inventory;
    [SerializeField] private Transform _SpawnPoint;
    [SerializeField] private int _SlotNum;
    private GameObject _CurrentPlant;
    private Plant _PlantComponent;

    public void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
           return;
        PlayerController player = other.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.SetCurrentSlot(this);

        Inventory.SlotTerrain = _SlotNum;
        Inventory.CanPlant = true;
    }
    public void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
           return;
        PlayerController player = other.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.RemoveCurrentSlot(this);

        if (Inventory.SlotTerrain == _SlotNum)
            Inventory.CanPlant = false;
    }
    public bool Planting(string Tag)
    {
        if (_CurrentPlant != null && _CurrentPlant.activeInHierarchy)
            return false;

        _CurrentPlant = PoolManager.Instance.SpawnFromPool(
            Tag,
            _SpawnPoint.position,
            _SpawnPoint.rotation
        );
        if (_CurrentPlant == null)
            return false;

        _PlantComponent = _CurrentPlant.GetComponent<Plant>();

        return _PlantComponent != null;
    }
    public void Harvest()
    {
        if (_CurrentPlant == null || _PlantComponent == null)
            return;

        ItemData harvestedItem = _PlantComponent.Harvest();

        if (harvestedItem == null)
            return;

        bool added = Inventory.AddItem(harvestedItem, 1);

        if (!added)
            return;

        // Desactivar planta y liberar referencia
        _CurrentPlant.SetActive(false);

        _CurrentPlant = null;
        _PlantComponent = null;
    }
    public void Interact()
    {
        if (_CurrentPlant == null || _PlantComponent == null)
            return;

        if (_PlantComponent.CanHarvest)
        {
            Harvest();
        }
        else
        {
            Debug.Log("La planta todavía está creciendo");
        }
    }
}
