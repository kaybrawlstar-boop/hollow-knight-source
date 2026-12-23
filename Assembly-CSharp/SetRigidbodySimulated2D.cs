// Decompiled with JetBrains decompiler
// Type: SetRigidbodySimulated2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class SetRigidbodySimulated2D : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmBool isSimulated;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isSimulated = (FsmBool) true;
  }

  public override void OnEnter()
  {
    this.DoSetIsKinematic();
    this.Finish();
  }

  private void DoSetIsKinematic()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!(bool) (Object) ownerDefaultTarget)
      return;
    Rigidbody2D component = ownerDefaultTarget.GetComponent<Rigidbody2D>();
    if (!(bool) (Object) component)
      return;
    component.simulated = this.isSimulated.Value;
  }
}
