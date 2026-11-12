using System;

[Serializable]
public class SavedData
{
    public int TotalLevelsCompleted;
    public int GenerationSeed;
    public ShopPurchases Purchases;
    public int Score;

    public SavedData()
    {
        Purchases = new ShopPurchases();
    }
}
