using System;

namespace Assets.Scripts
{
    [Serializable]
    public class SavedData
    {
        public int GamesPlayed { get; set; }
        public ShopPurchases Purchases { get; set; }
        public int Score { get; set; }

        public SavedData()
        {
            Purchases = new ShopPurchases();
        }
    }
}