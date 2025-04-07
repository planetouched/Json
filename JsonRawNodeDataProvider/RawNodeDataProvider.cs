using System;
using System.Collections.Generic;
using JsonRawNode;

namespace JsonRawNodeDataProvider
{
    public class RawNodeDataProvider : IRawNodeDataProvider
    {
        public bool IsDictionary(object data)
        {
            return data is Dictionary<string, object>;
        }

        public bool IsArray(object data)
        {
            return data is List<object>;
        }

        public bool HasKey(string key, object data)
        {
            return ToDictionary(data).ContainsKey(key);
        }

        public object[] ToArray(object data)
        {
            return ToList(data).ToArray();
        }

        public List<object> ToList(object data)
        {
            return (List<object>)data;
        }

        public Dictionary<string, object> ToDictionary(object data)
        {
            return data as Dictionary<string, object>;
        }

        public int NodesCount(object data)
        {
            if (IsArray(data))
            {
                return ToArray(data).Length;
            }

            return ToDictionary(data).Count;
        }

        private T[] GetAnyArray<T>(string key, object node, Func<object, T> convert)
        {
            var obj = ToDictionary(node)[key];
            
            if (obj is T[] arr)
            {
                return arr;
            }

            if (obj is List<T>)
            {
                return ((List<T>)obj).ToArray();
            }

            var list = ToArray(obj);
            var array = new T[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                array[i] = convert(list[i]);
            }
            
            return array;
        }
        
        private T[] ToAnyArray<T>(object node, Func<object, T> convert)
        {
            if (node is T[])
            {
                return (T[])node;
            }

            if (node is List<T>)
            {
                return ((List<T>)node).ToArray();
            }
            
            var list = ToArray(node);
            var array = new T[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                array[i] = convert(list[i]);
            }
            
            return array;
        }
        
        public byte GetByte(string key, object node)
        {
            return Convert.ToByte(ToDictionary(node)[key]);
        }

        public byte ToByte(object node)
        {
            return Convert.ToByte(node);
        }

        public byte[] GetByteArray(string key, object node)
        {
            return GetAnyArray(key, node, Convert.ToByte);
        }

        public byte[] ToByteArray(object node)
        {
            return ToAnyArray(node, Convert.ToByte);
        }
        
        public int GetInt(string key, object node)
        {
            return Convert.ToInt32(ToDictionary(node)[key]);
        }

        public int ToInt(object node)
        {
            return Convert.ToInt32(node);
        }

        public int[] GetIntArray(string key, object node)
        {
            return GetAnyArray(key, node, Convert.ToInt32);
        }

        public int[] ToIntArray(object node)
        {
            return ToAnyArray(node, Convert.ToInt32);
        }

        public long GetLong(string key, object node)
        {
            return Convert.ToInt64(ToDictionary(node)[key]);
        }

        public long ToLong(object node)
        {
            return Convert.ToInt64(node);
        }

        public long[] GetLongArray(string key, object node)
        {
            return GetAnyArray(key, node, Convert.ToInt64);
        }

        public long[] ToLongArray(object node)
        {
            return ToAnyArray(node, Convert.ToInt64);
        }

        public float GetFloat(string key, object node)
        {
            return Convert.ToSingle(ToDictionary(node)[key]);
        }

        public float ToFloat(object node)
        {
            return Convert.ToSingle(node);
        }

        public float[] GetFloatArray(string key, object node)
        {
            return GetAnyArray(key, node, Convert.ToSingle);
        }

        public float[] ToFloatArray(object node)
        {
            return ToAnyArray(node, Convert.ToSingle);
        }

        public double GetDouble(string key, object node)
        {
            return Convert.ToDouble(ToDictionary(node)[key]);
        }

        public double ToDouble(object node)
        {
            return Convert.ToDouble(node);
        }

        public double[] GetDoubleArray(string key, object node)
        {
            return GetAnyArray(key, node, Convert.ToDouble);
        }

        public double[] ToDoubleArray(object node)
        {
            return ToAnyArray(node, Convert.ToDouble);
        }

        public bool GetBool(string key, object node)
        {
            return Convert.ToBoolean(ToDictionary(node)[key]);
        }

        public bool ToBool(object node)
        {
            return Convert.ToBoolean(node);
        }

        public bool[] GetBoolArray(string key, object node)
        {
            return GetAnyArray(key, node, Convert.ToBoolean);
        }

        public bool[] ToBoolArray(object node)
        {
            return ToAnyArray(node, Convert.ToBoolean);
        }

        public string GetString(string key, object node)
        {
            return ToDictionary(node)[key].ToString();
        }

        public string ToString(object node)
        {
            return node.ToString();
        }

        public string[] GetStringArray(string key, object node)
        {
            return GetAnyArray(key, node, o => o.ToString());
        }

        public string[] ToStringArray(object node)
        {
            return ToAnyArray(node, o => o.ToString());
        }

        public object[] GetObjectArray(string key, object node)
        {
            return GetAnyArray(key, node, o => o);
        }

        public object[] ToObjectArray(object node)
        {
            return ToAnyArray(node, o => o);
        }
    }
}