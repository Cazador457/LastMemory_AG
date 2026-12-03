using System;
using System.Collections;
using UnityEngine;

public class Plant : MonoBehaviour
{
    [SerializeField] private ItemData PlantData;
    [SerializeField] private float harvestState = 3.5f;
    public float growingTime = 0;
    public bool CanHarvest => growingTime >= harvestState;
    private void OnEnable()
    {
        growingTime = 0f;
    }
    void Update()
    {
        Growing();
        Debug.Log($"{growingTime}");
    }
    public void Growing()
    {
        if (CanHarvest)
            return;

        growingTime += Time.deltaTime;
        growingTime = Mathf.Min(growingTime, harvestState);

        if (CanHarvest)
            Debug.Log("Planta lista para cosechar");
    }
    public ItemData Harvest()
    {
        if (!CanHarvest)
            return null;

        Debug.Log("Planta cosechada");

        return PlantData;
    }
}
