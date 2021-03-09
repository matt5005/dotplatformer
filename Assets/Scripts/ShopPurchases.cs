using System;

namespace Assets.Scripts
{
    [Serializable]
    public class ShopPurchases
    {
        public bool IsPlayerSkinOneBought { get; set; }
        public bool IsPlayerSkinTwoBought { get; set; }
        public bool IsPlayerSkinThreeBought { get; set; }
        public bool IsEnemySkinOneBought { get; set; }
        public bool IsEnemySkinTwoBought { get; set; }
        public bool IsEnemySkinThreeBought { get; set; }
    }
}