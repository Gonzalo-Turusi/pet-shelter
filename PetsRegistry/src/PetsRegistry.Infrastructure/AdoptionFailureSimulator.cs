namespace PetsRegistry.Infrastructure;

public class AdoptionFailureSimulator : PetsRegistry.Application.IAdoptionFailureSimulator
{
    private int _failNext;

    public void SetFailNext(int count) => Interlocked.Exchange(ref _failNext, Math.Max(0, count));

    public bool ShouldFailAndDecrement() => Interlocked.Decrement(ref _failNext) >= 0;
}
