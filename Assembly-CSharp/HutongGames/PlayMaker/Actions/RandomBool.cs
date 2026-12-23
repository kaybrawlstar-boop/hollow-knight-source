// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RandomBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Sets a Bool Variable to True or False randomly.")]
public class RandomBool : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;

  public override void Reset() => this.storeResult = (FsmBool) null;

  public override void OnEnter()
  {
    this.storeResult.Value = Random.Range(0, 100) < 50;
    this.Finish();
  }
}
