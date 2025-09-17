using System;
using UnityEngine;

public static class ChickenFeedCalculator
{
    // Константы потребления на одну курицу
    private const float StarterPerBird = 5.0f;       // lbs за 6 недель
    private const float GrowerPerBird = 19.67f;      // lbs за 14 недель
    private const float LayerPerBirdMonthly = 7.67f; // lbs в месяц
    private const int BagWeight = 40;                // lbs в мешке

    public static string YouWillNeedForTheFirstSixWeeks(int birds)
    {
        float totalLbs = birds * StarterPerBird;
        int bags = (int)Math.Ceiling(totalLbs / BagWeight);

        return $"{Mathf.Floor(totalLbs)} lbs. of 20% Starter Feed\n{bags} - 40 lbs. Bags";
    }

    public static string WhatYouWillNeedForTheNext14Weeks(int birds)
    {
        float totalLbs = birds * GrowerPerBird;
        int bags = (int)Math.Ceiling(totalLbs / BagWeight);

        return $"{Mathf.Floor(totalLbs)} lbs. of 18% Grower Feed\n{bags} - 40 lbs. Bags";
    }

    public static string WhenYourChickensBeginToLay()
    {
        return "Start feeding your birds 17% Layer Feed";
    }

    public static string AndEachMonthYouWillNeed(int birds)
    {
        float totalLbs = birds * LayerPerBirdMonthly;
        int bags = (int)Math.Ceiling(totalLbs / BagWeight);

        return $"{Mathf.Floor(totalLbs)} lbs. of 17% Layer Feed\n{bags} - 40 lbs. Bags";
    }
}
