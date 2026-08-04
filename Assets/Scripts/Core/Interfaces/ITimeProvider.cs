public interface ITimeProvider
{
    void GetCurrentTime(out int minutes, out int seconds);


    float Offset { get; }
}
