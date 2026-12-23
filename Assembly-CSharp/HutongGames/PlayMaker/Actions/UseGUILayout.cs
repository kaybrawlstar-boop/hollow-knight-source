// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.UseGUILayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUILayout)]
[Tooltip("Turn GUILayout on/off. If you don't use GUILayout actions you can get some performace back by turning GUILayout off. This can make a difference on iOS platforms.")]
public class UseGUILayout : FsmStateAction
{
  [RequiredField]
  public bool turnOffGUIlayout;

  public override void Reset() => this.turnOffGUIlayout = true;

  public override void OnEnter()
  {
    this.Fsm.Owner.useGUILayout = !this.turnOffGUIlayout;
    this.Finish();
  }
}
