// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendEnemyMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
[HutongGames.PlayMaker.Tooltip("Hook for enemy messages for scripts. Translates messages into appropriate method calls.")]
public class SendEnemyMessage : FsmStateAction
{
  public FsmGameObject Target;
  public FsmString EventString;

  public override void Reset()
  {
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.Target = fsmGameObject;
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.EventString = fsmString;
  }

  public override void OnEnter()
  {
    GameObject target = this.Target.Value;
    string str = this.EventString.Value;
    if ((Object) target != (Object) null && !string.IsNullOrEmpty(str))
    {
      switch (str)
      {
        case "GO LEFT":
          SendEnemyMessage.SendWalkerGoInDirection(target, -1);
          break;
        case "GO RIGHT":
          SendEnemyMessage.SendWalkerGoInDirection(target, 1);
          break;
      }
    }
    this.Finish();
  }

  private static void SendWalkerGoInDirection(GameObject target, int facing)
  {
    Walker component = target.GetComponent<Walker>();
    if (!((Object) component != (Object) null))
      return;
    component.RecieveGoMessage(facing);
  }
}
