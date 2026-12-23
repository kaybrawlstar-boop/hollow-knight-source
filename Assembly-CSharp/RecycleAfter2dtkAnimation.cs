// Decompiled with JetBrains decompiler
// Type: RecycleAfter2dtkAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RecycleAfter2dtkAnimation : MonoBehaviour
{
  public tk2dSpriteAnimator spriteAnimator;
  public bool randomiseRotation;
  private float timer;

  private void OnEnable()
  {
    this.timer = 0.0f;
    if ((Object) this.spriteAnimator == (Object) null)
      this.spriteAnimator = this.GetComponent<tk2dSpriteAnimator>();
    if (this.randomiseRotation)
      this.transform.eulerAngles = new Vector3(this.transform.rotation.x, this.transform.rotation.y, (float) Random.Range(0, 360));
    this.spriteAnimator.PlayFromFrame(0);
  }

  private void Update()
  {
    if ((double) this.timer > 0.10000000149011612)
    {
      this.timer -= Time.deltaTime;
    }
    else
    {
      if (this.spriteAnimator.Playing)
        return;
      this.gameObject.Recycle();
    }
  }
}
