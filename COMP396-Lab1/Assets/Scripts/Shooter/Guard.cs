using Unity.Behavior;
using UnityEngine;

public class Guard : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannel _goEventChannel;

    private BehaviorGraphAgent _agent;

    private void Awake()
    {
        _agent = GetComponent<BehaviorGraphAgent>();
        _goEventChannel.OnEventRaised += UpdateGraphReferences;
    }

    private void OnDestroy()
    {
        _goEventChannel.OnEventRaised -= UpdateGraphReferences;
    }

    private void UpdateGraphReferences(GameObject goRef)
    {
        if (_agent != null && _agent.BlackboardReference != null)
        {
            _agent.BlackboardReference.SetVariableValue("EnemyReference", goRef);
        }
    }
}