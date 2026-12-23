// Decompiled with JetBrains decompiler
// Type: PlatformSpecificLocalisation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class PlatformSpecificLocalisation : MonoBehaviour
{
  public PlatformSpecificLocalisation.PlatformKey[] platformKeys;

  private void Awake()
  {
    AutoLocalizeTextUI component1 = this.GetComponent<AutoLocalizeTextUI>();
    SetTextMeshProGameText component2 = this.GetComponent<SetTextMeshProGameText>();
    if (!((UnityEngine.Object) component1 != (UnityEngine.Object) null) && !((UnityEngine.Object) component2 != (UnityEngine.Object) null))
      return;
    foreach (PlatformSpecificLocalisation.PlatformKey platformKey in this.platformKeys)
    {
      if (platformKey.platform == Application.platform)
      {
        if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
        {
          component1.sheetTitle = platformKey.sheetTitle;
          component1.textKey = platformKey.textKey;
        }
        if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
          break;
        component2.sheetName = platformKey.sheetTitle;
        component2.convName = platformKey.textKey;
        break;
      }
    }
  }

  [Serializable]
  public struct PlatformKey
  {
    public RuntimePlatform platform;
    public string sheetTitle;
    public string textKey;
  }
}
