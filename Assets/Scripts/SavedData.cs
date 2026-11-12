using System;

[Serializable]
public class SavedData
{
    public int TotalLevelsCompleted;
    public ShopPurchases Purchases;
    public int Score;

    public SavedData()
    {
        Purchases = new ShopPurchases();
    }
}
