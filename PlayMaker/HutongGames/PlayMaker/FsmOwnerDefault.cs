// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmOwnerDefault
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmOwnerDefault
{
  [SerializeField]
  private OwnerDefaultOption ownerOption;
  [SerializeField]
  private FsmGameObject gameObject;

  public OwnerDefaultOption OwnerOption
  {
    get => this.ownerOption;
    set => this.ownerOption = value;
  }

  public FsmGameObject GameObject
  {
    get => this.gameObject;
    set => this.gameObject = value;
  }

  public FsmOwnerDefault()
  {
    this.ownerOption = OwnerDefaultOption.UseOwner;
    this.gameObject = new FsmGameObject(string.Empty);
  }

  public FsmOwnerDefault(FsmOwnerDefault source)
  {
    if (source == null)
      return;
    this.ownerOption = source.ownerOption;
    this.gameObject = new FsmGameObject(source.GameObject);
  }
}
