using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class Turbo : MonoBehaviour
{
    private PlayerController _playerController;

    void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _playerController.PlayerStat.AddMultiplier(1.5f);
    }
}
