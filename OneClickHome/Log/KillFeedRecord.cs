using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Utilities.Log
{
    public class KillFeedRecord
    {
        public GameObject container;

        public TextMeshProUGUI killerText;

        public Image weaponIcon;

        public TextMeshProUGUI victimText;

        public float createTime;

        public bool isFadingOut = false;

        public float currentAlpha = 0f;

        public float slideProgress = 0f;

        public Vector2 startPosition;

        public Vector2 targetPosition;

        public float verticalOffset;

        public CharacterMainControl killer;

        public CharacterMainControl victim;
    }
}