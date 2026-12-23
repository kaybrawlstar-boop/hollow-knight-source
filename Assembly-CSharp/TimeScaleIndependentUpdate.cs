// Decompiled with JetBrains decompiler
// Type: TimeScaleIndependentUpdate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class TimeScaleIndependentUpdate : MonoBehaviour
{
  private float previousTimeSinceStartup;

  public float deltaTime { get; private set; }

  protected virtual void Awake() => this.previousTimeSinceStartup = Time.realtimeSinceStartup;

  protected virtual void Update()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    this.deltaTime = realtimeSinceStartup - this.previousTimeSinceStartup;
    this.previousTimeSinceStartup = realtimeSinceStartup;
    if ((double) this.deltaTime >= 0.0)
      return;
    this.deltaTime = 0.0f;
  }

  public IEnumerator TimeScaleIndependentWaitForSeconds(float seconds)
  {
    for (float elapsedTime = 0.0f; (double) elapsedTime < (double) seconds; elapsedTime += this.deltaTime)
      yield return (object) null;
  }
}
