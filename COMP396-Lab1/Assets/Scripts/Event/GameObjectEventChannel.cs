using UnityEngine;
using UnityEngine.Events;

public enum EventType
{
    Death, SpawnParticle
}

[CreateAssetMenu(fileName = "GameObjectEventChannel", menuName = "Events/GameObjectEvent")]
public class GameObjectEventChannel : GenericEventChannel<GameObject>{}