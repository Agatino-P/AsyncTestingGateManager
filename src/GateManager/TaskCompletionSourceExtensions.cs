namespace GateManager;

using System.Threading.Tasks;

public static class TaskCompletionSourceExtensions
{
    public static void CompleteSuccessfully(this TaskCompletionSource taskCompletionSource)
    {
        taskCompletionSource.TrySetResult();
    }
}