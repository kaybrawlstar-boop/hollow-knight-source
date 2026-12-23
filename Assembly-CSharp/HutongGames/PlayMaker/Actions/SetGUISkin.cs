// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetGUISkin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[HutongGames.PlayMaker.Tooltip("Sets the GUISkin used by GUI elements.")]
public class SetGUISkin : FsmStateAction
{
  [RequiredField]
  public GUISkin skin;
  public FsmBool applyGlobally;

  public override void Reset()
  {
    this.skin = (GUISkin) null;
    this.applyGlobally = (FsmBool) true;
  }

  public override void OnGUI()
  {
    if ((Object) this.skin != (Object) null)
      GUI.skin = this.skin;
    if (!this.applyGlobally.Value)
      return;
    PlayMakerGUI.GUISkin = this.skin;
    this.Finish();
  }
}
