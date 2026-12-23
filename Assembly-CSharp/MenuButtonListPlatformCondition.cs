// Decompiled with JetBrains decompiler
// Type: MenuButtonListPlatformCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class MenuButtonListPlatformCondition : MenuButtonListCondition
{
  public MenuButtonListPlatformCondition.PlatformBoolPair[] platforms;
  [Space]
  public bool defaultActivation = true;

  public override bool IsFulfilled()
  {
    RuntimePlatform platform1 = Application.platform;
    bool flag = this.defaultActivation;
    foreach (MenuButtonListPlatformCondition.PlatformBoolPair platform2 in this.platforms)
    {
      if (platform2.platform == platform1)
      {
        flag = platform2.activate;
        break;
      }
    }
    return flag;
  }

  [Serializable]
  public struct PlatformBoolPair
  {
    public RuntimePlatform platform;
    public bool activate;
  }
}
