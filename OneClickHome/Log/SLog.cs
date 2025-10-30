using System.Collections.Generic;
using Duckov.MiniMaps;
using Duckov.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Utilities.Log
{
    public class SLog : MonoBehaviour
    {
        public static SLog Instance;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public static void Debug(string message)
        {
            if (Instance != null)
            {
                Instance.AddLogRecord(message, Color.white);
            }
        }

        public static void Log(string message)
        {
            if (Instance != null)
            {
                Instance.AddLogRecord(message, Color.green);
            }
        }

        public static void Warning(string message)
        {
            if (Instance != null)
            {
                Instance.AddLogRecord(message, Color.yellow);
            }
        }

        public static void Error(string message)
        {
            if (Instance != null)
            {
                Instance.AddLogRecord(message, Color.red);
            }
        }


        private RectTransform killFeedContainer;

        private KillFeedConfig killFeedConfig = new KillFeedConfig();
        private List<KillFeedRecord> activeRecords = new List<KillFeedRecord>();

        private Sprite _defaultIcon;

        private Sprite DefaultIcon
        {
            get
            {
                bool flag = this._defaultIcon == null;
                if (flag)
                {
                    this._defaultIcon = MapMarkerManager.Icons.Find((Sprite e) => e != null && e.name == "swords");
                }

                return this._defaultIcon;
            }
        }

        public Color weaponIconColor = new Color(0.8f, 0.8f, 0.8f);

        private void CreateKillFeedUI()
        {
            GameObject gameObject = new GameObject("KillFeedContainer");
            this.killFeedContainer = gameObject.AddComponent<RectTransform>();
            HUDManager hudmanager = Object.FindObjectOfType<HUDManager>();
            bool flag = hudmanager == null;
            if (!flag)
            {
                this.killFeedContainer.SetParent(hudmanager.transform);
                this.killFeedContainer.anchorMin = new Vector2(1f, 1f);
                this.killFeedContainer.anchorMax = new Vector2(1f, 1f);
                this.killFeedContainer.pivot = new Vector2(1f, 1f);
                this.killFeedContainer.anchoredPosition = new Vector2(
                    (float)(-(float)Screen.width) * 0.05f,
                    (float)(-(float)Screen.height) * 0.15f);
            }
        }


        private void AddLogRecord(string message, Color color, Sprite icon = null)
        {
            bool flag = this.killFeedContainer == null;
            if (flag)
            {
                this.CreateKillFeedUI();
            }

            GameObject gameObject = new GameObject(string.Format("KillRecord_{0}", Time.time));
            RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
            HorizontalLayoutGroup horizontalLayoutGroup = gameObject.AddComponent<HorizontalLayoutGroup>();
            // horizontalLayoutGroup.childAlignment = TextAnchor.MiddleRight;
            horizontalLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
            horizontalLayoutGroup.childControlWidth = false;
            horizontalLayoutGroup.childControlHeight = false;
            horizontalLayoutGroup.childForceExpandWidth = false;
            horizontalLayoutGroup.childForceExpandHeight = false;
            horizontalLayoutGroup.spacing = 1f;

            rectTransform.SetParent(this.killFeedContainer);
            rectTransform.localScale = Vector3.one;
            rectTransform.anchorMin = new Vector2(1f, 1f);
            rectTransform.anchorMax = new Vector2(1f, 1f);
            rectTransform.pivot = new Vector2(1f, 1f);

            GameObject gameObject2 = new GameObject("KillerText");
            TextMeshProUGUI textMeshProUGUI = gameObject2.AddComponent<TextMeshProUGUI>();
            RectTransform component = gameObject2.GetComponent<RectTransform>();
            component.SetParent(rectTransform);
            TextMeshProUGUI templateTextUGUI = GameplayDataSettings.UIStyle.TemplateTextUGUI;
            bool flag2 = templateTextUGUI != null;
            if (flag2)
            {
                textMeshProUGUI.font = templateTextUGUI.font;
                textMeshProUGUI.fontSize = 30f;
                textMeshProUGUI.color = color;
                textMeshProUGUI.alignment = TextAlignmentOptions.Right;
            }

            textMeshProUGUI.text = message;
            textMeshProUGUI.alpha = 1f;


            // GameObject gameObject3 = new GameObject("WeaponIcon");
            // Image image = gameObject3.AddComponent<Image>();
            // RectTransform component2 = gameObject3.GetComponent<RectTransform>();
            // component2.SetParent(rectTransform);
            // float weaponIconSize = this.killFeedConfig.weaponIconSize;
            // component2.sizeDelta = new Vector2(weaponIconSize, weaponIconSize);
            // image.preserveAspect = true;
            //
            // // Sprite weaponSprite = this.DefaultIcon ? this.DefaultIcon : icon;
            // Sprite weaponSprite = icon != null ? icon : this.DefaultIcon;
            // bool flag3 = weaponSprite != null;
            // if (flag3)
            // {
            //     image.sprite = weaponSprite;
            // }
            //
            // image.color = this.weaponIconColor;

            // GameObject gameObject4 = new GameObject("VictimText");
            // TextMeshProUGUI textMeshProUGUI2 = gameObject4.AddComponent<TextMeshProUGUI>();
            // RectTransform component3 = gameObject4.GetComponent<RectTransform>();
            // component3.SetParent(rectTransform);
            // bool flag4 = templateTextUGUI != null;
            // if (flag4)
            // {
            //     textMeshProUGUI2.font = templateTextUGUI.font;
            //     textMeshProUGUI2.fontSize = this.killFeedConfig.fontSize;
            //     textMeshProUGUI2.color = this.GetCharacterColor(victim);
            //     textMeshProUGUI2.alignment = 513;
            // }
            // textMeshProUGUI2.text = this.GetCharacterName(victim);

            // float num = Mathf.Max(this.killFeedConfig.fontSize + 10f, weaponIconSize);
            float num = textMeshProUGUI.preferredWidth + 10f;
            rectTransform.sizeDelta = new Vector2(400f, num);
            float num2 = (float)this.activeRecords.Count * this.killFeedConfig.recordsVerticalSpacing;
            Vector2 vector = new Vector2(400f, -num2);
            rectTransform.anchoredPosition = vector;

            Vector2 targetPosition = new Vector2(0f, -num2);

            KillFeedRecord killFeedRecord = new KillFeedRecord
            {
                container = gameObject,
                killerText = textMeshProUGUI,
                // weaponIcon = image,
                // victimText = textMeshProUGUI2,
                createTime = Time.time,
                currentAlpha = 0f,
                slideProgress = 0f,
                startPosition = vector,
                targetPosition = targetPosition,
                verticalOffset = num2,
                // killer = killer,
                // victim = victim
            };
            this.SetRecordAlpha(killFeedRecord, 0f);
            this.activeRecords.Add(killFeedRecord);
            bool flag5 = this.activeRecords.Count > 6;
            if (flag5)
            {
                this.RemoveOldestRecord();
            }
            else
            {
                this.UpdateAllRecordsPosition();
            }
        }

        private void SetRecordAlpha(KillFeedRecord record, float alpha)
        {
            bool flag = record.killerText != null;
            if (flag)
            {
                record.killerText.color = new Color(record.killerText.color.r, record.killerText.color.g,
                    record.killerText.color.b, alpha);
            }

            bool flag2 = record.weaponIcon != null;
            if (flag2)
            {
                record.weaponIcon.color = new Color(record.weaponIcon.color.r, record.weaponIcon.color.g,
                    record.weaponIcon.color.b, alpha);
            }

            // bool flag3 = record.victimText != null;
            // if (flag3)
            // {
            //     record.victimText.color = new Color(record.victimText.color.r, record.victimText.color.g,
            //         record.victimText.color.b, alpha);
            // }
        }

        private void UpdateAllRecordsPosition()
        {
            for (int i = 0; i < this.activeRecords.Count; i++)
            {
                KillFeedRecord killFeedRecord = this.activeRecords[i];
                float num = Mathf.Max(this.killFeedConfig.fontSize + 10f, this.killFeedConfig.weaponIconSize);
                float num2 = (float)i * (num + this.killFeedConfig.recordsVerticalSpacing);
                killFeedRecord.targetPosition = new Vector2(0f, -num2);
                killFeedRecord.verticalOffset = num2;
                bool flag = killFeedRecord.slideProgress >= 1f && killFeedRecord.container != null;
                if (flag)
                {
                    killFeedRecord.container.GetComponent<RectTransform>().anchoredPosition =
                        killFeedRecord.targetPosition;
                }
            }
        }


        private void RemoveOldestRecord()
        {
            bool flag = this.activeRecords.Count > 0;
            if (flag)
            {
                KillFeedRecord killFeedRecord = this.activeRecords[0];
                this.activeRecords.RemoveAt(0);
                bool flag2 = killFeedRecord.container != null;
                if (flag2)
                {
                    Object.Destroy(killFeedRecord.container);
                }

                this.UpdateAllRecordsPosition();
            }
        }


        private void UpdateRecordsAnimation()
        {
            float time = Time.time;
            for (int i = this.activeRecords.Count - 1; i >= 0; i--)
            {
                KillFeedRecord killFeedRecord = this.activeRecords[i];
                float num = time - killFeedRecord.createTime;
                bool flag = killFeedRecord.container == null;
                if (flag)
                {
                    this.activeRecords.RemoveAt(i);
                    this.UpdateAllRecordsPosition();
                }
                else
                {
                    RectTransform component = killFeedRecord.container.GetComponent<RectTransform>();
                    killFeedRecord.targetPosition = new Vector2(0f, -killFeedRecord.verticalOffset);
                    bool flag2 = num < this.killFeedConfig.slideInTime;
                    if (flag2)
                    {
                        killFeedRecord.slideProgress = Mathf.Clamp01(num / this.killFeedConfig.slideInTime);
                        float num2 = this.EaseOutCubic(killFeedRecord.slideProgress);
                        Vector2 anchoredPosition = Vector2.Lerp(killFeedRecord.startPosition,
                            killFeedRecord.targetPosition, num2);
                        component.anchoredPosition = anchoredPosition;
                    }
                    else
                    {
                        killFeedRecord.slideProgress = 1f;
                        component.anchoredPosition = killFeedRecord.targetPosition;
                    }

                    bool flag3 = num < this.killFeedConfig.fadeInTime;
                    if (flag3)
                    {
                        killFeedRecord.currentAlpha = Mathf.Clamp01(num / this.killFeedConfig.fadeInTime);
                    }
                    else
                    {
                        bool flag4 = num < this.killFeedConfig.fadeInTime + this.killFeedConfig.displayTime;
                        if (flag4)
                        {
                            killFeedRecord.currentAlpha = 1f;
                        }
                        else
                        {
                            bool flag5 = num < this.killFeedConfig.fadeInTime + this.killFeedConfig.displayTime +
                                this.killFeedConfig.fadeOutTime;
                            if (flag5)
                            {
                                float num3 = (num - this.killFeedConfig.fadeInTime - this.killFeedConfig.displayTime) /
                                             this.killFeedConfig.fadeOutTime;
                                killFeedRecord.currentAlpha = Mathf.Clamp01(1f - num3);
                                killFeedRecord.isFadingOut = true;
                            }
                            else
                            {
                                killFeedRecord.currentAlpha = 0f;
                                killFeedRecord.isFadingOut = true;
                            }
                        }
                    }

                    this.SetRecordAlpha(killFeedRecord, killFeedRecord.currentAlpha);
                    bool flag6 = killFeedRecord.isFadingOut && killFeedRecord.currentAlpha <= 0f;
                    if (flag6)
                    {
                        Object.Destroy(killFeedRecord.container);
                        this.activeRecords.RemoveAt(i);
                        this.UpdateAllRecordsPosition();
                    }
                }
            }
        }

        private float EaseOutCubic(float x)
        {
            return 1f - Mathf.Pow(1f - x, 3f);
        }

        private void Update()
        {
            bool flag = this.activeRecords.Count > 0;
            if (flag)
            {
                this.UpdateRecordsAnimation();
            }
        }
    }
}