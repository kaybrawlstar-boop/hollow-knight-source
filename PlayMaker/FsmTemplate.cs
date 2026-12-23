// Decompiled with JetBrains decompiler
// Type: FsmTemplate
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.PlayMaker;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public class FsmTemplate : ScriptableObject
{
  [SerializeField]
  [Delayed]
  private string category;
  public Fsm fsm;

  public string Category
  {
    get => this.category;
    set => this.category = value;
  }

  public void OnEnable()
  {
    if (this.fsm == null)
      return;
    this.fsm.UsedInTemplate = this;
  }
}
