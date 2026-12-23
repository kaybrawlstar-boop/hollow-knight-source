// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Bounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[HutongGames.PlayMaker.Tooltip("gets the local or gloabal bounding box measures")]
public class Bounds : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject1;
  [HutongGames.PlayMaker.Tooltip("gets the local or global bounding box scale")]
  public FsmVector3 scale;
  [HutongGames.PlayMaker.Tooltip("Should the scale be global? If it's rotated you probably want local axis for the scale")]
  public bool global;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject1 = (FsmOwnerDefault) null;
    this.everyFrame = false;
    this.global = false;
  }

  public void GetEm()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject1);
    if (this.global)
      this.scale.Value = ownerDefaultTarget.GetComponent<Renderer>().bounds.size;
    else
      this.scale.Value = ownerDefaultTarget.GetComponent<MeshFilter>().sharedMesh.bounds.size;
  }

  public override void OnEnter()
  {
    this.GetEm();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.GetEm();
}
