// Decompiled with JetBrains decompiler
// Type: tk2dSpriteAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Backend/tk2dSpriteAnimation")]
public class tk2dSpriteAnimation : MonoBehaviour
{
  public tk2dSpriteAnimationClip[] clips;

  public tk2dSpriteAnimationClip GetClipByName(string name)
  {
    for (int index = 0; index < this.clips.Length; ++index)
    {
      if (this.clips[index].name == name)
        return this.clips[index];
    }
    return (tk2dSpriteAnimationClip) null;
  }

  public tk2dSpriteAnimationClip GetClipById(int id)
  {
    return id < 0 || id >= this.clips.Length || this.clips[id].Empty ? (tk2dSpriteAnimationClip) null : this.clips[id];
  }

  public int GetClipIdByName(string name)
  {
    for (int clipIdByName = 0; clipIdByName < this.clips.Length; ++clipIdByName)
    {
      if (this.clips[clipIdByName].name == name)
        return clipIdByName;
    }
    return -1;
  }

  public int GetClipIdByName(tk2dSpriteAnimationClip clip)
  {
    for (int clipIdByName = 0; clipIdByName < this.clips.Length; ++clipIdByName)
    {
      if (this.clips[clipIdByName] == clip)
        return clipIdByName;
    }
    return -1;
  }

  public tk2dSpriteAnimationClip FirstValidClip
  {
    get
    {
      for (int index = 0; index < this.clips.Length; ++index)
      {
        if (!this.clips[index].Empty && (Object) this.clips[index].frames[0].spriteCollection != (Object) null && this.clips[index].frames[0].spriteId != -1)
          return this.clips[index];
      }
      return (tk2dSpriteAnimationClip) null;
    }
  }
}
