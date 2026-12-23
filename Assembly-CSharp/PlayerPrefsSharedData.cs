// Decompiled with JetBrains decompiler
// Type: PlayerPrefsSharedData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Security.Cryptography;
using UnityEngine;

#nullable disable
public class PlayerPrefsSharedData : Platform.ISharedData
{
  private readonly RijndaelManaged cryptoSettings;

  public bool IsEncrypted => this.cryptoSettings != null;

  public PlayerPrefsSharedData(byte[] encryptionKey)
  {
    if (encryptionKey == null)
    {
      this.cryptoSettings = (RijndaelManaged) null;
    }
    else
    {
      this.cryptoSettings = new RijndaelManaged();
      this.cryptoSettings.Key = encryptionKey;
      this.cryptoSettings.Mode = CipherMode.ECB;
      this.cryptoSettings.Padding = PaddingMode.PKCS7;
    }
  }

  private string ReadEncrypted(string key)
  {
    string encryptedString = PlayerPrefs.GetString(Encryption.Encrypt(key), "");
    return string.IsNullOrEmpty(encryptedString) ? (string) null : Encryption.Decrypt(encryptedString);
  }

  private void WriteEncrypted(string key, string val)
  {
    PlayerPrefs.SetString(Encryption.Encrypt(key), Encryption.Encrypt(val));
  }

  public bool HasKey(string key) => PlayerPrefs.HasKey(key);

  public void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);

  public void DeleteAll() => PlayerPrefs.DeleteAll();

  public bool GetBool(string key, bool def) => this.GetInt(key, def ? 1 : 0) > 0;

  public void SetBool(string key, bool val) => this.SetInt(key, val ? 1 : 0);

  public int GetInt(string key, int def)
  {
    if (!this.IsEncrypted)
      return PlayerPrefs.GetInt(key, def);
    string s = this.ReadEncrypted(key);
    int result;
    return s == null || !int.TryParse(s, out result) ? def : result;
  }

  public void SetInt(string key, int val)
  {
    if (this.IsEncrypted)
      this.WriteEncrypted(key, val.ToString());
    else
      PlayerPrefs.SetInt(key, val);
  }

  public float GetFloat(string key, float def)
  {
    if (!this.IsEncrypted)
      return PlayerPrefs.GetFloat(key, def);
    string s = this.ReadEncrypted(key);
    float result;
    return s == null || !float.TryParse(s, out result) ? def : result;
  }

  public void SetFloat(string key, float val)
  {
    if (this.IsEncrypted)
      this.WriteEncrypted(key, val.ToString());
    else
      PlayerPrefs.SetFloat(key, val);
  }

  public string GetString(string key, string def)
  {
    return this.IsEncrypted ? this.ReadEncrypted(key) ?? def : PlayerPrefs.GetString(key, def);
  }

  public void SetString(string key, string val)
  {
    if (this.IsEncrypted)
      this.WriteEncrypted(key, val);
    else
      PlayerPrefs.SetString(key, val);
  }

  public void Save() => PlayerPrefs.Save();
}
