public interface ITimeProvider
{
    void GetCurrentTime();

    float Offset { get; }
}
