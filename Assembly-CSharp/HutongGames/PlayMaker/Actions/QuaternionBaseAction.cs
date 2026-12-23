// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.QuaternionBaseAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class QuaternionBaseAction : FsmStateAction
{
  [Tooltip("Repeat every frame. Useful if any of the values are changing.")]
  public bool everyFrame;
  [Tooltip("Defines how to perform the action when 'every Frame' is enabled.")]
  public QuaternionBaseAction.everyFrameOptions everyFrameOption;

  public override void Awake()
  {
    if (!this.everyFrame)
      return;
    switch (this.everyFrameOption)
    {
      case QuaternionBaseAction.everyFrameOptions.FixedUpdate:
        this.Fsm.HandleFixedUpdate = true;
        break;
      case QuaternionBaseAction.everyFrameOptions.LateUpdate:
        this.Fsm.HandleLateUpdate = true;
        break;
    }
  }

  public enum everyFrameOptions
  {
    Update,
    FixedUpdate,
    LateUpdate,
  }
}
