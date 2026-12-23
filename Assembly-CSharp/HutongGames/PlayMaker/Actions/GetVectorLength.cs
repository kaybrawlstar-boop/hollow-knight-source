// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetVectorLength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Vector3)]
[Tooltip("Get Vector3 Length.")]
public class GetVectorLength : FsmStateAction
{
  public FsmVector3 vector3;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeLength;

  public override void Reset()
  {
    this.vector3 = (FsmVector3) null;
    this.storeLength = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.DoVectorLength();
    this.Finish();
  }

  private void DoVectorLength()
  {
    if (this.vector3 == null || this.storeLength == null)
      return;
    this.storeLength.Value = this.vector3.Value.magnitude;
  }
}
