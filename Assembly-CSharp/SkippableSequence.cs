// Decompiled with JetBrains decompiler
// Type: SkippableSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public abstract class SkippableSequence : MonoBehaviour
{
  public abstract void Begin();

  public abstract bool IsPlaying { get; }

  public abstract void Skip();

  public abstract bool IsSkipped { get; }

  public abstract float FadeByController { get; set; }
}
