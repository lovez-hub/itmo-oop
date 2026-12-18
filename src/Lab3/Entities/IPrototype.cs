namespace Itmo.ObjectOrientedProgramming.Lab3.Entities;

public interface IPrototype<out T> where T : IPrototype<T>
{
    T Clone();
}