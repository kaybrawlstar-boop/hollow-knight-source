// Decompiled with JetBrains decompiler
// Type: EnemyHitEffectsBlackKnight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyHitEffectsBlackKnight : MonoBehaviour, IHitEffectReciever
{
  public Vector3 effectOrigin;
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent enemyDamage;
  [Space]
  public GameObject hitFlashOrange;
  public GameObject hitPuffLarge;
  private SpriteFlash spriteFlash;
  private bool didFireThisFrame;

  protected void Awake() => this.spriteFlash = this.GetComponent<SpriteFlash>();

  public void RecieveHitEffect(float attackDirection)
  {
    if (this.didFireThisFrame)
      return;
    FSMUtility.SendEventToGameObject(this.gameObject, "DAMAGE FLASH", true);
    this.enemyDamage.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((bool) (Object) this.spriteFlash)
      this.spriteFlash.flashInfected();
    this.hitFlashOrange.Spawn(this.transform.position + this.effectOrigin);
    GameObject gameObject = this.hitPuffLarge.Spawn(this.transform.position + this.effectOrigin);
    switch (DirectionUtils.GetCardinalDirection(attackDirection))
    {
      case 0:
        gameObject.transform.eulerAngles = new Vector3(0.0f, 90f, 270f);
        break;
      case 1:
        gameObject.transform.eulerAngles = new Vector3(270f, 90f, 270f);
        break;
      case 2:
        gameObject.transform.eulerAngles = new Vector3(180f, 90f, 270f);
        break;
      case 3:
        gameObject.transform.eulerAngles = new Vector3(-72.5f, -180f, -180f);
        break;
    }
    this.didFireThisFrame = true;
  }

  protected void Update() => this.didFireThisFrame = false;
}
