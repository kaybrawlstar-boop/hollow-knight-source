// Decompiled with JetBrains decompiler
// Type: MenuButtonIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (SpriteRenderer))]
public class MenuButtonIcon : ActionButtonIconBase
{
  public Platform.MenuActions menuAction;

  public override HeroActionButton Action
  {
    get
    {
      switch (Platform.Current.AcceptRejectInputStyle)
      {
        case Platform.AcceptRejectInputStyles.NonJapaneseStyle:
          switch (this.menuAction)
          {
            case Platform.MenuActions.Submit:
              return HeroActionButton.JUMP;
            case Platform.MenuActions.Cancel:
              return HeroActionButton.CAST;
          }
          break;
        case Platform.AcceptRejectInputStyles.JapaneseStyle:
          switch (this.menuAction)
          {
            case Platform.MenuActions.Submit:
              return HeroActionButton.CAST;
            case Platform.MenuActions.Cancel:
              return HeroActionButton.JUMP;
          }
          break;
      }
      return HeroActionButton.MENU_CANCEL;
    }
  }
}
