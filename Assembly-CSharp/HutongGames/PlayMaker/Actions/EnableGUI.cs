// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.EnableGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[Tooltip("Enables/Disables the PlayMakerGUI component in the scene. Note, you need a PlayMakerGUI component in the scene to see OnGUI actions. However, OnGUI can be very expensive on mobile devices. This action lets you turn OnGUI on/off (e.g., turn it on for a menu, and off during gameplay).")]
public class EnableGUI : FsmStateAction
{
  [Tooltip("Set to True to enable, False to disable.")]
  public FsmBool enableGUI;

  public override void Reset() => this.enableGUI = (FsmBool) true;

  public override void OnEnter()
  {
    PlayMakerGUI.Instance.enabled = this.enableGUI.Value;
    this.Finish();
  }
}
