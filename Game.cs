public abstract class Game
{
    public int PlayCount { get; protected set; } = 0;
    public bool IsCompleted { get; protected set; } = false;

    public virtual void Start(int removeCount)
    {
        PlayCount++;
        IsCompleted = false;
        Console.Clear();
        Console.WriteLine($"Bat dau luot choi : {PlayCount}");
    }
    public abstract void Play();
    public virtual void End()
    {
        IsCompleted = true;
        Console.WriteLine($"Tro choi da hoan thanh sau {PlayCount} luot choi!");
    }
}