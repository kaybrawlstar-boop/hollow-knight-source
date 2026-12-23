// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMouseY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Gets the Y Position of the mouse and stores it in a Float Variable.")]
public class GetMouseY : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeResult;
  public bool normalize;

  public override void Reset()
  {
    this.storeResult = (FsmFloat) null;
    this.normalize = true;
  }

  public override void OnEnter() => this.DoGetMouseY();

  public override void OnUpdate() => this.DoGetMouseY();

  private void DoGetMouseY()
  {
    if (this.storeResult == null)
      return;
    float y = Input.mousePosition.y;
    if (this.normalize)
      y /= (float) Screen.height;
    this.storeResult.Value = y;
  }
}
