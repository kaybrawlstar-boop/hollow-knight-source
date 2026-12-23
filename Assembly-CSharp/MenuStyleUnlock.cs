// Decompiled with JetBrains decompiler
// Type: MenuStyleUnlock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class MenuStyleUnlock : MonoBehaviour
{
  public string unlockKey = "";

  private void Start()
  {
    MenuStyleUnlock.Unlock(this.unlockKey);
    if (GameManager.instance.GetPlayerDataInt("permadeathMode") != 1)
      return;
    MenuStyleUnlock.Unlock("steelSoulMenu");
  }

  public static void Unlock(string key)
  {
    if (!(key != "") || Platform.Current.EncryptedSharedData.GetInt(key, 0) != 0)
      return;
    Platform.Current.SharedData.SetString("unlockedMenuStyle", key);
    Platform.Current.EncryptedSharedData.SetInt(key, 1);
  }
}
