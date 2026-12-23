// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetACosine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Trigonometry)]
[HutongGames.PlayMaker.Tooltip("Get the Arc Cosine. You can get the result in degrees, simply check on the RadToDeg conversion")]
public class GetACosine : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The value of the cosine")]
  public FsmFloat Value;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
  public FsmFloat angle;
  [HutongGames.PlayMaker.Tooltip("Check on if you want the angle expressed in degrees.")]
  public FsmBool RadToDeg;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.angle = (FsmFloat) null;
    this.RadToDeg = (FsmBool) true;
    this.everyFrame = false;
    this.Value = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.DoACosine();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoACosine();

  private void DoACosine()
  {
    float num = Mathf.Acos(this.Value.Value);
    if (this.RadToDeg.Value)
      num *= 57.29578f;
    this.angle.Value = num;
  }
}
