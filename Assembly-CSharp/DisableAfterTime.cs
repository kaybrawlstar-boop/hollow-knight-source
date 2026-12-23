// Decompiled with JetBrains decompiler
// Type: DisableAfterTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DisableAfterTime : MonoBehaviour
{
  public float waitTime = 5f;
  private float disableTime;
  public string sendEvent;

  private void OnEnable() => this.disableTime = Time.time + this.waitTime;

  private void Update()
  {
    if ((double) Time.time < (double) this.disableTime)
      return;
    if (this.sendEvent != "")
      FSMUtility.SendEventToGameObject(this.gameObject, this.sendEvent);
    else
      this.gameObject.SetActive(false);
  }
}
