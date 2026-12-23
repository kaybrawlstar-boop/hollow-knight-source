// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Vector3Lerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[HutongGames.PlayMaker.Tooltip("Linearly interpolates between 2 vectors.")]
public class Vector3Lerp : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("First Vector.")]
  public FsmVector3 fromVector;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Second Vector.")]
  public FsmVector3 toVector;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Interpolate between From Vector and ToVector by this amount. Value is clamped to 0-1 range. 0 = From Vector; 1 = To Vector; 0.5 = half way between.")]
  public FsmFloat amount;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in this vector variable.")]
  public FsmVector3 storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if any of the values are changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    FsmVector3 fsmVector3_1 = new FsmVector3();
    fsmVector3_1.UseVariable = true;
    this.fromVector = fsmVector3_1;
    FsmVector3 fsmVector3_2 = new FsmVector3();
    fsmVector3_2.UseVariable = true;
    this.toVector = fsmVector3_2;
    this.storeResult = (FsmVector3) null;
    this.everyFrame = true;
  }

  public override void OnEnter()
  {
    this.DoVector3Lerp();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoVector3Lerp();

  private void DoVector3Lerp()
  {
    this.storeResult.Value = Vector3.Lerp(this.fromVector.Value, this.toVector.Value, this.amount.Value);
  }
}
