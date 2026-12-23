// Decompiled with JetBrains decompiler
// Type: CustomSharedData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public abstract class CustomSharedData : Platform.ISharedData
{
  private Dictionary<string, string> sharedData;
  private CustomSharedData.IResponder responder;

  public Dictionary<string, string> SharedData => this.sharedData;

  public CustomSharedData.IResponder Responder
  {
    get => this.responder;
    set => this.responder = value;
  }

  protected CustomSharedData() => this.sharedData = new Dictionary<string, string>();

  public void LoadFromJSON(string str)
  {
    JsonUtility.FromJson<CustomSharedData.SharedDataSerializableBlob>(str).ToSharedData(this.sharedData);
  }

  public string SaveToJSON()
  {
    return JsonUtility.ToJson((object) CustomSharedData.SharedDataSerializableBlob.FromSharedData(this.sharedData));
  }

  public bool HasKey(string key) => this.sharedData.ContainsKey(key);

  public void DeleteKey(string key)
  {
    if (!this.sharedData.Remove(key))
      return;
    this.OnModified();
  }

  public void DeleteAll()
  {
    if (this.sharedData.Count <= 0)
      return;
    this.sharedData.Clear();
    this.OnModified();
  }

  public bool GetBool(string key, bool def) => this.GetInt(key, def ? 1 : 0) > 0;

  public void SetBool(string key, bool val) => this.SetInt(key, val ? 1 : 0);

  public int GetInt(string key, int def)
  {
    string s;
    int result;
    return !this.sharedData.TryGetValue(key, out s) || !int.TryParse(s, out result) ? def : result;
  }

  public void SetInt(string key, int val)
  {
    string str = val.ToString();
    if (this.sharedData.ContainsKey(key) && !(this.sharedData[key] != str))
      return;
    this.sharedData[key] = str;
    this.OnModified();
  }

  public float GetFloat(string key, float def)
  {
    string s;
    float result;
    return !this.sharedData.TryGetValue(key, out s) || !float.TryParse(s, out result) ? def : result;
  }

  public void SetFloat(string key, float val)
  {
    string str = val.ToString();
    if (this.sharedData.ContainsKey(key) && !(this.sharedData[key] != str))
      return;
    this.sharedData[key] = str;
    this.OnModified();
  }

  public string GetString(string key, string def)
  {
    string str;
    return !this.sharedData.TryGetValue(key, out str) ? def : str;
  }

  public void SetString(string key, string val)
  {
    if (this.sharedData.ContainsKey(key) && !(this.sharedData[key] != val))
      return;
    this.sharedData[key] = val;
    this.OnModified();
  }

  public abstract void Save();

  protected virtual void OnModified()
  {
    if (this.responder == null)
      return;
    this.responder.OnModified(this);
  }

  [Serializable]
  private class SharedDataSerializableBlob
  {
    [SerializeField]
    private CustomSharedData.SharedDataSerializablePair[] pairs;

    public static CustomSharedData.SharedDataSerializableBlob FromSharedData(
      Dictionary<string, string> sharedData)
    {
      List<CustomSharedData.SharedDataSerializablePair> serializablePairList = new List<CustomSharedData.SharedDataSerializablePair>();
      foreach (KeyValuePair<string, string> keyValuePair in sharedData)
      {
        if (keyValuePair.Key == null)
          Debug.LogErrorFormat("Null key found in shared data");
        else if (keyValuePair.Value == null)
          Debug.LogErrorFormat("Null value for key '{0}' found in shared data");
        else
          serializablePairList.Add(new CustomSharedData.SharedDataSerializablePair()
          {
            Key = keyValuePair.Key,
            Value = keyValuePair.Value
          });
      }
      return new CustomSharedData.SharedDataSerializableBlob()
      {
        pairs = serializablePairList.ToArray()
      };
    }

    public void ToSharedData(Dictionary<string, string> sharedData)
    {
      sharedData.Clear();
      for (int index = 0; this.pairs != null && index < this.pairs.Length; ++index)
      {
        CustomSharedData.SharedDataSerializablePair pair = this.pairs[index];
        if (pair.Key == null)
          Debug.LogErrorFormat("Null key found in shared data");
        else if (pair.Value == null)
          Debug.LogErrorFormat("Null value for key '{0}' found in shared data", (object) pair.Key);
        else if (sharedData.ContainsKey(pair.Key))
          Debug.LogErrorFormat("Duplicate key '{0}' found in shared data", (object) pair.Key);
        else
          sharedData.Add(pair.Key, pair.Value);
      }
    }
  }

  [Serializable]
  private struct SharedDataSerializablePair
  {
    public string Key;
    public string Value;
  }

  public interface IResponder
  {
    void OnModified(CustomSharedData sharedData);
  }
}
