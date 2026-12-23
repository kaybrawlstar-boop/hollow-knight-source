// Decompiled with JetBrains decompiler
// Type: SetParticleScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SetParticleScale : MonoBehaviour
{
  public bool grandParent;
  public bool greatGrandParent;
  private float parentXScale;
  private float selfXScale;
  private Vector3 scaleVector;
  private bool unparented;
  private GameObject parent;

  private void Start()
  {
    if (this.grandParent)
    {
      if (!((Object) this.transform.parent != (Object) null) || !((Object) this.transform.parent.parent != (Object) null))
        return;
      this.parent = this.transform.parent.gameObject.transform.parent.gameObject;
    }
    else if (this.greatGrandParent)
    {
      if (!((Object) this.transform.parent != (Object) null) || !((Object) this.transform.parent.parent != (Object) null) || !((Object) this.transform.parent.parent.parent != (Object) null))
        return;
      this.parent = this.transform.parent.gameObject.transform.parent.gameObject.transform.parent.gameObject;
    }
    else
    {
      if (!((Object) this.transform.parent != (Object) null))
        return;
      this.parent = this.transform.parent.gameObject;
    }
  }

  private void Update()
  {
    if ((Object) this.parent != (Object) null && !this.unparented)
    {
      this.parentXScale = this.parent.transform.localScale.x;
      this.selfXScale = this.transform.localScale.x;
      if (((double) this.parentXScale >= 0.0 || (double) this.selfXScale <= 0.0) && ((double) this.parentXScale <= 0.0 || (double) this.selfXScale >= 0.0))
        return;
      this.scaleVector.Set(-this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
      this.transform.localScale = this.scaleVector;
    }
    else
    {
      this.unparented = true;
      this.selfXScale = this.transform.localScale.x;
      if ((double) this.selfXScale >= 0.0)
        return;
      this.scaleVector.Set(-this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
      this.transform.localScale = this.scaleVector;
    }
  }
}
