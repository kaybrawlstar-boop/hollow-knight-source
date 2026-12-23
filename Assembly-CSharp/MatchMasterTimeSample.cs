// Decompiled with JetBrains decompiler
// Type: MatchMasterTimeSample
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class MatchMasterTimeSample : MonoBehaviour
{
  public AudioSource master;
  public AudioSource slave1;
  public AudioSource slave2;
  public AudioSource slave3;
  public AudioSource slave4;

  private void Update()
  {
    this.slave1.timeSamples = this.master.timeSamples;
    this.slave2.timeSamples = this.master.timeSamples;
    this.slave3.timeSamples = this.master.timeSamples;
    this.slave4.timeSamples = this.master.timeSamples;
  }
}
