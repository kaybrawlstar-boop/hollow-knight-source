// Decompiled with JetBrains decompiler
// Type: GetNextPreSpawnedGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GetNextPreSpawnedGameObject : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [ArrayEditor(VariableType.GameObject, "", 0, 0, 65536 /*0x010000*/)]
  public FsmArray storedArray;
  public FsmVector3 spawnPosition;
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeObject;
  [UIHint(UIHint.Variable)]
  public FsmInt currentIndex;

  public override void Reset()
  {
    this.storedArray = (FsmArray) null;
    this.spawnPosition = (FsmVector3) null;
    this.storeObject = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    if (!this.currentIndex.IsNone && this.currentIndex.Value < this.storedArray.Length)
    {
      GameObject gameObject = (GameObject) this.storedArray.Values[this.currentIndex.Value];
      if (!this.spawnPosition.IsNone)
        gameObject.transform.position = this.spawnPosition.Value;
      gameObject.SetActive(true);
      this.storeObject.Value = gameObject;
      ++this.currentIndex.Value;
    }
    this.Finish();
  }
}
