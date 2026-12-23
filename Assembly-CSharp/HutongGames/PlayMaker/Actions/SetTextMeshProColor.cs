// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetTextMeshProColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("TextMeshPro")]
[HutongGames.PlayMaker.Tooltip("Set TextMeshPro color.")]
public class SetTextMeshProColor : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmColor color;
  public bool everyFrame;
  private GameObject go;
  private TextMeshPro textMesh;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.color = (FsmColor) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (this.gameObject != null)
    {
      this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      this.textMesh = this.go.GetComponent<TextMeshPro>();
      if ((Object) this.textMesh != (Object) null)
        this.textMesh.color = this.color.Value;
    }
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.gameObject != null)
    {
      this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      this.textMesh = this.go.GetComponent<TextMeshPro>();
      if ((Object) this.textMesh != (Object) null)
        this.textMesh.color = this.color.Value;
    }
    if (this.everyFrame)
      return;
    this.Finish();
  }
}
