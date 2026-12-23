// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CreatePool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Object Pool")]
[HutongGames.PlayMaker.Tooltip("Creates an Object Pool")]
public class CreatePool : FsmStateAction
{
  public override void OnEnter()
  {
    if ((Object) this.Owner != (Object) null)
      this.Owner.Recycle();
    this.Finish();
  }
}
