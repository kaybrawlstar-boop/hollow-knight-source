// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ObjectJitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Transform)]
[HutongGames.PlayMaker.Tooltip("Jitter an object around using its Transform.")]
public class ObjectJitter : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The game object to translate.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Jitter along x axis.")]
  public FsmFloat x;
  [HutongGames.PlayMaker.Tooltip("Jitter along y axis.")]
  public FsmFloat y;
  [HutongGames.PlayMaker.Tooltip("Jitter along z axis.")]
  public FsmFloat z;
  [HutongGames.PlayMaker.Tooltip("If true, don't jitter around start pos")]
  public FsmBool allowMovement;
  private float startX;
  private float startY;
  private float startZ;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmFloat fsmFloat1 = new FsmFloat();
    fsmFloat1.UseVariable = true;
    this.x = fsmFloat1;
    FsmFloat fsmFloat2 = new FsmFloat();
    fsmFloat2.UseVariable = true;
    this.y = fsmFloat2;
    FsmFloat fsmFloat3 = new FsmFloat();
    fsmFloat3.UseVariable = true;
    this.z = fsmFloat3;
  }

  public override void OnPreprocess() => this.Fsm.HandleFixedUpdate = true;

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this.startX = ownerDefaultTarget.transform.position.x;
    this.startY = ownerDefaultTarget.transform.position.y;
    this.startZ = ownerDefaultTarget.transform.position.z;
  }

  public override void OnFixedUpdate() => this.DoTranslate();

  private void DoTranslate()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    if (this.allowMovement.Value)
    {
      ownerDefaultTarget.transform.Translate(Random.Range(-this.x.Value, this.x.Value), Random.Range(-this.y.Value, this.y.Value), Random.Range(-this.z.Value, this.z.Value));
    }
    else
    {
      Vector3 vector3 = new Vector3(this.startX + Random.Range(-this.x.Value, this.x.Value), this.startY + Random.Range(-this.y.Value, this.y.Value), this.startZ + Random.Range(-this.z.Value, this.z.Value));
      ownerDefaultTarget.transform.position = vector3;
    }
  }
}
