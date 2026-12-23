// Decompiled with JetBrains decompiler
// Type: EnemyWakeRegion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyWakeRegion : MonoBehaviour
{
  public PlayMakerFSM fsm;
  public string enterEvent = "WAKE";
  public string exitEvent = "SLEEP";

  private void OnTriggerEnter2D(Collider2D collision) => this.fsm.SendEvent(this.enterEvent);

  private void OnTriggerExit2D(Collider2D collision) => this.fsm.SendEvent(this.exitEvent);
}
