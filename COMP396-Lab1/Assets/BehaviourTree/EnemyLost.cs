using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/EnemyLost")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "EnemyLost", message: "[Agent] has lost [Enemy]", category: "Events", id: "e179ac15fa44e09b8021f08086788fbc")]
public sealed partial class EnemyLost : EventChannel<GameObject, GameObject> { }

