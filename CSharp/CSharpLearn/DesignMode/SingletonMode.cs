using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.DesignMode
{
    /// <summary>
    /// 线程安全、延迟加载的单例类
    /// </summary>
    public sealed class Singleton
    {
        // 使用 Lazy<T> 实现延迟初始化，static 自动线程安全
        private static readonly Lazy<Singleton> _instance = new Lazy<Singleton>(() => new Singleton());

        // 获取单例实例
        public static Singleton Instance => _instance.Value;

        // 私有构造函数，防止外部实例化
        private Singleton()
        {
            // 可以在这里执行初始化逻辑
            Console.WriteLine($"Singleton 构造函数被调用，实例创建于: {DateTime.Now}");
        }

        // 示例方法
        public void DoSomething()
        {
            Console.WriteLine("Singleton 正在执行操作...");
        }
    }

    /// <summary>
    /// 单例实现
    /// </summary>
    internal class Singleton_old1
    {
        #region 字段定义

        public int value = 123;
        private static readonly object syncRoot = new object(); // 同步锁

        #endregion 字段定义

        private static Singleton_old1 m_instance = null;

        /// <summary>
        /// 静态实例
        /// </summary>
        public static Singleton_old1 Instance
        {
            get
            {
                //// 版本1
                //lock (syncRoot)
                //{
                //    if (m_instance == null)
                //    {
                //        m_instance = new Singleton_old1();
                //    }
                //    return m_instance;
                //}

                // 版本2
                // 双重判断加锁机制，适用多线程
                if (m_instance == null)
                {
                    lock (syncRoot)
                    {
                        if (m_instance == null)
                        {
                            m_instance = new Singleton_old1();
                        }
                    }
                }
                return m_instance;
            }
        }

        /// <summary>
        /// 构造函数，私有
        /// </summary>
        private Singleton_old1()
        {
        }
    }

    internal class Singleton_old2
    {
        public static Singleton_old2 Instance { get; set; } = new Singleton_old2();

        private Singleton_old2()
        { }

        // 示例方法
        public void DoSomething()
        {
            Console.WriteLine("Singleton 正在执行操作...");
        }
    }

    /// <summary>
    /// 测试用例
    /// </summary>
    internal class SingletonModeTest
    {
        // 示例
        private void TestFun()
        {
            int temp = Singleton_old1.Instance.value;
        }
    }
}