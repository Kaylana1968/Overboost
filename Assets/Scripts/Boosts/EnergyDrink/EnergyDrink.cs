using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class EnergyDrink : MonoBehaviour
{
    private PlayerController _playerController;

    void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _playerController.PlayerStat.AddAdditionnalValue(1);
    }
}
