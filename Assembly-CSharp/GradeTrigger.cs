// Decompiled with JetBrains decompiler
// Type: GradeTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (PolygonCollider2D))]
public class GradeTrigger : MonoBehaviour
{
  public GradeMarker gradeMarker;
  public bool instantActivate;
  [Range(0.5f, 2f)]
  public float easeTime = 0.8f;

  private void Start()
  {
    if ((bool) (Object) this.gradeMarker)
    {
      this.gradeMarker.SetStartSizeForTrigger();
      this.gradeMarker.easeDuration = this.easeTime;
      this.gradeMarker.Deactivate();
    }
    else
      Debug.LogError((object) ("No grade marker set for this grade trigger: " + this.name));
  }

  private void OnTriggerEnter2D(Collider2D triggerObject)
  {
    if (!(triggerObject.tag == "Player"))
      return;
    if (this.instantActivate)
      this.gradeMarker.Activate();
    else
      this.gradeMarker.ActivateGradual();
  }

  private void OnTriggerExit2D(Collider2D triggerObject)
  {
    if (!(triggerObject.tag == "Player"))
      return;
    if (this.instantActivate)
      this.gradeMarker.Deactivate();
    else
      this.gradeMarker.DeactivateGradual();
  }
}
