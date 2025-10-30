using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Duckov.MiniGames.GoldMiner;
using Duckov.MiniMaps;
using Duckov.Scenes;
using Duckov.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities.Log;
using Utilities.Resource;
using Utilities.UI;
using Object = UnityEngine.Object;

namespace OneClickHome
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        void Awake()
        {
            // 初始化日志管理器
            if (SLog.Instance == null)
            {
                GameObject logManagerObject = new GameObject("LogManager");
                logManagerObject.AddComponent<SLog>();
            }
            
            // 资源加载器
            if (SResource.Instance == null)
            {
                GameObject resourceManagerObject = new GameObject("ResourceManager");
                resourceManagerObject.AddComponent<SResource>();
            }
        }

        
        public static float last_kill_time = 0f;

        private void Update()
        {
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                // SLog.Log("点击图标，确认回家！！！");
                // SLog.Log("暂时无法结算，只会带回物品");

                AddBackHomeButton();

                // disable_icon = false;
                last_kill_time = Time.time;
            }

            
            // 5 秒后自动关闭
            float num = Time.time - ModBehaviour.last_kill_time;
            if (num > 5f)
            {
                // disable_icon = true;
                ui_button.Hide();
            }
            // ModBehaviour.last_kill_time = Time.time;
        }


        internal static RectTransform ui_transform;

        internal static CanvasGroup ui_canvasgroup;
        internal static CustomButton ui_button;
        public void CreateUI()
        {
            HUDManager hudmanager = Object.FindObjectOfType<HUDManager>();
            if (hudmanager == null) return;

            GameObject gameObject = new GameObject("CFKillFeedbackUI");

            ui_transform = gameObject.AddComponent<RectTransform>();
            ui_transform.SetParent(hudmanager.transform);

            ui_canvasgroup = gameObject.AddComponent<CanvasGroup>();

            ui_button = gameObject.AddComponent<CustomButton>();
            ui_button.onClick.AddListener(OnButtonClick);
            ui_button.Show();

            Debug.Log("CFKillFeedback: 已创建UI/UI created");
        }

        // private bool disable_icon = false;

        private void AddBackHomeButton()
        {
            if (ui_transform == null)
            {
                this.CreateUI();
            }

            ui_button.Show();
            
            
            Vector3 position = default(Vector3);
            if (ui_canvasgroup != null && ui_transform != null)
            {
                Vector2 vector = ui_transform.parent.position * 2f;
                ui_transform.localScale = Config.IconSizeStay *
                                          Math.Min(
                                              ui_transform.parent.position.x /
                                              Config.IconSizeBaseMulti.x,
                                              ui_transform.parent.position.x /
                                              Config.IconSizeBaseMulti.y);
                ui_canvasgroup.alpha = Config.IconStayAlpha;
                position = new Vector3(Config.IconPosPrctStay.x * vector.x, Config.IconPosPrctStay.y * vector.y);
            }

            ui_transform.position = position;
        }


        private void OnButtonClick()
        {
            BackToHome();
        }

        private void BackToHome()
        {
            // SLog.Log("回家了");
            // SLog.Log(MultiSceneCore.ActiveSubSceneID);
            // NotifyEvacuated();


            UniTaskExtensions.Forget(SceneLoader.Instance.LoadBaseScene(GameplayDataSettings.SceneManagement.EvacuateScreenScene, true));
        }
        
        // public void NotifyEvacuated()
        // {
        //     LevelManager instance = LevelManager.Instance;
        //     if (instance == null)
        //     {
        //         return;
        //     }
        //     // instance.NotifyEvacuated(new EvacuationInfo(MultiSceneCore.ActiveSubSceneID, base.transform.position));
        //     instance.NotifyEvacuated(new EvacuationInfo("Base_SceneV2", base.transform.position));
        // }
    }
}