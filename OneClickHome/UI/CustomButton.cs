using Cysharp.Threading.Tasks;
using Duckov.MiniMaps;
using Duckov.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utilities.Log;
using Utilities.Resource;


namespace Utilities.UI
{
    public class CustomButton : Button
    {
        public Image ui_image; // 确保在 Inspector 中赋值
        // public Sprite DefaultIcon; // 确保在 Inspector 中赋值
        // public Sprite HighlightIcon; // 确保在 Inspector 中赋值

        private Sprite _defaultIcon;

        private Sprite DefaultIcon
        {
            get
            {
                bool flag = this._defaultIcon == null;
                if (flag)
                {
                    // this._defaultIcon = MapMarkerManager.Icons.Find((Sprite e) => e != null && e.name == "swords");
                    
                    Texture2D texture = SResource.Icons["Home"];
                    Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    
                    this._defaultIcon = sprite;
                }

                return this._defaultIcon;
            }
        }

        protected override void Awake()
        {
            base.Awake();

            ui_image = gameObject.AddComponent<Image>();
            ui_image.sprite = DefaultIcon;
            ui_image.preserveAspect = true;
        }


        protected override void Start()
        {
            base.Start();
            
            this.onClick.AddListener(async () =>
            {
                // await UniTask.Delay(1000);
                // Log.Info("点击了按钮");
                // 按下的按钮效果
                ui_image.color = Color.red;
                await UniTask.Delay(500);
                ui_image.color = Color.white;
            });
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData); // 调用基类的 OnPointerEnter 方法

            // 更改按钮图标为高亮图标
            if (ui_image != null && DefaultIcon != null)
            {
                // ui_image.sprite = HighlightIcon;
                ui_image.sprite = DefaultIcon;
                ui_image.color = Color.yellow;
            }
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData); // 调用基类的 OnPointerExit 方法

            // 恢复按钮图标为默认图标
            if (ui_image != null && DefaultIcon != null)
            {
                ui_image.sprite = DefaultIcon;
                ui_image.color = Color.white;
            }
        }
        
        public void Hide()
        {
            this.gameObject.SetActive(false);
            ui_image.enabled = false;
        }
        
        public void Show()
        {
            this.gameObject.SetActive(true);
            ui_image.enabled = true;
        }
    }
}