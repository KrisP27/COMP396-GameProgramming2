using Unity.Cinemachine;
using UnityEngine;
using TMPro;

public class MainGameController : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannel _goEvent;
    [SerializeField] private BoolEventChannel _boolEvent;
    [SerializeField] private TMP_Text _uiText;
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _playerFollowCam;
    [SerializeField] private GameObject _mainCam;
    [SerializeField] private AudioClip _dyingAudio;

    private float timer = 0f;
    private bool _chasePlayer = false;

    private void Start()
    {
        GameObject playerBody = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
        GameObject playerFollowCam = Instantiate(_playerFollowCam, Vector3.zero, Quaternion.identity);
        playerFollowCam.GetComponent<CinemachineCamera>().Target = new CameraTarget
        {
            TrackingTarget = playerBody.transform.GetChild(0).transform
        };
        Instantiate(_mainCam, Vector3.zero, Quaternion.identity);
        _goEvent?.RaiseEvent(playerBody);
        _goEvent.OnEventTypeRaised += DebugEventLog;
    }

    private void OnDisable()
    {
        _goEvent.OnEventTypeRaised -= DebugEventLog;
    }

    private void DebugEventLog(GameObject go, EventType eventType)
    {
        switch (eventType)
        {
            case EventType.Death:
                AudioSource.PlayClipAtPoint(_dyingAudio, go.transform.position);
                break;
            case EventType.SpawnParticle:
                Debug.Log($"[GameObjectEventType] - {go.name} at {go.transform.position} on a event of {eventType}");
                break;
            default:
                break;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > 15f)
        {
            _chasePlayer = !_chasePlayer;
            _boolEvent.RaiseEvent(_chasePlayer);
            UpdateUIText(_chasePlayer);
            timer = 0f;
        }
    }

    private void UpdateUIText(bool _chasePlayer)
    {
        if (_chasePlayer == true)
        {
            _uiText.text = "Chasing!";
        }

        else if (_chasePlayer == false)
        {
            _uiText.text = "Not Chasing!";
        }
    }
}
