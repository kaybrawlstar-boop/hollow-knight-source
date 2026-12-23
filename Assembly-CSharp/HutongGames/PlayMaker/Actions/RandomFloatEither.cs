// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RandomFloatEither
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Sets a Float Variable to a random choice of two floats.")]
public class RandomFloatEither : FsmStateAction
{
  [RequiredField]
  public FsmFloat value1;
  [RequiredField]
  public FsmFloat value2;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeResult;

  public override void Reset()
  {
    this.value1 = (FsmFloat) 0.0f;
    this.value2 = (FsmFloat) 1f;
    this.storeResult = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.storeResult.Value = Random.Range(0, 100) >= 50 ? this.value2.Value : this.value1.Value;
    this.Finish();
  }
}
