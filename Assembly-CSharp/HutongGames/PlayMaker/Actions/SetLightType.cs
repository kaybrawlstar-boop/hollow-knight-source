// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetLightType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Lights)]
[HutongGames.PlayMaker.Tooltip("Set Spot, Directional, or Point Light type.")]
public class SetLightType : ComponentAction<Light>
{
  [RequiredField]
  [CheckForComponent(typeof (Light))]
  public FsmOwnerDefault gameObject;
  [ObjectType(typeof (LightType))]
  public FsmEnum lightType;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.lightType = (FsmEnum) (Enum) (Enum) LightType.Point;
  }

  public override void OnEnter()
  {
    this.DoSetLightType();
    this.Finish();
  }

  private void DoSetLightType()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.light.type = (LightType) this.lightType.Value;
  }
}
