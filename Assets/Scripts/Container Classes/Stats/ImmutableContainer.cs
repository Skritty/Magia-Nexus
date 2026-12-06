using System;
using Sirenix.OdinInspector;

public abstract class ImmutableContainer<T> : IValueContainer<T>, ISolver<T>
{
    protected T _value;

    [ShowInInspector, FoldoutGroup("@GetType()")]
    public virtual T Value
    {
        get
        {
            Solve();
            return _value;
        }
    }
    public bool IsDefaultValue() => Value.Equals(default);
    public bool TryGet<Type>(out Type data)
    {
        data = (Type)(Value as object);
        return data != null;
    }
    public abstract T Solve();

    public void AddTo(IModifiable<T> modifiable) => modifiable.Modifiers.Add(this);
    public void RemoveFrom(IModifiable<T> modifiable) => modifiable.Modifiers.Remove(this);

    public void SubscribeOnValueChange(Action action) { }
    public void UnsubscribeOnValueChange(Action action) { }
}