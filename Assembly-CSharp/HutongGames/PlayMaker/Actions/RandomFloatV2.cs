// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RandomFloatV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Sets a Float Variable to a random value between Min/Max.")]
public class RandomFloatV2 : FsmStateAction
{
  [RequiredField]
  public FsmFloat min;
  [RequiredField]
  public FsmFloat max;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.min = (FsmFloat) 0.0f;
    this.max = (FsmFloat) 1f;
    this.storeResult = (FsmFloat) null;
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    this.Randomise();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnFixedUpdate() => this.Randomise();

  private void Randomise() => this.storeResult.Value = Random.Range(this.min.Value, this.max.Value);
}
