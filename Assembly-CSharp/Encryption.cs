// Decompiled with JetBrains decompiler
// Type: Encryption
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Security.Cryptography;
using System.Text;

#nullable disable
public static class Encryption
{
  private static readonly byte[] KeyArray = Encoding.UTF8.GetBytes("UKu52ePUBwetZ9wNX88o54dnfKRu0T1l");

  public static byte[] Encrypt(byte[] decryptedBytes)
  {
    using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
    {
      rijndaelManaged.Key = Encryption.KeyArray;
      rijndaelManaged.Mode = CipherMode.ECB;
      rijndaelManaged.Padding = PaddingMode.PKCS7;
      return rijndaelManaged.CreateEncryptor().TransformFinalBlock(decryptedBytes, 0, decryptedBytes.Length);
    }
  }

  public static byte[] Decrypt(byte[] encryptedBytes)
  {
    using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
    {
      rijndaelManaged.Key = Encryption.KeyArray;
      rijndaelManaged.Mode = CipherMode.ECB;
      rijndaelManaged.Padding = PaddingMode.PKCS7;
      return rijndaelManaged.CreateDecryptor().TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
    }
  }

  public static string Encrypt(string unencryptedString)
  {
    byte[] inArray = Encryption.Encrypt(Encoding.UTF8.GetBytes(unencryptedString));
    return Convert.ToBase64String(inArray, 0, inArray.Length);
  }

  public static string Decrypt(string encryptedString)
  {
    return Encoding.UTF8.GetString(Encryption.Decrypt(Convert.FromBase64String(encryptedString)));
  }
}
