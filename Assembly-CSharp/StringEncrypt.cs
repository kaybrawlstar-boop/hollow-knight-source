// Decompiled with JetBrains decompiler
// Type: StringEncrypt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Security.Cryptography;
using System.Text;

#nullable disable
public class StringEncrypt
{
  private static byte[] keyArray = Encoding.UTF8.GetBytes("UKu52ePUBwetZ9wNX88o54dnfKRu0T1l");

  public static string EncryptData(string toEncrypt)
  {
    byte[] bytes = Encoding.UTF8.GetBytes(toEncrypt);
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Key = StringEncrypt.keyArray;
    rijndaelManaged.Mode = CipherMode.ECB;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    byte[] inArray = rijndaelManaged.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
    return Convert.ToBase64String(inArray, 0, inArray.Length);
  }

  public static string DecryptData(string toDecrypt)
  {
    byte[] inputBuffer = Convert.FromBase64String(toDecrypt);
    RijndaelManaged rijndaelManaged = new RijndaelManaged();
    rijndaelManaged.Key = StringEncrypt.keyArray;
    rijndaelManaged.Mode = CipherMode.ECB;
    rijndaelManaged.Padding = PaddingMode.PKCS7;
    return Encoding.UTF8.GetString(rijndaelManaged.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length));
  }
}
