// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListSetVertexPositions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Set mesh vertex positions based on vector3 found in an arrayList")]
public class ArrayListSetVertexPositions : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Target")]
  [HutongGames.PlayMaker.Tooltip("The GameObject to set the mesh vertex positions to")]
  [CheckForComponent(typeof (MeshFilter))]
  public FsmGameObject mesh;
  public bool everyFrame;
  private Mesh _mesh;
  private Vector3[] _vertices;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.mesh = (FsmGameObject) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.mesh.Value;
    if ((Object) gameObject == (Object) null)
    {
      this.Finish();
    }
    else
    {
      MeshFilter component = gameObject.GetComponent<MeshFilter>();
      if ((Object) component == (Object) null)
      {
        this.Finish();
      }
      else
      {
        this._mesh = component.mesh;
        if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
          this.SetVertexPositions();
        if (this.everyFrame)
          return;
        this.Finish();
      }
    }
  }

  public override void OnUpdate() => this.SetVertexPositions();

  public void SetVertexPositions()
  {
    if (!this.isProxyValid())
      return;
    this._vertices = new Vector3[this.proxy.arrayList.Count];
    int index = 0;
    foreach (Vector3 array in this.proxy.arrayList)
    {
      this._vertices[index] = array;
      ++index;
    }
    this._mesh.vertices = this._vertices;
  }
}
