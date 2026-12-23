// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetLightCookie
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Lights)]
[HutongGames.PlayMaker.Tooltip("Sets the Texture projected by a Light.")]
public class SetLightCookie : ComponentAction<Light>
{
  [RequiredField]
  [CheckForComponent(typeof (Light))]
  public FsmOwnerDefault gameObject;
  public FsmTexture lightCookie;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.lightCookie = (FsmTexture) null;
  }

  public override void OnEnter()
  {
    this.DoSetLightCookie();
    this.Finish();
  }

  private void DoSetLightCookie()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.light.cookie = this.lightCookie.Value;
  }
}
