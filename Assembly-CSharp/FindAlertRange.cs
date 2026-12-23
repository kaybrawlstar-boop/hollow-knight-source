// Decompiled with JetBrains decompiler
// Type: FindAlertRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class FindAlertRange : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  [UIHint(UIHint.Variable)]
  [ObjectType(typeof (AlertRange))]
  public FsmObject storeResult;
  public string childName;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.storeResult = new FsmObject();
  }

  public override void OnEnter()
  {
    this.storeResult.Value = (Object) AlertRange.Find(this.target.GetSafe((FsmStateAction) this), this.childName);
    this.Finish();
  }
}
