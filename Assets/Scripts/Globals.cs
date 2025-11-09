using UnityEngine;

public static class Globals
{
    public static int playerScore = 0;
    public static int loopsCompleted = 1;
    public static bool reset = false;
    public static readonly float wait = 10;
    
    // Event for scripts to subscribe to reset actions
    public static event System.Action OnReset;
    
    // Counter for remaining reset tasks
    private static int resetTasksRemaining = 0;
    
    // Method to trigger reset (call this instead of setting reset = true directly)
    public static void TriggerReset(int taskCount)
    {
        reset = true;
        resetTasksRemaining = taskCount;
        OnReset?.Invoke();
    }
    
    // Method for scripts to call when their reset task is complete
    public static void ResetTaskCompleted()
    {
        resetTasksRemaining--;
        if (resetTasksRemaining <= 0)
        {
            reset = false;
            resetTasksRemaining = 0; // Safety reset
        }
    }
}
