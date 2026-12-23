// Decompiled with JetBrains decompiler
// Type: SendEventToRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SendEventToRegister : FsmStateAction
{
  public FsmString eventName;

  public override void Reset() => this.eventName = new FsmString();

  public override void OnEnter()
  {
    if (this.eventName.Value != "")
      EventRegister.SendEvent(this.eventName.Value);
    this.Finish();
  }
}
