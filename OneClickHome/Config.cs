using System.Collections.Generic;
using UnityEngine;

namespace OneClickHome
{
    public class Config
    {
        public static bool Loaded = false;

        public static Dictionary<string, object> DefaultConfig = new Dictionary<string, object>();

        public static float IconStayAlpha = 0.75f;

        public static float IconDropTime = 0.1f;

        public static float IconStayTime = 1f;

        public static float IconFadeoutTime = 1.25f;

        public static Vector3 IconSizeDrop = new Vector3(4f, 4f);

        public static Vector3 IconSizeStay = new Vector3(2f, 2f);

        public static Vector2 IconSizeBaseMulti = new Vector2(960f, 540f);

        public static Vector3 IconPosPrctDrop = new Vector3(0.5f, 0.1f);

        public static Vector3 IconPosPrctStay = new Vector3(0.5f, 0.2f);

        public static float IconShakeLength = 0.1f;

        public static float IconShakeModSecond = 0.05f;

        public const float ComboSeconds = 8f;
    }
}