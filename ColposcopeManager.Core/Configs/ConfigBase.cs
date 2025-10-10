using HandyControl.Tools;
using Newtonsoft.Json;

namespace ColposcopeManager.Core.Configs
{
    public abstract class ConfigBase
    {
        [JsonIgnore]
        public abstract string ConfigName { get; }
    }
    /// <summary>
    /// 设置
    /// </summary>
    public abstract class ConfigBase<TConfig> : ConfigBase where TConfig : ConfigBase, new()
    {
        private static TConfig mySelf;//= default(T);
        public static TConfig Instance
        {
            get
            {
                if (mySelf == null)
                {
                    mySelf = new TConfig();
                }

                return mySelf;
            }
        }

        public static TConfig LoadConfig()
        {
            try
            {
                var config = ColposcopeManager.Core.Utils.ConfigHelper.LoadConfig<TConfig>();
                mySelf = config;
                return mySelf;
            }
            catch { }
            return default(TConfig);
        }
        public void SaveConfig()
        {
            ColposcopeManager.Core.Utils.ConfigHelper.SaveConfig(ConfigName, this);
        }
    }
}
