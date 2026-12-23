// Decompiled with JetBrains decompiler
// Type: ShineAnimSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class ShineAnimSequence : MonoBehaviour
{
  public ShineAnimSequence.ShineObject[] shineObjects;
  public float shineDelay = 0.5f;
  public float sequencePauseTime = 3f;

  private void Start() => this.StartCoroutine((IEnumerator) this.ShineSequence());

  private IEnumerator ShineSequence()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(this.sequencePauseTime);
      ShineAnimSequence.ShineObject[] shineObjectArray = this.shineObjects;
      for (int index = 0; index < shineObjectArray.Length; ++index)
      {
        ShineAnimSequence.ShineObject shineObject = shineObjectArray[index];
        if (shineObject.renderer.gameObject.activeInHierarchy)
          this.StartCoroutine((IEnumerator) shineObject.ShineAnim());
        yield return (object) new WaitForSeconds(this.shineDelay);
      }
      shineObjectArray = (ShineAnimSequence.ShineObject[]) null;
    }
  }

  [Serializable]
  public class ShineObject
  {
    public SpriteRenderer renderer;
    public Sprite[] shineSprites;
    public float fps = 12f;

    public IEnumerator ShineAnim()
    {
      if ((bool) (UnityEngine.Object) this.renderer && this.shineSprites.Length != 0)
      {
        Sprite initialSprite = this.renderer.sprite;
        WaitForSeconds wait = new WaitForSeconds(1f / this.fps);
        Sprite[] spriteArray = this.shineSprites;
        for (int index = 0; index < spriteArray.Length; ++index)
        {
          this.renderer.sprite = spriteArray[index];
          yield return (object) wait;
        }
        spriteArray = (Sprite[]) null;
        this.renderer.sprite = initialSprite;
        initialSprite = (Sprite) null;
        wait = (WaitForSeconds) null;
      }
    }
  }
}
