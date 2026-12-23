// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVertexPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Mesh")]
[HutongGames.PlayMaker.Tooltip("Gets the position of a vertex in a GameObject's mesh. Hint: Use GetVertexCount to get the number of vertices in a mesh.")]
public class GetVertexPosition : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (MeshFilter))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to check.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The index of the vertex.")]
  public FsmInt vertexIndex;
  [HutongGames.PlayMaker.Tooltip("Coordinate system to use.")]
  public Space space;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the vertex position in a variable.")]
  public FsmVector3 storePosition;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the mesh is animated.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.space = Space.World;
    this.storePosition = (FsmVector3) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetVertexPosition();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetVertexPosition();

  private void DoGetVertexPosition()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) null))
      return;
    MeshFilter component = ownerDefaultTarget.GetComponent<MeshFilter>();
    if ((Object) component == (Object) null)
    {
      this.LogError("Missing MeshFilter!");
    }
    else
    {
      switch (this.space)
      {
        case Space.World:
          Vector3 vertex = component.mesh.vertices[this.vertexIndex.Value];
          this.storePosition.Value = ownerDefaultTarget.transform.TransformPoint(vertex);
          break;
        case Space.Self:
          this.storePosition.Value = component.mesh.vertices[this.vertexIndex.Value];
          break;
      }
    }
  }
}
