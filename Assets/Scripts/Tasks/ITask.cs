using System;

public interface ITask
{
    public bool DoTask(object source);
}

/*public interface ITaskOwned<Owner, Data> : ITask<Data>
{
    public bool DoTask(Owner owner, Data data);
}*/

public class Task_Script: ITask
{
    protected Func<object, bool> method;
    public Task_Script(Func<object, bool> method) => this.method = method;
    public bool DoTask() => DoTask(default);
    public bool DoTask(object source)
    {
        if (method == null) return false;
        return method.Invoke(source);
    }
}