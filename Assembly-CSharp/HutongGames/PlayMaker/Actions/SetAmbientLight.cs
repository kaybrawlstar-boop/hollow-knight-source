// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAmbientLight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.RenderSettings)]
[HutongGames.PlayMaker.Tooltip("Sets the Ambient Light Color for the scene.")]
public class SetAmbientLight : FsmStateAction
{
  [RequiredField]
  public FsmColor ambientColor;
  public bool everyFrame;

  public override void Reset()
  {
    this.ambientColor = (FsmColor) Color.gray;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetAmbientColor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetAmbientColor();

  private void DoSetAmbientColor() => RenderSettings.ambientLight = this.ambientColor.Value;
}
