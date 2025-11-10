using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "NewTimer", menuName = "Snog's/TimerManager/Timer Definition")]
public class TimerDefinition : ScriptableObject
{
    public string ID;
    public float Duration;
    public bool IsLooping;
    public UnityEvent OnTimerComplete;
}