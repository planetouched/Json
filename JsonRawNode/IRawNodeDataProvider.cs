using System.Collections.Generic;

namespace JsonRawNode
{
    public interface IRawNodeDataProvider
    {
        bool IsDictionary(object data);
        bool IsArray(object data);

        bool HasKey(string key, object data);

        object[] ToArray(object data);
        List<object> ToList(object data);
        Dictionary<string, object> ToDictionary(object data);

        int NodesCount(object data);

        byte GetByte(string key, object node);
        byte ToByte(object node);
        byte[] GetByteArray(string key, object node);
        byte[] ToByteArray(object node);
        
        int GetInt(string key, object node);
        int ToInt(object node);
        int[] GetIntArray(string key, object node);
        int[] ToIntArray(object node);
        
        long GetLong(string key, object node);
        long ToLong(object node);
        long[] GetLongArray(string key, object node);
        long[] ToLongArray(object node);
        
        float GetFloat(string key, object node);
        float ToFloat(object node);
        float[] GetFloatArray(string key, object node);
        float[] ToFloatArray(object node);
        
        double GetDouble(string key, object node);
        double ToDouble(object node);
        double[] GetDoubleArray(string key, object node);
        double[] ToDoubleArray(object node);
        
        bool GetBool(string key, object node);
        bool ToBool(object node);
        bool[] GetBoolArray(string key, object node);
        bool[] ToBoolArray(object node);

        string GetString(string key, object node);
        string ToString(object node);
        string[] GetStringArray(string key, object node);
        string[] ToStringArray(object node);
        
        object[] GetObjectArray(string key, object node);
        object[] ToObjectArray(object node);
    }
}