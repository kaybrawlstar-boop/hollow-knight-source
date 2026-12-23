// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dTextMeshGetScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/TextMesh")]
[HutongGames.PlayMaker.Tooltip("Get the scale of a TextMesh. \nNOTE: The Game Object must have a tk2dTextMesh attached.")]
public class Tk2dTextMeshGetScale : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dTextMesh component attached.")]
  [CheckForComponent(typeof (tk2dTextMesh))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The scale")]
  [UIHint(UIHint.Variable)]
  public FsmVector3 scale;
  [ActionSection("")]
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyframe;
  private GameObject go;
  private tk2dTextMesh _textMesh;

  private void _getTextMesh()
  {
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) this.go == (Object) null)
      return;
    this._textMesh = this.go.GetComponent<tk2dTextMesh>();
  }

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.scale = (FsmVector3) null;
    this.everyframe = false;
  }

  public override void OnEnter()
  {
    this._getTextMesh();
    this.DoGetScale();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetScale();

  private void DoGetScale()
  {
    if ((Object) this.go == (Object) null)
      return;
    if ((Object) this._textMesh == (Object) null)
    {
      Debug.Log((object) this._textMesh);
      this.LogError("Missing tk2dTextMesh component: " + this.go.name);
    }
    else
      this.scale.Value = this._textMesh.scale;
  }
}
