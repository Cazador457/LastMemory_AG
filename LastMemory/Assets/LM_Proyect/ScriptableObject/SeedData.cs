using UnityEngine;

[CreateAssetMenu(fileName = "NewSeedData",menuName = "SeedData")]

public class SeedData : ScriptableObject
{
[SerializeField] private float _currentGrowingTime;
[SerializeField] private float _growingTime;
[SerializeField] private bool _isGrowing;
[SerializeField] private GameObject _initialState;
[SerializeField] private GameObject _growingState;
[SerializeField] private GameObject _harvestState;

public float CurrentGrowingTime => _currentGrowingTime;
public float GrowingTime => _growingTime;
public bool IsGrowing => _isGrowing;
public GameObject InitialState => _initialState;
public GameObject GrowingState => _growingState;
public GameObject HarvestState => _harvestState;
}