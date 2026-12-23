// Decompiled with JetBrains decompiler
// Type: ProfilerRecording
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
internal class ProfilerRecording
{
  private int count;
  private float startTime;
  private float accumulatedTime;
  private bool started;
  public string id;

  public ProfilerRecording(string id) => this.id = id;

  public void Start()
  {
    if (this.started)
      this.BalanceError();
    ++this.count;
    this.started = true;
    this.startTime = Time.realtimeSinceStartup;
  }

  public void Stop()
  {
    double realtimeSinceStartup = (double) Time.realtimeSinceStartup;
    if (!this.started)
      this.BalanceError();
    this.started = false;
    double startTime = (double) this.startTime;
    this.accumulatedTime += (float) (realtimeSinceStartup - startTime);
  }

  public void Reset()
  {
    this.accumulatedTime = 0.0f;
    this.count = 0;
    this.started = false;
  }

  private void BalanceError()
  {
    Debug.LogError((object) $"ProfilerRecording start/stops not balanced for '{this.id}'");
  }

  public float Seconds => this.accumulatedTime;

  public int Count => this.count;
}
