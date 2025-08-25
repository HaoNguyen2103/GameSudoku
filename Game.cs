abstract class Game
{
    public int PlayCount { get; protected set; } = 0;
    public bool IsCompleted { get; protected set; } = false;

    public abstract void Start(int removeCount);
    public abstract void Play();
}