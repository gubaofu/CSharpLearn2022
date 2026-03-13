using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    public static class Gbf_CopyHelper
    {
        /// <summary>
        /// 使用 Newtonsoft.Json 实现对象的深拷贝
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="source">源对象</param>
        /// <returns>深拷贝后的新对象</returns>
        public static T DeepCopy<T>(T source)
        {
            if (source == null) return default(T);

            var settings = new JsonSerializerSettings
            {
                PreserveReferencesHandling = PreserveReferencesHandling.Objects, // 保留对象的引用，保留循环引用
                // 如果对象可能包含 DateTime，可以设置日期格式
                // DateFormatHandling = DateFormatHandling.IsoDateFormat,
                // 如果有循环引用，可以设置最大深度
                // MaxDepth = 10
            };

            string json = JsonConvert.SerializeObject(source, settings);
            return JsonConvert.DeserializeObject<T>(json, settings);
        }
    }
}
