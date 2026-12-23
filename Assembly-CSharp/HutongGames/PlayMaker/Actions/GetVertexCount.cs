// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVertexCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Mesh")]
[HutongGames.PlayMaker.Tooltip("Gets the number of vertices in a GameObject's mesh. Useful in conjunction with GetVertexPosition.")]
public class GetVertexCount : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (MeshFilter))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to check.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the vertex count in a variable.")]
  public FsmInt storeCount;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.storeCount = (FsmInt) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetVertexCount();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetVertexCount();

  private void DoGetVertexCount()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) null))
      return;
    MeshFilter component = ownerDefaultTarget.GetComponent<MeshFilter>();
    if ((Object) component == (Object) null)
      this.LogError("Missing MeshFilter!");
    else
      this.storeCount.Value = component.mesh.vertexCount;
  }
}
