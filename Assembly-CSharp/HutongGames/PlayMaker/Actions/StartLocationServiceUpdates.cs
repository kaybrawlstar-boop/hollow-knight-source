// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StartLocationServiceUpdates
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Device)]
[Tooltip("Starts location service updates. Last location coordinates can be retrieved with GetLocationInfo.")]
public class StartLocationServiceUpdates : FsmStateAction
{
  [Tooltip("Maximum time to wait in seconds before failing.")]
  public FsmFloat maxWait;
  public FsmFloat desiredAccuracy;
  public FsmFloat updateDistance;
  [Tooltip("Event to send when the location services have started.")]
  public FsmEvent successEvent;
  [Tooltip("Event to send if the location services fail to start.")]
  public FsmEvent failedEvent;

  public override void Reset()
  {
    this.maxWait = (FsmFloat) 20f;
    this.desiredAccuracy = (FsmFloat) 10f;
    this.updateDistance = (FsmFloat) 10f;
    this.successEvent = (FsmEvent) null;
    this.failedEvent = (FsmEvent) null;
  }

  public override void OnEnter() => this.Finish();

  public override void OnUpdate()
  {
  }
}
