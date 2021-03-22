using Assets.Scripts.Levels;
using Assets.Scripts.Levels.Serialization;
using Newtonsoft.Json;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class LevelLibrary : MonoBehaviour
    {
        private const string LevelDataJson =
            "{\"chunksEntry\":{\"highExit\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259," +
            "259,   0,   0,   0, 259,   0,   0,   0,   0,   0," +
            "259,   0, 241,   0, 259,  63,   0,   0,   0,   0," +
            "259,   0, 259, 259, 259, 259,   0,  63,   0, 259," +
            "259,  63, 259,   0,  0,    0,   0, 259,   0, 259," +
            "259,   0, 259,   0,  0,    0,   0,   0,   0, 259," +
            "259,  63, 259,   0,  63,   0,  63,   0, 259, 259," +
            "259,   0, 259,   0, 259, 184, 259, 184, 259, 259," +
            "259,   0,   0,   0, 259, 259, 259, 259, 259, 259," +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259," +
            "259,   0,   0,   0, 259,   0,   0,   0, 259,   0," +
            "259,   0,   0,   0,   0,   0,   0,   0,   0,   0," +
            "259, 241,   0,   0,   0,   0,   0,   0,  63,   0," +
            "259, 259,   0,   0,  63,   0,   0, 259, 259, 259," +
            "259, 259,   0,   0, 259,   0,   0,   0, 259, 259," +
            "259,   0,   0,   0,   0,   0,   0,   0, 259, 259," +
            "259,   0,   0,   0,   0,   0,   0,   0, 259, 259," +
            "259, 184, 184, 184, 184, 184, 184, 184, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[]},{\"tiles\": " +

            "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "259,   0,   0,   0, 241,   0,   0,   0,   0,   0, " +
            "259,   0, 382,   0, 259, 259,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0, 259,   0,   0, " +
            "259,   0,   0, 382,   0,   0,   0,   0,   0,   0, " +
            "259,  63, 259,   0,  63,   0,   0,   0,   0, 259, " +
            "259, 259, 259,   0, 259,   0,   0, 259,   0, 259, " +
            "259, 259, 259, 184, 259, 184, 184, 259, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.4, \"verticalPower\": 0.0, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.0, \"tileX\": 3, \"tileY\": 4, \"type\": 2 }," +
            "{\"horizontalPower\": 0.6, \"verticalPower\": 0.7, \"rangeHorizontal\": 1.0, \"rangeVertical\": 1.0, \"tileX\": 2, \"tileY\": 6, \"type\": 2 }" +
            "]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259," +
            "259,   0,   0,   0,   0,   0,   0,   0,   0,   0," +
            "259,  63,   0,   0,   0,   0,  63,   0,   0,   0," +
            "259, 259,   0,  63,   0,   0, 259,   0,   0,   0," +
            "259,   0,   0, 259,   0,   0,   0,   0,   0, 259," +
            "259,   0,   0,   0,   0,   0,  63,   0, 259, 259," +
            "259,   0,   0,   0,   0,   0, 259,   0, 259, 259," +
            "259,   0, 241,   0, 259,   0, 259,   0, 259, 259," +
            "259, 259, 259, 184, 259, 184, 259, 184, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259," +
            "259, 259, 259,   0, 259,   0,   0, 259,   0,   0," +
            "259,   0,   0,   0,   0,   0,   0,   0,   0,   0," +
            "259, 241,   0,  63,   0,  63,   0,  63,   0,   0," +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259," +
            "259, 259,   0,   0,   0,   0,   0,   0, 259, 259," +
            "259, 259, 259,   0, 259,   0, 259,   0, 259, 259," +
            "259, 259, 259,   0, 259,   0, 259,   0, 259, 259," +
            "259, 259, 259, 184, 259, 184, 259, 184, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,  63,  63,  63,  63,   0,   0, 382,   0,   0, " +
            "259, 259, 259, 259, 259, 259, 259, 259,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 249, " +
            "259,   0,   0,   0,   0, 382,   0,   0,   0, 259, " +
            "259, 241,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "259, 259,   0,   0, 259, 259,   0,   0, 259, 259, " +
            "259, 259, 184, 184, 259, 259,   0,   0, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 184, 184, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.5, \"verticalPower\": 1.0, \"rangeHorizontal\": 3.0, \"rangeVertical\": 0.0, \"tileX\": 7, \"tileY\": 8, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 0.7, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.25, \"tileX\": 5, \"tileY\": 5, \"type\": 2 }" +
            "]}]," +

            "\"lowExit\":" +
            "[{\"tiles\": " +
            "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0,   0, 259,   0,   0,   0,   0,   0, " +
            "259,   0, 241,   0, 259,   0,   0,  63, 249,   0, " +
            "259, 259, 259,   0, 259,   0,   0, 259, 259,   0, " +
            "259,   0,  63,   0, 259, 259,   0,   0,   0,   0, " +
            "259,   0, 259, 259, 259, 259, 259,   0,   0,   0, " +
            "259,   0,  63,   0,  63,   0,  63,   0,   0, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "259,   0,   0, 321,   0,   0,   0, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 4, \"tileY\": 1, \"type\": 1 }" +
            "]}," +

            "{\"tiles\": " +
           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0, 241, 259, 259, 259,   0, 259, 259, 259, " +
            "259,   0, 259, 259, 259, 259,   0,   0, 259, 259, " +
            "259,  63, 259, 259, 259,   0,   0,   0,   0,   0, " +
            "259,   0, 259,   0,   0,   0,   0,   0,   0,   0, " +
            "259,  63, 259,   0,   0,   0, 382,   0,   0,  63, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259,   0,  63,  63, 259,   0,   0, 321,   0, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 0.9, \"verticalPower\": 0.8, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.5, \"tileX\": 6, \"tileY\": 3, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 7, \"tileY\": 1, \"type\": 1 }" +
            "]}," +

            "{\"tiles\": " +
           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0,   0,   0,  63,   0,   0,   0, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0, 241, 259, " +
            "259,   0, 259,   0,   0, 321,   0,   0, 259, 259, " +
            "259,   0, 259, 259, 259, 259, 259, 259, 259,   0, " +
            "259,   0,   0,   0,   0,  63,  63,   0,   0,   0, " +
            "259,   0,   0,   0, 382,   0,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259,   0, 259, 184, 184, 259, 259, 184, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.55, \"verticalPower\": 1.0, \"rangeHorizontal\": 3.0, \"rangeVertical\": 0.0, \"tileX\": 4, \"tileY\": 3, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 5, \"tileY\": 6, \"type\": 1 }" +
            "]}," +
            "]}," +

            "\"chunksMiddle\":{\"highEntryHighExit\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0,  63,   0,   0, 259, " +
            "259,   0,   0,  63,  63,   0,   0,   0, 259, 259, " +
            "259,   0,   0,   0,   0,   0, 259,   0, 259, 259, " +
            "259,   0,   0, 259, 259,   0, 259,   0, 259, 259, " +
            "259, 184, 184, 259, 259, 184, 259, 184, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0, 259,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0, 259,   0,   0,   0, 249, " +
            "  0, 259, 259,   0,   0, 259,   0,   0, 259, 259, " +
            "259, 259,   0,   0,  63, 259,  63,   0,   0, 259, " +
            "259,   0,   0, 259, 259, 259, 259,   0,   0, 259, " +
            "259,   0,   0, 259,  63,   0,   0,   0,  63, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "259,   0, 321,   0,   0, 321,   0, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 2, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 5, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,  63,  63,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0, 249, " +
            "259,   0,   0,   0, 321,   0,   0,   0,   0, 259, " +
            "259,   0,   0, 259, 259, 259, 259,   0,   0, 259, " +
            "259,   0,   0, 259, 259, 259, 259,   0,   0, 259, " +
            "259,   0,   0, 259, 259, 259, 259,   0,   0, 259, " +
            "259, 184, 184, 259, 259, 259, 259, 184, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 4, \"tileY\": 5, \"type\": 1 }," +
            "]}" +
            "]," +

            "\"highEntryLowExit\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0, 259, 259, 259, 259, 259,   0,   0, " +
            "  0,   0, 259, 259, 259, 259, 259,   0,   0,   0, " +
            "  0,   0, 259, 259,   0, 259, 259, 259,   0,   0, " +
            "259,   0, 259, 259, 259, 259, 259, 259,   0,   0, " +
            "259,   0,   0, 259, 259, 259, 259,   0,   0,   0, " +
            "259,   0,   0,   0,  63,  63,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 259,   0, 321,   0,   0, 321,   0, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 3, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0, 259, 259, 259, 259, 259,   0, 259,   0, " +
            "  0,   0,   0, 259,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0, 382,   0,   0,   0, " +
            "259,   0,   0,   0,  63,   0,   0,  63,   0,   0, " +
            "259, 259,   0,   0, 259,   0,   0, 259,   0,   0, " +
            "259, 259, 259,   0,   0,   0,   0,   0,   0,   0, " +
            "259, 259, 259, 259,   0,  63,   0,  63,   0, 259, " +
            "259, 259, 259, 259, 259,   0, 321,   0, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.5, \"verticalPower\": 1.0, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.1, \"tileX\": 6, \"tileY\": 6, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,  63,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,  63,  63,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "259,   0,   0, 259,   0,   0,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0, 259, 259,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "259, 184,   0,   0, 184,   0,   0, 184,   0, 259, " +
            "259, 259, 184, 184, 259, 184, 184, 259, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259],\"enemies\":[]}]" +

            ",\"lowEntryHighExit\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0,   0,   0,   0, 259, 259, 259,   0, " +
            "259,  43,   0,   0,   0,   0, 259, 259,   0,   0, " +
            "259, 259,   0, 259,   0,   0, 259,   0,   0, 249, " +
            "  0,   0,   0, 259,   0, 259, 259,   0,   0, 259, " +
            "  0,   0, 259, 259,   0,   0, 259, 259,   0, 259, " +
            "  0, 259, 259,  63,   0, 382,  63,   0,   0, 259, " +
            "259, 259,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "259,  63,   0,   0,   0,   0, 321,   0,  63, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.5, \"verticalPower\": 1.0, \"rangeHorizontal\": 1.0, \"rangeVertical\": 0.1, \"tileX\": 5, \"tileY\": 3, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "259,  43,   0,   0,   0,   0,   0, 382,   0,   0, " +
            "259, 259,   0,   0,   0,  63,   0,  63,   0,  63, " +
            "  0, 259, 259,   0,   0, 259, 184, 259, 184, 259, " +
            "  0,   0,   0,   0, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,  63,   0,   0,   0, 321,  63,   0, 259, " +
            "259,   0, 259, 259, 259, 259, 259, 259,   0, 259, " +
            "259,   0,  63,  63, 321,   0,  63,  63,   0, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 0.0, \"rangeHorizontal\": 1.0, \"rangeVertical\": 0.1, \"tileX\": 7, \"tileY\": 7, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 4, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 3, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0, 382,   0,  63,   0,   0,   0, " +
            "  0,   0,   0,  63,   0,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,   0,   0,   0, 259,   0,   0, 259, " +
            "  0,   0,   0, 259,   0,   0,   0,   0,   0, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 184, 184, 184, 184, 184, 184, 184, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.25, \"verticalPower\": 0.4, \"rangeHorizontal\": 3.0, \"rangeVertical\": 0.75, \"tileX\": 4, \"tileY\": 6, \"type\": 2 }" +
            "]}]," +

            "\"lowEntryLowExit\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0, 382,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0, 382,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0, 382,   0,   0,  63, " +
            "  0,   0,   0,   0,  63,  63,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 184, 184, 259, 184, 184, 259, 184, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.25, \"verticalPower\": 0.0, \"rangeHorizontal\": 1.5, \"rangeVertical\": 0.0, \"tileX\": 3, \"tileY\": 5, \"type\": 2 }," +
            "{\"horizontalPower\": 1.0, \"verticalPower\": 0.2, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.33, \"tileX\": 5, \"tileY\": 4, \"type\": 2 }," +
            "{\"horizontalPower\": 0.3, \"verticalPower\": 0.68, \"rangeHorizontal\": 0.5, \"rangeVertical\": 0.5, \"tileX\": 6, \"tileY\": 7, \"type\": 2 }" +
            "]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,  63,  63,   0,   0,   0,   0, " +
            "  0,   0,   0,  63,   0,   0,  63,   0,   0,   0, " +
            "  0,   0,   0,   0, 321,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0, 259, 259,   0,   0,   0,   0, " +
            "  0,   0,   0, 259, 259, 259, 259,   0,   0,   0, " +
            "  0,   0, 259, 259,  63,  63, 259, 259,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 259,   0,   0, 321,   0,   0, 321,   0, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 4, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 4, \"tileY\": 6, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 7, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0, 259,   0,   0, 259,   0,   0,   0,   0, " +
            "  0,   0,   0,   0,   0,   0, 382,   0,   0,   0, " +
            "  0,   0,   0, 382,  63,   0,  63,   0,   0,   0, " +
            "  0,   0,  63,   0,   0,   0,   0,   0,   0,   0, " +
            "  0,   0,   0,   0, 259,   0, 259, 259,   0,   0, " +
            "  0,   0, 259,   0,   0,   0,   0,   0,   0,   0, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 184, 184, 184, 184, 184, 184, 184, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259],\"enemies\":[" +
            "{\"horizontalPower\": 0.0, \"verticalPower\": 0.5, \"rangeHorizontal\": 0.0, \"rangeVertical\": 1.25, \"tileX\": 3, \"tileY\": 6, \"type\": 2 }," +
            "{\"horizontalPower\": 1.5, \"verticalPower\": 1.0, \"rangeHorizontal\": 1.0, \"rangeVertical\": 0.1, \"tileX\": 6, \"tileY\": 7, \"type\": 2 }" +
            "]}]}," +

            "\"chunksExit\":{\"highEntry\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0, 259,   0,   0, 259, " +
            "  0,   0,  63,   0,   0,   0, 259,  60,   0, 259, " +
            "  0, 259, 259,   0,   0,   0, 259, 259,   0, 259, " +
            "259, 259,   0,   0,   0, 259, 259,   0,   0, 259, " +
            "259,   0,   0,  63, 259, 259, 259,   0, 259, 259, " +
            "259,   0,   0, 259, 259,  63, 259,   0,   0, 259, " +
            "259,   0,   0,   0,   0,   0, 259, 259,   0, 259, " +
            "259,   0,   0, 321,   0,   0,   0,   0, 321, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 5, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 8, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0, 259, 259, 259, 259,   0,   0, 259, " +
            "  0,   0,   0,   0,   0,   0, 382,   0,   0, 259, " +
            "  0,   0, 382,   0,  63,   0,   0,   0,  60, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "259,   0,   0, 259, 259, 259,   0,   0,   0, 259, " +
            "259,   0,   0,   0, 259,   0,   0,   0,   0, 259, " +
            "259,   0,   0,   0, 259,   0,   0,   0,   0, 259, " +
            "259, 184, 184, 184, 259, 184, 184, 184, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 0.0, \"verticalPower\": 1.1, \"rangeHorizontal\": 0.0, \"rangeVertical\": 2.0, \"tileX\": 2, \"tileY\": 6, \"type\": 2 }," +
            "{\"horizontalPower\": 1.0, \"verticalPower\": 1.0, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 7, \"type\": 2 }" +
            "]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,  63,  63,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259,   0, 321,   0,   0, 321,   0, 259,   0, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259,   0, 259, " +
            "259, 259,   0,   0,  63,   0,   0,   0,   0, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259,   0,  60,   0, 259,   0, 321,   0, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 5, \"tileY\": 5, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 2, \"tileY\": 5, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "  0,   0,   0, 382,   0,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,   0,   0,  63,   0,   0,   0, 259, " +
            "259, 184, 259, 184, 259, 259,   0,   0,   0, 259, " +
            "259, 259, 259, 259, 259, 259,   0, 382,   0, 259, " +
            "259, 259, 259, 259,   0, 259,   0,   0,   0, 259, " +
            "259, 259,   0, 259, 259, 259,   0,  60,   0, 259, " +
            "259, 259, 259,   0, 259, 259, 184, 259, 184, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259],\"enemies\":[" +
            "{\"horizontalPower\": 1.0, \"verticalPower\": 1.0, \"rangeHorizontal\": 3.0, \"rangeVertical\": 0.35, \"tileX\": 3, \"tileY\": 7, \"type\": 2 }," +
            "{\"horizontalPower\": 1.0, \"verticalPower\": 1.0, \"rangeHorizontal\": 1.0, \"rangeVertical\": 1.0, \"tileX\": 7, \"tileY\": 4, \"type\": 2 }" +
            "]}]," +

            "\"lowEntry\":" +
          "[{\"tiles\": [259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "  0,   0, 259, 259,   0,   0, 259, 259, 259, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,   0, 382,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,  63,  63,   0,   0,   0,  60, 259, " +
            "259,   0,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "259, 184, 184, 259, 259, 184, 184, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 1.0, \"verticalPower\": 0.75, \"rangeHorizontal\": 2.0, \"rangeVertical\": 1.0, \"tileX\": 4, \"tileY\": 4, \"type\": 2 }" +
            "]},{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259, 259, 259, 259,   0,   0,   0,   0,   0, 259, " +
            "259, 259, 259,   0,   0,   0,  63,   0,   0, 259, " +
            "259, 259,   0,   0,   0, 259, 259,   0,  63, 259, " +
            "  0,   0,   0,   0, 259, 259, 259,   0, 259, 259, " +
            "  0,   0,   0, 259, 259,   0,   0,   0,   0, 259, " +
            "  0,  63, 259, 259,  63,   0,   0, 382,   0, 259, " +
            "259, 259, 259,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 259, 259,  60, 259,   0, 321,   0,   0, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 0.5, \"verticalPower\": 0.5, \"rangeHorizontal\": 1.0, \"rangeVertical\": 1.0, \"tileX\": 7, \"tileY\": 3, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259,   0,   0,   0, 259, " +
            "259, 259, 259, 259,   0,   0,   0,   0,  60, 259, " +
            "259, 259,   0,   0,   0,   0,   0,   0, 259, 259, " +
            "  0,   0,   0,   0,   0,   0, 259,   0,   0, 259, " +
            "  0,   0,   0,   0, 259,   0,   0,   0,   0, 259, " +
            "  0,   0, 259,   0,   0,   0, 382,   0,  63, 259, " +
            "259,   0,   0,   0,  63,   0,   0,   0,  63, 259, " +
            "259,  63, 321,   0,   0,   0, 321,   0,   0, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259]," +
            "\"enemies\":[" +
            "{\"horizontalPower\": 0.25, \"verticalPower\": 0.5, \"rangeHorizontal\": 1.0, \"rangeVertical\": 1.0, \"tileX\": 6, \"tileY\": 3, \"type\": 2 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 2, \"tileY\": 1, \"type\": 1 }," +
            "{\"horizontalPower\": 2.0, \"verticalPower\": 10.0, \"rangeHorizontal\": 0.0, \"rangeVertical\": 0.0, \"tileX\": 6, \"tileY\": 1, \"type\": 1 }" +
            "]}," +
            "{\"tiles\": " +

           "[259, 259, 259, 259, 259, 259, 259, 259, 259, 259, " +
            "259,   0,   0,   0,  63,   0,   0,   0, 259, 259, " +
            "259,  60,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "259, 259, 259,   0, 259,   0, 259,   0,   0, 259, " +
            "  0,   0,   0, 382,   0,   0, 259, 259,   0, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,   0,   0, 259, " +
            "  0,   0,   0,   0,   0,   0,   0,  63, 259, 259, " +
            "259,   0,   0, 259,   0,   0, 259, 259, 259, 259, " +
            "259, 184, 184, 259, 184, 184, 259, 259, 259, 259, " +
            "259, 259, 259, 259, 259, 259, 259, 259, 259, 259],\"enemies\":[" +
            "{\"horizontalPower\": 1.0, \"verticalPower\": 1.0, \"rangeHorizontal\": 2.0, \"rangeVertical\": 0.0, \"tileX\": 3, \"tileY\": 5, \"type\": 2 }" +
            "]}]}}";

        private LevelChunks _chunks = null;

        private void Awake()
        {
            StartCoroutine(RenderLevel());
        }

        private void Start()
        {
            var gameSession = FindObjectOfType<GameSession>();
            if (gameSession != null)
            {
                gameSession.GamePlayedIncrement();
            }
        }

        private IEnumerator RenderLevel()
        {
            yield return new WaitForEndOfFrame();

            ParseJsonIntoLevelChunks(LevelDataJson);

            var gameSession = FindObjectOfType<GameSession>();

            var (entry, middle, exit) = gameSession.GetSavedChunks();
            if (entry == null || middle == null || exit == null)
            {
                (entry, middle, exit) = GenerateRandomLevel();
                gameSession.SaveChunks(entry, middle, exit);
            }

            var generator = FindObjectOfType<LevelGenerator>();
            generator.DrawFromChunks(entry, middle, exit);
        }

        private void ParseJsonIntoLevelChunks(string json)
        {
            _chunks = JsonConvert.DeserializeObject<LevelChunks>(json);
        }

        private (Chunk, Chunk, Chunk) GenerateRandomLevel()
        {
            var chunkEntryType = (ChunkEntryType)Random.Range(0, 2);
            var chunkMiddleType = chunkEntryType == ChunkEntryType.LowExit ? (ChunkMiddleType)Random.Range(0, 2) : (ChunkMiddleType)Random.Range(2, 4);

            var isHighEntryForExitChunk = chunkMiddleType == ChunkMiddleType.HighEntryHighExit || chunkMiddleType == ChunkMiddleType.LowEntryHighExit;
            var chunkExitType = isHighEntryForExitChunk ? ChunkExitType.HighEntry : ChunkExitType.LowEntry;

            Chunk entry = null, middle = null, exit = null;
            switch (chunkEntryType)
            {
                case ChunkEntryType.LowExit:
                    entry = _chunks.ChunksEntry.LowExit[Random.Range(0, _chunks.ChunksEntry.LowExit.Count)];
                    break;

                case ChunkEntryType.HighExit:
                    entry = _chunks.ChunksEntry.HighExit[Random.Range(0, _chunks.ChunksEntry.HighExit.Count)];
                    break;
            }

            switch (chunkMiddleType)
            {
                case ChunkMiddleType.LowEntryLowExit:
                    middle = _chunks.ChunksMiddle.LowEntryLowExit[Random.Range(0, _chunks.ChunksMiddle.LowEntryLowExit.Count)];
                    break;

                case ChunkMiddleType.LowEntryHighExit:
                    middle = _chunks.ChunksMiddle.LowEntryHighExit[Random.Range(0, _chunks.ChunksMiddle.LowEntryHighExit.Count)];
                    break;

                case ChunkMiddleType.HighEntryLowExit:
                    middle = _chunks.ChunksMiddle.HighEntryLowExit[Random.Range(0, _chunks.ChunksMiddle.HighEntryLowExit.Count)];
                    break;

                case ChunkMiddleType.HighEntryHighExit:
                    middle = _chunks.ChunksMiddle.HighEntryHighExit[Random.Range(0, _chunks.ChunksMiddle.HighEntryHighExit.Count)];
                    break;
            }

            switch (chunkExitType)
            {
                case ChunkExitType.LowEntry:
                    exit = _chunks.ChunksExit.LowEntry[Random.Range(0, _chunks.ChunksExit.LowEntry.Count)];
                    break;

                case ChunkExitType.HighEntry:
                    exit = _chunks.ChunksExit.HighEntry[Random.Range(0, _chunks.ChunksExit.HighEntry.Count)];
                    break;
            }

            return (entry, middle, exit);
        }
    }
}