using UnityEngine;

public static class Progress
{
    private const string KeyUnlockedLevel = "progress_unlocked_level";

    
    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(KeyUnlockedLevel, 1);
    }

    public static bool IsLevelUnlocked(int level)
    {
        return level <= Mathf.Max(1, GetUnlockedLevel());
    }

    public static void UnlockUpTo(int level)
    {
        int current = GetUnlockedLevel();
        if (level > current)
        {
            PlayerPrefs.SetInt(KeyUnlockedLevel, level);
            PlayerPrefs.Save();
            Debug.Log($"Progress: 已解锁至第 {level} 关");
        }
    }

    public static void UnlockNext()
    {
        UnlockUpTo(GetUnlockedLevel() + 1);
    }
}