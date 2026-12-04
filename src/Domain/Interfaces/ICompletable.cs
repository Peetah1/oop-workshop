namespace SonderborgLibrary;

public interface ICompletable
{
    bool IsCompleted { get; }
    void Complete();
}
