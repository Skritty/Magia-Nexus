using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public abstract class Trigger
{
    public Action<object> triggered;
    /// <summary>
    /// Subscribes a method to this Trigger. Be sure to set conditionals and use the unsubscribe method that is returned.
    /// </summary>
    /// <param name="method"></param>
    /// <param name="order">Lower numbers will happen earlier in trigger order</param>
    /// <returns>Unsubscribe action</returns>
    //public Action SubscribeToTasks<Owner>(Owner owner, object bindingObject, int order = 0, bool triggerOnce = false) { }

    [SerializeReference]
    public List<ITask> tasks = new();
    protected static Dictionary<object, List<TriggerSubscription>> bindings = new();
    protected class TriggerSubscription
    {
        public Action<object> method;
        public int order = 0;
        public bool triggerOnce = false;

        public TriggerSubscription(Action<object> method, int order = 0, bool triggerOnce = false)
        {
            this.method = method;
            this.order = order;
            this.triggerOnce = triggerOnce;
        }
    }

    public Action SubscribeToTasks(object bindingObject, int order = 0, bool triggerOnce = false)
    {
        return SubscribeToTasks(bindingObject, order, triggerOnce);
    }

    public Action SubscribeToTasks(object bindingObject, int order, bool triggerOnce, params ITask[] additionalTasks)
    {
        return Subscribe(data => DoTriggerTasks(source, data, additionalTasks), bindingObject, order, triggerOnce);
    }

    private void DoTriggerTasks<Owner>(object source, T data, params ITask<T>[] additionalTasks)
    {
        foreach (ITask task in tasks)
        {
            if (task is ITaskOwned<Owner, T>)
            {
                if (!(task as ITaskOwned<Owner, T>).DoTask(owner, data)) return;
            }
            else if (!task.DoTask(data)) return;
        }
        if (additionalTasks == null)
        {
            triggered?.Invoke(owner);
            triggeredWithData?.Invoke(owner, data);
            return;
        }
        foreach (ITask<T> task in additionalTasks)
        {
            if (task is ITaskOwned<Owner, T>)
            {
                if (!(task as ITaskOwned<Owner, T>).DoTask(owner, data)) return;
            }
            else if (!task.DoTask(data)) return;
        }
        triggered?.Invoke(owner);
        triggeredWithData?.Invoke(owner, data);

        
    }

    /// <summary>
    /// Subscribes a method to this Trigger. Be sure to set conditionals and use the unsubscribe method that is returned.
    /// </summary>
    /// <param name="method">A method that takes in the trigger source object</param>
    /// <param name="order">Lower numbers will happen earlier in trigger order</param>
    /// <returns>Unsubscribe action</returns>
    public static Action Subscribe(Action<object> method, object bindingObject = null, int order = 0, bool triggerOnce = false)
    {
        if (bindingObject == null)
        {
            bindingObject = 0;
        }
        if (!bindings.ContainsKey(bindingObject))
        {
            bindings.Add(bindingObject, new List<TriggerSubscription>());
        }

        TriggerSubscription subscription = new TriggerSubscription(method, order, triggerOnce);
        bindings[bindingObject].Add(subscription);
        bindings[bindingObject].Sort((x, y) => x.order - y.order);

        foreach (KeyValuePair<object, List<TriggerSubscription>> binding in bindings.ToArray())
        {
            if (binding.Key == null) bindings.Remove(binding.Key);
        }

        return () => bindings[bindingObject].Remove(subscription);
    }

    public static void Invoke(object source, params object[] bindingObjects)
    {
        foreach (object bindingObject in bindingObjects.Distinct())
        {
            if (bindingObject == null) return;
            // Bound Triggers
            if (bindings.ContainsKey(bindingObject))
                foreach (TriggerSubscription subscription in bindings[bindingObject].ToArray())
                {
                    subscription.method.Invoke(source);
                    if (subscription.triggerOnce) bindings[bindingObject].Remove(subscription);
                }
        }
        // Global Triggers
        if (bindings.ContainsKey(0))
            foreach (TriggerSubscription subscription in bindings[0].ToArray())
            {
                subscription.method.Invoke(source);
                if (subscription.triggerOnce) bindings[0].Remove(subscription);
            }
    }
}

public class TestAction { }