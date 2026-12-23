// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.iTweenScaleUpdate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("iTween")]
[HutongGames.PlayMaker.Tooltip("CSimilar to ScaleTo but incredibly less expensive for usage inside the Update function or similar looping situations involving a 'live' set of changing values. Does not utilize an EaseType.")]
public class iTweenScaleUpdate : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Scale To a transform scale.")]
  public FsmGameObject transformScale;
  [HutongGames.PlayMaker.Tooltip("A scale vector the GameObject will animate To.")]
  public FsmVector3 vectorScale;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the animation will take to complete. If transformScale is set, this is used as an offset.")]
  public FsmFloat time;
  private Hashtable hash;
  private GameObject go;

  public override void Reset()
  {
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.transformScale = fsmGameObject;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.vectorScale = fsmVector3;
    this.time = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    this.hash = new Hashtable();
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) this.go == (Object) null)
    {
      this.Finish();
    }
    else
    {
      if (this.transformScale.IsNone)
        this.hash.Add((object) "scale", (object) (this.vectorScale.IsNone ? Vector3.zero : this.vectorScale.Value));
      else if (this.vectorScale.IsNone)
        this.hash.Add((object) "scale", (object) this.transformScale.Value.transform);
      else
        this.hash.Add((object) "scale", (object) (this.transformScale.Value.transform.localScale + this.vectorScale.Value));
      this.hash.Add((object) "time", (object) (float) (this.time.IsNone ? 1.0 : (double) this.time.Value));
      this.DoiTween();
    }
  }

  public override void OnExit()
  {
  }

  public override void OnUpdate()
  {
    this.hash.Remove((object) "scale");
    if (this.transformScale.IsNone)
      this.hash.Add((object) "scale", (object) (this.vectorScale.IsNone ? Vector3.zero : this.vectorScale.Value));
    else if (this.vectorScale.IsNone)
      this.hash.Add((object) "scale", (object) this.transformScale.Value.transform);
    else
      this.hash.Add((object) "scale", (object) (this.transformScale.Value.transform.localScale + this.vectorScale.Value));
    this.DoiTween();
  }

  private void DoiTween() => iTween.ScaleUpdate(this.go, this.hash);
}
