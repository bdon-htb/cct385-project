using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ScoreVariableSO", menuName = "Scriptable Objects/ScoreVariableSO")]
public class ScoreVariableSO : ScriptableObject
{
    [SerializeField] private int value;
    private bool frozen;

    public int Value => value;

    public event Action<int> OnValueChanged;
    public event Action<int> OnScoreChanged;
    public event Action OnReset;

    public void Add(int amount)
    {
        if (frozen || amount == 0)
            return;

        int previousValue = value;
        value = (int)Math.Clamp((long)value + amount, 0L, int.MaxValue);
        int change = value - previousValue;
        if (change == 0)
            return;

        OnValueChanged?.Invoke(value);
        OnScoreChanged?.Invoke(change);
    }

    public void Freeze() => frozen = true;

    public void Reset()
    {
        frozen = false;
        value = 0;
        OnValueChanged?.Invoke(value);
        OnReset?.Invoke();
    }
}
