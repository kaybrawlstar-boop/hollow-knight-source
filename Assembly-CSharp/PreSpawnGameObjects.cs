// Decompiled with JetBrains decompiler
// Type: PreSpawnGameObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class PreSpawnGameObjects : FsmStateAction
{
  public FsmGameObject prefab;
  [UIHint(UIHint.Variable)]
  [ArrayEditor(VariableType.GameObject, "", 0, 0, 65536 /*0x010000*/)]
  public FsmArray storeArray;
  public FsmInt spawnAmount;
  public FsmInt spawnAmountMultiplier;

  public override void Reset()
  {
    this.prefab = (FsmGameObject) null;
    this.storeArray = (FsmArray) null;
    this.spawnAmount = (FsmInt) null;
    this.spawnAmountMultiplier = (FsmInt) 1;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.prefab.Value && !this.storeArray.IsNone && this.spawnAmount.Value > 0 && this.spawnAmountMultiplier.Value > 0)
    {
      int newLength = this.spawnAmount.Value * this.spawnAmountMultiplier.Value;
      this.storeArray.Resize(newLength);
      for (int index = 0; index < newLength; ++index)
      {
        this.storeArray.Values[index] = (object) Object.Instantiate<GameObject>(this.prefab.Value);
        ((GameObject) this.storeArray.Values[index]).SetActive(false);
      }
    }
    this.Finish();
  }
}
