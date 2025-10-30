using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FMOD;
using FMODUnity;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Utilities.Resource
{
    public class SResource:MonoBehaviour
    {
        public static SResource Instance;

        private void Singleton()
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
        
        
        public static Dictionary<string, Texture2D> Icons = new Dictionary<string, Texture2D>();

        public static Dictionary<string, Sound> Audios = new Dictionary<string, Sound>();

        public static string GetDllDirectory()
        {
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        }

        public bool Loaded = false;
        private void Awake()
        {
            Singleton();
            
            
            if (this.LoadRes())
            {
                Debug.Log("CFKillFeedback: 已载入/Loaded");
                Loaded = true;
                return;
            }
            Debug.LogError("CFKillFeedback: 载入资源时出现问题/Something wrong when loading resources");
        }

        public bool LoadRes()
        {
            Debug.Log("CFKillFeedback: 开始加载资源/Starting loading resources");
            bool flag = true;
            string dllDirectory = GetDllDirectory();
            Debug.Log("CFKillFeedback: Absolute path = " + dllDirectory);
            Debug.Log("CFKillFeedback: 正在遍历图标名称列表/Foreaching IconNames list");
            foreach (string text in ResConfig.IconNames)
            {
                string text2 = Path.Combine(dllDirectory, text + ".png");
                Debug.Log("CFKillFeedback: Now path is " + text2);
                if (!File.Exists(text2))
                {
                    Debug.LogError("CFKillFeedback: 文件不存在 = " + text2);
                    flag = false;
                }
                else
                {
                    byte[] array2 = File.ReadAllBytes(text2);
                    Texture2D texture2D = new Texture2D(256, 256);
                    if (ImageConversion.LoadImage(texture2D, array2))
                    {
                        Icons.TryAdd(text, texture2D);
                        flag = flag;
                        Debug.Log("CFKillFeedback: 纹理加载成功 = " + text2);
                    }
                    else
                    {
                        flag = false;
                        Debug.LogError("CFKillFeedback: 加载纹理失败/Failed to load texture = " + text2);
                    }
                }
            }

            Debug.Log("CFKillFeedback: 正在遍历音频名称列表/Foreaching AudioNames list");
            foreach (string text3 in ResConfig.AudioNames)
            {
                string text4 = Path.Combine(dllDirectory, text3 + ".wav");
                Debug.Log("CFKillFeedback: Now path is " + text4);
                if (!File.Exists(text4))
                {
                    Debug.LogError("CFKillFeedback: 文件不存在 = " + text4);
                    flag = false;
                }
                else
                {
                    RESULT result = RuntimeManager.CoreSystem.createSound(text4, MODE.LOOP_OFF,out Sound  sound);
                    if (result == null)
                    {
                        Audios.TryAdd(text3, sound);
                        flag = flag;
                        Debug.Log("CFKillFeedback: 成功加载音频 = " + text4);
                    }
                    else
                    {
                        Debug.LogError("CFKillFeedback: 加载音频时出错 = " + result.ToString());
                        flag = false;
                    }
                }
            }

            return flag;
        }
    }
}