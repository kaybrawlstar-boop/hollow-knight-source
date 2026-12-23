// Decompiled with JetBrains decompiler
// Type: LineOfSightDetector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class LineOfSightDetector : MonoBehaviour
{
  [SerializeField]
  private AlertRange[] alertRanges;
  private bool canSeeHero;

  public bool CanSeeHero => this.canSeeHero;

  protected void Awake()
  {
  }

  protected void Update()
  {
    bool flag = false;
    for (int index = 0; index < this.alertRanges.Length; ++index)
    {
      AlertRange alertRange = this.alertRanges[index];
      if (!((Object) alertRange == (Object) null) && alertRange.IsHeroInRange)
        flag = true;
    }
    if (this.alertRanges.Length != 0 && !flag)
    {
      this.canSeeHero = false;
    }
    else
    {
      HeroController instance = HeroController.instance;
      if ((Object) instance == (Object) null)
      {
        this.canSeeHero = false;
      }
      else
      {
        Vector2 position1 = (Vector2) this.transform.position;
        Vector2 position2 = (Vector2) instance.transform.position;
        Vector2 vector2 = position2 - position1;
        this.canSeeHero = !(bool) Physics2D.Raycast(position1, vector2.normalized, vector2.magnitude, 256 /*0x0100*/);
        Debug.DrawLine((Vector3) position1, (Vector3) position2, this.canSeeHero ? Color.green : Color.yellow);
      }
    }
  }
}
