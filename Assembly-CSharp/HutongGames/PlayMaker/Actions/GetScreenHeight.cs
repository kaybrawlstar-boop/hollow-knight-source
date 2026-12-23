// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetScreenHeight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Application)]
[HutongGames.PlayMaker.Tooltip("Gets the Height of the Screen in pixels.")]
public class GetScreenHeight : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeScreenHeight;

  public override void Reset() => this.storeScreenHeight = (FsmFloat) null;

  public override void OnEnter()
  {
    this.storeScreenHeight.Value = (float) Screen.height;
    this.Finish();
  }
}
