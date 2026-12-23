// Decompiled with JetBrains decompiler
// Type: PlatformSpecificSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class PlatformSpecificSprite : MonoBehaviour
{
  [SerializeField]
  private SpriteRenderer spriteRenderer;
  [SerializeField]
  private PlatformSpecificSprite.PlatformSpriteMatch[] sprites;

  private void OnEnable()
  {
    if (!(bool) (UnityEngine.Object) this.spriteRenderer)
      return;
    foreach (PlatformSpecificSprite.PlatformSpriteMatch sprite in this.sprites)
    {
      if (sprite.Platform == Application.platform)
      {
        this.spriteRenderer.sprite = sprite.Sprite;
        break;
      }
    }
  }

  [Serializable]
  public struct PlatformSpriteMatch
  {
    public RuntimePlatform Platform;
    public Sprite Sprite;
  }
}
