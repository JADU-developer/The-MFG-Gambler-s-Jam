using System;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public static partial class GameEvents
{

    public static Action<int> OnEnemyDie;
    public static Action OnHumanDie;
    public static Action OnZombiePass;

    public static void RaiseOnEnemyDieEvent(int score) => OnEnemyDie?.Invoke(score);
    public static void RaiseOnHumanDieEvent() => OnHumanDie?.Invoke();
    public static void RaiseOnZombiePassEvent() => OnZombiePass?.Invoke();

    
}
