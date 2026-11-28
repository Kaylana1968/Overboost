using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class Haste : MonoBehaviour
{
    private PlayerController _playerController;

    void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _playerController.PlayerStat.AddBaseValue(1);
    }
}
