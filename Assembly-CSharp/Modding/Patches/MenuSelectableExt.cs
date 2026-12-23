// Decompiled with JetBrains decompiler
// Type: Modding.Patches.MenuSelectableExt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using UnityEngine.UI;

#nullable disable
namespace Modding.Patches;

public static class MenuSelectableExt
{
  public static void SetDynamicMenuCancel(this MenuSelectable ms, MenuScreen to)
  {
    ms.cancelAction = CancelAction.GoToExtrasMenu;
    (ms as MenuSelectable).customCancelAction = (Action<MenuSelectable>) (self =>
    {
      UIManager instance = UIManager.instance;
      instance.StartMenuAnimationCoroutine(instance.GoToDynamicMenu(to));
    });
  }
}
