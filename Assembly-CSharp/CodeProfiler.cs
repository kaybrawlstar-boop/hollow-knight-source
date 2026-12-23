// Decompiled with JetBrains decompiler
// Type: CodeProfiler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class CodeProfiler : MonoBehaviour
{
  private float startTime;
  private float nextOutputTime = 5f;
  private int numFrames;
  private static Dictionary<string, ProfilerRecording> recordings = new Dictionary<string, ProfilerRecording>();
  private string displayText;
  private Rect displayRect = new Rect(10f, 10f, 460f, 300f);

  private void Awake()
  {
    this.startTime = Time.time;
    this.displayText = "\n\nTaking initial readings...";
  }

  private void OnGUI()
  {
    GUI.Box(this.displayRect, "Code Profiler");
    GUI.Label(this.displayRect, this.displayText);
  }

  public static void Begin(string id)
  {
    if (!CodeProfiler.recordings.ContainsKey(id))
      CodeProfiler.recordings[id] = new ProfilerRecording(id);
    CodeProfiler.recordings[id].Start();
  }

  public static void End(string id) => CodeProfiler.recordings[id].Stop();

  private void Update()
  {
    ++this.numFrames;
    if ((double) Time.time <= (double) this.nextOutputTime)
      return;
    int totalWidth = 10;
    this.displayText = "\n\n";
    float num1 = (float) (((double) Time.time - (double) this.startTime) * 1000.0);
    float num2 = num1 / (float) this.numFrames;
    float num3 = (float) (1000.0 / ((double) num1 / (double) this.numFrames));
    this.displayText += "Avg frame time: ";
    this.displayText = $"{this.displayText}{num2.ToString("0.#")}ms, ";
    this.displayText = $"{this.displayText}{num3.ToString("0.#")} fps \n";
    this.displayText += "Total".PadRight(totalWidth);
    this.displayText += "MS/frame".PadRight(totalWidth);
    this.displayText += "Calls/fra".PadRight(totalWidth);
    this.displayText += "MS/call".PadRight(totalWidth);
    this.displayText += "Label";
    this.displayText += "\n";
    foreach (KeyValuePair<string, ProfilerRecording> recording in CodeProfiler.recordings)
    {
      ProfilerRecording profilerRecording = recording.Value;
      double num4 = (double) profilerRecording.Seconds * 1000.0;
      float num5 = (float) (num4 * 100.0) / num1;
      float num6 = (float) num4 / (float) this.numFrames;
      float num7 = (float) num4 / (float) profilerRecording.Count;
      float num8 = (float) profilerRecording.Count / (float) this.numFrames;
      this.displayText += (num5.ToString("0.000") + "%").PadRight(totalWidth);
      this.displayText += (num6.ToString("0.000") + "ms").PadRight(totalWidth);
      this.displayText += num8.ToString("0.000").PadRight(totalWidth);
      this.displayText += (num7.ToString("0.0000") + "ms").PadRight(totalWidth);
      this.displayText += profilerRecording.id;
      this.displayText += "\n";
      profilerRecording.Reset();
    }
    Debug.Log((object) this.displayText);
    this.numFrames = 0;
    this.startTime = Time.time;
    this.nextOutputTime = Time.time + 5f;
  }
}
