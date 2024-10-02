using System;
using System.Collections.Generic;

namespace JsonRawNode
{
    public class RawNode
    {
        public static readonly RawNode EmptyNode = new();
        public static IRawNodeDataProvider DataProvider { get; set; }

        public string Key { get; }
        public int NodesCount => DataProvider.NodesCount(RawData);
        public bool Initialized => RawData != null;

        public object RawData { get; }
        private List<RawNode> _sortedCache;
        private List<string> _sortedCacheKeys;

        public RawNode(object rawData = null, string key = null)
        {
            RawData = rawData;
            Key = key;
        }

        public bool IsArray()
        {
            return Initialized && DataProvider.IsArray(RawData);
        }

        public object[] ToArray()
        {
            if (!Initialized)
            {
                return Array.Empty<object>();
            }

            return DataProvider.ToArray(RawData);
        }

        public List<object> ToList()
        {
            if (!Initialized)
            {
                return new List<object>();
            }

            return DataProvider.ToList(RawData);
        }

        public bool IsDictionary()
        {
            return Initialized && DataProvider.IsDictionary(RawData);
        }

        public Dictionary<string, object> ToDictionary()
        {
            if (!Initialized)
            {
                return new Dictionary<string, object>();
            }

            return DataProvider.ToDictionary(RawData);
        }

        public bool HasKey(string key)
        {
            return Initialized && DataProvider.HasKey(key, RawData);
        }

        #region Byte

        public byte GetByte(string key, byte defaultValue = 0)
        {
            return HasKey(key) ? DataProvider.GetByte(key, RawData) : defaultValue;
        }

        public byte ToByte(byte defaultValue = 0)
        {
            return Initialized ? DataProvider.ToByte(RawData) : defaultValue;
        }

        public byte[] GetByteArray(string key, byte[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetByteArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<byte>();
        }

        public byte[] ToByteArray(byte[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToByteArray(RawData);
            }

            return defaultValue ?? Array.Empty<byte>();
        }

        #endregion Byte        
        
        
        #region Int

        public int GetInt(string key, int defaultValue = 0)
        {
            return HasKey(key) ? DataProvider.GetInt(key, RawData) : defaultValue;
        }

        public int ToInt(int defaultValue = 0)
        {
            return Initialized ? DataProvider.ToInt(RawData) : defaultValue;
        }

        public int[] GetIntArray(string key, int[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetIntArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<int>();
        }

        public int[] ToIntArray(int[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToIntArray(RawData);
            }

            return defaultValue ?? Array.Empty<int>();
        }

        #endregion Int

        #region Long

        public long GetLong(string key, long defaultValue = 0)
        {
            return HasKey(key) ? DataProvider.GetLong(key, RawData) : defaultValue;
        }

        public long ToLong(long defaultValue = 0)
        {
            return Initialized ? DataProvider.ToLong(RawData) : defaultValue;
        }

        public long[] GetLongArray(string key, long[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetLongArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<long>();
        }

        public long[] ToLongArray(long[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToLongArray(RawData);
            }

            return defaultValue ?? Array.Empty<long>();
        }

        #endregion Long

        #region Float

        public float GetFloat(string key, float defaultValue = 0)
        {
            return HasKey(key) ? DataProvider.GetFloat(key, RawData) : defaultValue;
        }

        public float ToFloat(float defaultValue = 0)
        {
            return Initialized ? DataProvider.ToFloat(RawData) : defaultValue;
        }

        public float[] GetFloatArray(string key, float[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetFloatArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<float>();
        }

        public float[] ToFloatArray(float[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToFloatArray(RawData);
            }

            return defaultValue ?? Array.Empty<float>();
        }

        #endregion Float

        #region Double

        public double GetDouble(string key, double defaultValue = 0)
        {
            return HasKey(key) ? DataProvider.GetDouble(key, RawData) : defaultValue;
        }

        public double ToDouble(double defaultValue = 0)
        {
            return Initialized ? DataProvider.ToDouble(RawData) : defaultValue;
        }

        public double[] GetDoubleArray(string key, double[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetDoubleArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<double>();
        }

        public double[] ToDoubleArray(double[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToDoubleArray(RawData);
            }

            return defaultValue ?? Array.Empty<double>();
        }

        #endregion Double

        #region Bool

        public bool GetBool(string key, bool defaultValue = false)
        {
            return HasKey(key) ? DataProvider.GetBool(key, RawData) : defaultValue;
        }

        public bool ToBool(bool defaultValue = false)
        {
            return Initialized ? DataProvider.ToBool(RawData) : defaultValue;
        }

        public bool[] GetBoolArray(string key, bool[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetBoolArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<bool>();
        }

        public bool[] ToBoolArray(bool[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToBoolArray(RawData);
            }

            return defaultValue ?? Array.Empty<bool>();
        }

        #endregion Bool

        #region String

        public string GetString(string key, string defaultValue = "")
        {
            return HasKey(key) ? DataProvider.GetString(key, RawData) : defaultValue;
        }

        public string ToString(string defaultValue = "")
        {
            return Initialized ? DataProvider.ToString(RawData) : defaultValue;
        }

        public string[] GetStringArray(string key, string[] defaultValue = null)
        {
            if (HasKey(key))
            {
                return DataProvider.GetStringArray(key, RawData);
            }

            return defaultValue ?? Array.Empty<string>();
        }

        public string[] ToStringArray(string[] defaultValue = null)
        {
            if (Initialized)
            {
                return DataProvider.ToStringArray(RawData);
            }

            return defaultValue ?? Array.Empty<string>();
        }

        #endregion String

        #region RawNode
        public RawNode GetNode(string key)
        {
            return HasKey(key) ? new RawNode(ToDictionary()[key], key) : new RawNode(null, key);
        }

        public RawNode GetNode(int index)
        {
            return IsArray() ? new RawNode(ToArray()[index]) : EmptyNode;
        }

        public RawNode[] GetRawNodeArray(string key, RawNode[] defaultValue = null)
        {
            if (HasKey(key))
            {
                var objArray = DataProvider.GetObjectArray(key, RawData);
                var nodeArray = new RawNode[objArray.Length];
                for (int i = 0; i < objArray.Length; i++)
                {
                    nodeArray[i] = new RawNode(objArray[i]);
                }

                return nodeArray;
            }

            return defaultValue ?? Array.Empty<RawNode>();
        }

        public RawNode[] ToRawNodeArray(RawNode[] defaultValue = null)
        {
            if (IsArray())
            {
                var objArray = DataProvider.ToObjectArray(RawData);
                var nodeArray = new RawNode [objArray.Length];
                for (int i = 0; i < objArray.Length; i++)
                {
                    nodeArray[i] = new RawNode(objArray[i]);
                }

                return nodeArray;
            }

            return defaultValue ?? Array.Empty<RawNode>();
        }
        #endregion RawNode

        public IEnumerable<string> GetSortedKeys()
        {
            if (_sortedCacheKeys == null)
            {
                _sortedCacheKeys = new List<string>(ToDictionary().Keys);
                _sortedCacheKeys.Sort(StringComparer.InvariantCulture);
            }

            foreach (var key in _sortedCacheKeys)
            {
                yield return key;
            }        
        }

        public IEnumerable<RawNode> GetSortedCollection()
        {
            if (_sortedCache == null)
            {
                _sortedCache = new List<RawNode>();
                var dict = ToDictionary();

                foreach (var key in GetSortedKeys())
                {
                    _sortedCache.Add(new RawNode(dict[key], key));
                }
            }

            foreach (var pair in _sortedCache)
            {
                yield return pair;
            }
        }
    }
}