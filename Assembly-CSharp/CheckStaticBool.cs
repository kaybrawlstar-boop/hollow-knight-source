// Decompiled with JetBrains decompiler
// Type: CheckStaticBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
public class CheckStaticBool : FsmStateAction
{
  public FsmString variableName;
  public FsmEvent trueEvent;
  public FsmEvent falseEvent;

  public override void Reset()
  {
    this.variableName = (FsmString) null;
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (!this.variableName.IsNone && StaticVariableList.Exists(this.variableName.Value) && StaticVariableList.GetValue<bool>(this.variableName.Value))
      this.Fsm.Event(this.trueEvent);
    this.Fsm.Event(this.falseEvent);
    this.Finish();
  }
}
