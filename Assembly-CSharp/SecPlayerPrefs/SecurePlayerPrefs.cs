// Decompiled with JetBrains decompiler
// Type: SecPlayerPrefs.SecurePlayerPrefs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

#nullable disable
namespace SecPlayerPrefs;

public class SecurePlayerPrefs : ScriptableObject
{
  private static readonly byte[] Salt = new byte[17]
  {
    (byte) 10,
    (byte) 20,
    (byte) 30,
    (byte) 40,
    (byte) 50,
    (byte) 60,
    (byte) 70,
    (byte) 80 /*0x50*/,
    (byte) 90,
    (byte) 12,
    (byte) 13,
    (byte) 14,
    (byte) 15,
    (byte) 16 /*0x10*/,
    (byte) 17,
    (byte) 18,
    (byte) 19
  };
  private static byte[] keyArray = Encoding.UTF8.GetBytes("UKu52ePUBwetZ9wNX88o54dnfKRu0T1l");

  private static string Encrypt(string toEncrypt)
  {
    byte[] bytes = Encoding.UTF8.GetBytes(toEncrypt);
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Key = SecurePlayerPrefs.keyArray;
    rijndaelManaged.Mode = CipherMode.ECB;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    byte[] inArray = rijndaelManaged.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
    return Convert.ToBase64String(inArray, 0, inArray.Length);
  }

  private static string Decrypt(string toDecrypt)
  {
    byte[] inputBuffer = Convert.FromBase64String(toDecrypt);
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Key = SecurePlayerPrefs.keyArray;
    rijndaelManaged.Mode = CipherMode.ECB;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    return Encoding.UTF8.GetString(rijndaelManaged.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length));
  }

  private static string UTF8ByteArrayToString(byte[] characters)
  {
    return new UTF8Encoding().GetString(characters);
  }

  private static byte[] StringToUTF8ByteArray(string pXmlString)
  {
    return new UTF8Encoding().GetBytes(pXmlString);
  }

  public static void SetInt(string Key, int Value)
  {
    PlayerPrefs.SetString(SecurePlayerPrefs.Encrypt(Key), SecurePlayerPrefs.Encrypt(Value.ToString()));
  }

  public static void SetString(string Key, string Value)
  {
    PlayerPrefs.SetString(SecurePlayerPrefs.Encrypt(Key), SecurePlayerPrefs.Encrypt(Value));
  }

  public static void SetFloat(string Key, float Value)
  {
    PlayerPrefs.SetString(SecurePlayerPrefs.Encrypt(Key), SecurePlayerPrefs.Encrypt(Value.ToString()));
  }

  public static void SetBool(string Key, bool Value)
  {
    PlayerPrefs.SetString(SecurePlayerPrefs.Encrypt(Key), SecurePlayerPrefs.Encrypt(Value.ToString()));
  }

  public static string GetString(string Key)
  {
    string toDecrypt = PlayerPrefs.GetString(SecurePlayerPrefs.Encrypt(Key));
    return toDecrypt == "" ? "" : SecurePlayerPrefs.Decrypt(toDecrypt);
  }

  public static int GetInt(string Key)
  {
    string toDecrypt = PlayerPrefs.GetString(SecurePlayerPrefs.Encrypt(Key));
    return toDecrypt == "" ? 0 : int.Parse(SecurePlayerPrefs.Decrypt(toDecrypt));
  }

  public static float GetFloat(string Key)
  {
    string toDecrypt = PlayerPrefs.GetString(SecurePlayerPrefs.Encrypt(Key));
    return toDecrypt == "" ? 0.0f : float.Parse(SecurePlayerPrefs.Decrypt(toDecrypt));
  }

  public static bool GetBool(string Key)
  {
    string toDecrypt = PlayerPrefs.GetString(SecurePlayerPrefs.Encrypt(Key));
    return !(toDecrypt == "") && bool.Parse(SecurePlayerPrefs.Decrypt(toDecrypt));
  }

  public static void DeleteKey(string Key) => PlayerPrefs.DeleteKey(SecurePlayerPrefs.Encrypt(Key));

  public static void DeleteAll() => PlayerPrefs.DeleteAll();

  public static void Save() => PlayerPrefs.Save();

  public static bool HasKey(string Key) => PlayerPrefs.HasKey(SecurePlayerPrefs.Encrypt(Key));
}
