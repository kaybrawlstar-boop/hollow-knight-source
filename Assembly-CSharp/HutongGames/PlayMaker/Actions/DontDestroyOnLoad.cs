// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DontDestroyOnLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Level)]
[HutongGames.PlayMaker.Tooltip("Makes the Game Object not be destroyed automatically when loading a new scene.")]
public class DontDestroyOnLoad : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to mark as DontDestroyOnLoad.")]
  public FsmOwnerDefault gameObject;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

  public override void OnEnter()
  {
    Object.DontDestroyOnLoad((Object) this.Owner.transform.root.gameObject);
    this.Finish();
  }
}
