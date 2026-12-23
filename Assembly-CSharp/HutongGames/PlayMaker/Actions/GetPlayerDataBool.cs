// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetPlayerDataBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("PlayerData")]
[HutongGames.PlayMaker.Tooltip("Sends a Message to PlayerData to send and receive data.")]
public class GetPlayerDataBool : FsmStateAction
{
  [RequiredField]
  public FsmString boolName;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmBool storeValue;

  public override void Reset()
  {
    this.boolName = (FsmString) null;
    this.storeValue = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameManager instance = GameManager.instance;
    if ((Object) instance == (Object) null)
    {
      Debug.Log((object) "GameManager could not be found");
    }
    else
    {
      this.storeValue.Value = instance.GetPlayerDataBool(this.boolName.Value);
      this.Finish();
    }
  }
}
