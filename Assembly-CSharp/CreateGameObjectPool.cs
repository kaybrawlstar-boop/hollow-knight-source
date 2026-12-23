// Decompiled with JetBrains decompiler
// Type: CreateGameObjectPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CreateGameObjectPool : FsmStateAction
{
  public FsmGameObject prefab;
  public FsmInt amount;
  public FsmBool useExisting;

  public override void Reset()
  {
    this.prefab = (FsmGameObject) null;
    this.amount = (FsmInt) null;
    this.useExisting = new FsmBool((FsmBool) true);
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.prefab.Value)
    {
      int initialPoolSize = this.amount.Value;
      if (this.useExisting.Value)
      {
        List<GameObject> pooled = ObjectPool.GetPooled(this.prefab.Value, (List<GameObject>) null, false);
        initialPoolSize -= pooled.Count;
      }
      if (initialPoolSize > 0)
        ObjectPool.CreatePool(this.prefab.Value, initialPoolSize);
    }
    this.Finish();
  }
}
