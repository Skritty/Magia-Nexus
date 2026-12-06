using System;
using Sirenix.OdinInspector;
using UnityEngine;

public interface IValueContainer
{
    public bool IsDefaultValue();
    public bool TryGet<Type>(out Type data);
    public void SubscribeOnValueChange(Action action);
    public void UnsubscribeOnValueChange(Action action);
}

public interface IValueContainer<T> : IValueContainer
{
    public T Value { get; }
    public void AddTo(IModifiable<T> modifiable);
    public void RemoveFrom(IModifiable<T> modifiable);
}

[Serializable]
public abstract class ValueContainer : IValueContainer
{
    protected Action onValueChanged;
    public abstract bool IsDefaultValue();
    public abstract bool TryGet<Type>(out Type data);
    public void SubscribeOnValueChange(Action action) => onValueChanged += action;
    public void UnsubscribeOnValueChange(Action action) => onValueChanged -= action;
}

[Serializable]
public class ValueContainer<T> : ValueContainer, IValueContainer<T>
{
    [field: SerializeReference, FoldoutGroup("@GetType()")]
    private T _value;
    public T Value 
    { 
        get => _value;
        set
        {
            T oldValue = _value;
            _value = value;
            onValueChanged?.Invoke();
            TimeManager.Instance?.SaveStepState(() => _value = oldValue, () => _value = value, TimelineEventType.StatChange);
        }
    }
    public ValueContainer() { }
    public ValueContainer(T value)
    {
        Value = value;
    }
    public override bool IsDefaultValue() => Value.Equals(default(T));
    public override bool TryGet<Type>(out Type data)
    {
        data = (Type)(Value as object);
        return data != null;
    }

    public void AddTo(IModifiable<T> modifiable) => modifiable.Modifiers.Add(this);

    public void RemoveFrom(IModifiable<T> modifiable) => modifiable.Modifiers.Remove(this);
}