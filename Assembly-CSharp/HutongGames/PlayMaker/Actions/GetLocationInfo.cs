// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetLocationInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Device)]
[Tooltip("Gets Location Info from a mobile device. NOTE: Use StartLocationService before trying to get location info.")]
public class GetLocationInfo : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmVector3 vectorPosition;
  [UIHint(UIHint.Variable)]
  public FsmFloat longitude;
  [UIHint(UIHint.Variable)]
  public FsmFloat latitude;
  [UIHint(UIHint.Variable)]
  public FsmFloat altitude;
  [UIHint(UIHint.Variable)]
  public FsmFloat horizontalAccuracy;
  [UIHint(UIHint.Variable)]
  public FsmFloat verticalAccuracy;
  [Tooltip("Event to send if the location cannot be queried.")]
  public FsmEvent errorEvent;

  public override void Reset()
  {
    this.longitude = (FsmFloat) null;
    this.latitude = (FsmFloat) null;
    this.altitude = (FsmFloat) null;
    this.horizontalAccuracy = (FsmFloat) null;
    this.verticalAccuracy = (FsmFloat) null;
    this.errorEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.DoGetLocationInfo();
    this.Finish();
  }

  private void DoGetLocationInfo()
  {
  }
}
