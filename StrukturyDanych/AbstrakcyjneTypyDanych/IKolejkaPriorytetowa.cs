namespace StrukturyDanych.Abstractions;

public interface IKolejkaPriorytetowa<T> where  T : IComparable<T>
{
    void Insert(T item);
    void RemoveMax();
}