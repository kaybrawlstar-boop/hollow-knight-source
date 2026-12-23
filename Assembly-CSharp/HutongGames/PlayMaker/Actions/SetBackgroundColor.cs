// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetBackgroundColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Camera)]
[HutongGames.PlayMaker.Tooltip("Sets the Background Color used by the Camera.")]
public class SetBackgroundColor : ComponentAction<Camera>
{
  [RequiredField]
  [CheckForComponent(typeof (Camera))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmColor backgroundColor;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.backgroundColor = (FsmColor) Color.black;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetBackgroundColor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetBackgroundColor();

  private void DoSetBackgroundColor()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.camera.backgroundColor = this.backgroundColor.Value;
  }
}
