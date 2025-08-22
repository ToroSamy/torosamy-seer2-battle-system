using System;

namespace torosamy_seer2_battle_system.Script.utils;

public static class GlobalUtils {
    private static readonly Random Random = new Random();

    public static double GenerateRandomDecimal() {
        int randomInt = Random.Next(1, 11);
        return (double)randomInt / 10;
    }
}