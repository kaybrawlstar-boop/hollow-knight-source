// Decompiled with JetBrains decompiler
// Type: GodfinderIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class GodfinderIcon : MonoBehaviour
{
  private static GodfinderIcon instance;
  public AudioSource audioPlayerPrefab;
  public AudioEvent showSound;
  private bool isVisible;
  private MeshRenderer renderer;
  private tk2dSpriteAnimator spriteAnimator;

  private void Awake()
  {
    GodfinderIcon.instance = this;
    this.renderer = this.GetComponent<MeshRenderer>();
    this.spriteAnimator = this.GetComponent<tk2dSpriteAnimator>();
  }

  private void Start() => this.renderer.enabled = false;

  private void Update()
  {
    if (!this.isVisible || this.spriteAnimator.Playing)
      return;
    this.Hide();
  }

  public static void ShowIcon(float delay, BossScene bossScene)
  {
    if (GameManager.instance.playerData.GetBool("bossRushMode") || !GameManager.instance.playerData.GetBool("hasGodfinder") || (Object) bossScene != (Object) null && bossScene.IsUnlocked(BossSceneCheckSource.Godfinder))
      return;
    GameManager.instance.playerData.SetBoolSwappedArgs(true, "unlockedNewBossStatue");
    if (!(bool) (Object) GodfinderIcon.instance)
      return;
    if (GameManager.instance.GetCurrentMapZone() != "GODS_GLORY")
      GodfinderIcon.instance.StartCoroutine((IEnumerator) GodfinderIcon.instance.Show(delay));
    else
      GameManager.instance.playerData.SetBoolSwappedArgs(true, "queuedGodfinderIcon");
  }

  public static void ShowIconQueued(float delay)
  {
    if (GameManager.instance.playerData.GetBool("bossRushMode") || !(bool) (Object) GodfinderIcon.instance || !GameManager.instance.playerData.GetBool("queuedGodfinderIcon"))
      return;
    GodfinderIcon.instance.StartCoroutine((IEnumerator) GodfinderIcon.instance.Show(delay));
    GameManager.instance.playerData.SetBoolSwappedArgs(false, "queuedGodfinderIcon");
  }

  private IEnumerator Show(float delay)
  {
    yield return (object) new WaitForSeconds(delay);
    this.renderer.enabled = true;
    this.spriteAnimator.PlayFromFrame(0);
    this.showSound.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    this.isVisible = true;
  }

  private void Hide()
  {
    this.renderer.enabled = false;
    this.isVisible = false;
  }
}
