// Decompiled with JetBrains decompiler
// Type: SendFSMEventOnEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SendFSMEventOnEntry : MonoBehaviour
{
  public PlayMakerFSM fsm;
  public string fsmEvent;

  private void OnTriggerEnter2D(Collider2D collision) => this.fsm.SendEvent(this.fsmEvent);
}
