// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RandomlyFlipFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("50/50 chance to either leave a flaot as is or multiply it by -1")]
public class RandomlyFlipFloat : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmFloat storeResult;

  public override void Reset() => this.storeResult = (FsmFloat) null;

  public override void OnEnter()
  {
    if ((double) Random.value >= 0.5)
      this.storeResult.Value *= -1f;
    this.Finish();
  }
}
