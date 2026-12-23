// Decompiled with JetBrains decompiler
// Type: SetMenuButtonIconAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetMenuButtonIconAction : FsmStateAction
{
  public FsmGameObject target;
  [ObjectType(typeof (Platform.MenuActions))]
  public FsmEnum menuAction;

  public override void Reset()
  {
    this.target = (FsmGameObject) null;
    this.menuAction = (FsmEnum) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.target.Value)
    {
      MenuButtonIcon componentInChildren = this.target.Value.GetComponentInChildren<MenuButtonIcon>();
      if ((bool) (Object) componentInChildren)
      {
        componentInChildren.menuAction = (Platform.MenuActions) this.menuAction.Value;
        componentInChildren.RefreshButtonIcon();
      }
    }
    this.Finish();
  }
}
