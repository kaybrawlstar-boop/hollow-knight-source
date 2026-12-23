// Decompiled with JetBrains decompiler
// Type: WalkArea
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class WalkArea : MonoBehaviour
{
  private Collider2D myCollider;
  private GameManager gm;
  private HeroController heroCtrl;
  private bool activated;
  private bool verboseMode;

  protected void Awake() => this.myCollider = this.GetComponent<Collider2D>();

  private void Start()
  {
    this.gm = GameManager.instance;
    this.gm.UnloadingLevel += new GameManager.UnloadLevel(this.Deactivate);
    this.heroCtrl = HeroController.instance;
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (otherCollider.gameObject.layer != 9)
      return;
    if (this.verboseMode)
      Debug.Log((object) "ENTER Activated Walk Zone");
    this.activated = true;
    this.heroCtrl.SetWalkZone(true);
  }

  private void OnTriggerStay2D(Collider2D otherCollider)
  {
    if (this.activated || !this.myCollider.enabled || otherCollider.gameObject.layer != 9)
      return;
    if (this.verboseMode)
      Debug.Log((object) "STAY Activated Walk Zone");
    this.activated = true;
    this.heroCtrl.SetWalkZone(true);
  }

  private void OnTriggerExit2D(Collider2D otherCollider)
  {
    if (otherCollider.gameObject.layer != 9)
      return;
    if (this.verboseMode)
      Debug.Log((object) "EXIT Deactivated Walk Zone");
    this.activated = false;
    this.heroCtrl.SetWalkZone(false);
  }

  private void Deactivate()
  {
    if (this.verboseMode)
      Debug.Log((object) "UNLOAD Deactivated Walk Zone");
    this.activated = false;
    this.heroCtrl.SetWalkZone(false);
  }

  private void OnDisable()
  {
    if (!((Object) this.gm != (Object) null))
      return;
    this.gm.UnloadingLevel -= new GameManager.UnloadLevel(this.Deactivate);
  }
}
