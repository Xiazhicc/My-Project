using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Model
{
    /// <summary>
    /// 单例,需要在当前类中定义
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SingleInstance<T> where T : class
    {
        private static object lockObj = new object();
        private static T mySelf;//= default(T);
        public static T Instance
        {
            get
            {
                lock (lockObj)
                {
                    if (mySelf == null)
                    {
                        mySelf = InstanceCreater.CreateInstance<T>();
                    }
                }

                return mySelf;
            }
        }
    }

    public static class InstanceCreater
    {
        public static T CreateInstance<T>()
        {
            var type = typeof(T);
            try
            {
                return (T)type.Assembly.CreateInstance(type.FullName, true, BindingFlags.NonPublic | BindingFlags.Instance, null, null, null, null);
            }
            catch (MissingMethodException ex)
            {
                throw new System.Exception(string.Format("{0}(单例模式下，构造函数必须为private)", ex.Message));
            }
        }
    }
}
