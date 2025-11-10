using System;
using UnityEngine;
using UnityEngine.Events;

public class GameTimer
{
    public string ID;
    public float Duration;
    public float Elapsed;
    public bool IsLooping;
    public bool IsRunning;

    [SerializeField]
    public UnityEvent OnTimerComplete;

    public GameTimer(string id, float duration, bool isLooping, UnityEvent onComplete)
    {
        ID = id;
        Duration = duration;
        IsLooping = isLooping;
        OnTimerComplete = onComplete;
        Elapsed = 0f;
        IsRunning = true;
    }

    public void Update(float deltaTime)
    {
        if (!IsRunning) return;

        Elapsed += deltaTime;
        if (Elapsed >= Duration)
        {
            OnTimerComplete?.Invoke();

            if (IsLooping)
            {
                Elapsed = 0f;
            }
            else
            {
                IsRunning = false;
            }
        }
    }

    public void Pause()
    {
        IsRunning = false;
    }

    public void Resume()
    {
        IsRunning = true;
    }

    public void Stop()
    {
        IsRunning = false;
        Elapsed = 0f;
    }
}