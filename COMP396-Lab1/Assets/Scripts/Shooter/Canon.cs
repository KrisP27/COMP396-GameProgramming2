using UnityEngine;
using UnityEngine.InputSystem;

public class Canon : MonoBehaviour
{
    [SerializeField] private GameObject _cannonBallPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _forceMultiplier;

    private Rigidbody _cannonBody;

    private void Update()
    {
        // TODO: ObjectPool for Instantiation and reusability of objects AND cooldown for shooting.
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            var canonBall = Instantiate(_cannonBallPrefab, _spawnPoint.position, Quaternion.identity);
            canonBall.GetComponent<Rigidbody>().AddForce(_spawnPoint.forward * _forceMultiplier, ForceMode.Impulse);
            Destroy(canonBall, 3f);
        }
    }
}