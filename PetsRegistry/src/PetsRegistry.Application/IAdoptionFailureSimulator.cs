namespace PetsRegistry.Application;

/// <summary>
/// Test hook: when set, the AdoptionCompleted consumer will throw for the next N messages (to test retries and rollback).
/// </summary>
public interface IAdoptionFailureSimulator
{
    void SetFailNext(int count);
    bool ShouldFailAndDecrement();
}
