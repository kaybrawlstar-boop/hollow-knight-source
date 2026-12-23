// Decompiled with JetBrains decompiler
// Type: SecurePlayerPrefsDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using SecPlayerPrefs;
using UnityEngine;

#nullable disable
public class SecurePlayerPrefsDemo : MonoBehaviour
{
  private void Start()
  {
    SecurePlayerPrefs.SetFloat("float", 0.1f);
    SecurePlayerPrefs.SetBool("bool", true);
    SecurePlayerPrefs.SetInt("int", 100);
    SecurePlayerPrefs.SetString("string", "amazing!");
    Debug.Log((object) SecurePlayerPrefs.GetFloat("float"));
    Debug.Log((object) SecurePlayerPrefs.GetBool("bool"));
    Debug.Log((object) SecurePlayerPrefs.GetInt("int"));
    Debug.Log((object) SecurePlayerPrefs.GetString("string"));
    SecureplayerPrefsDemoClass secureplayerPrefsDemoClass1 = new SecureplayerPrefsDemoClass();
    SecureDataManager<SecureplayerPrefsDemoClass> secureDataManager = new SecureDataManager<SecureplayerPrefsDemoClass>("name");
    secureplayerPrefsDemoClass1.incremental = true;
    secureplayerPrefsDemoClass1.playID = "tester";
    secureplayerPrefsDemoClass1.type = 10;
    SecureplayerPrefsDemoClass stats = secureplayerPrefsDemoClass1;
    secureDataManager.Save(stats);
    SecureplayerPrefsDemoClass secureplayerPrefsDemoClass2 = new SecureDataManager<SecureplayerPrefsDemoClass>("name").Get();
    Debug.Log((object) secureplayerPrefsDemoClass2.incremental);
    Debug.Log((object) secureplayerPrefsDemoClass2.type);
    Debug.Log((object) secureplayerPrefsDemoClass2.playID);
  }
}
