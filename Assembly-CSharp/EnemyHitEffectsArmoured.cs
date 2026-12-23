// Decompiled with JetBrains decompiler
// Type: EnemyHitEffectsArmoured
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyHitEffectsArmoured : MonoBehaviour, IHitEffectReciever
{
  public Vector3 effectOrigin;
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent enemyDamage;
  [Space]
  public GameObject dustHit;
  public GameObject armourHit;
  private SpriteFlash spriteFlash;
  private bool didFireThisFrame;

  protected void Awake() => this.spriteFlash = this.GetComponent<SpriteFlash>();

  public void RecieveHitEffect(float attackDirection)
  {
    if (this.didFireThisFrame)
      return;
    this.enemyDamage.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    if ((bool) (Object) this.spriteFlash)
      this.spriteFlash.flashArmoured();
    GameObject gameObject = (bool) (Object) this.dustHit ? this.dustHit.Spawn(this.transform.position + this.effectOrigin) : (GameObject) null;
    if ((bool) (Object) gameObject)
      gameObject.transform.SetPositionZ(-0.01f);
    switch (DirectionUtils.GetCardinalDirection(attackDirection))
    {
      case 0:
        if ((bool) (Object) gameObject)
          gameObject.transform.eulerAngles = new Vector3(180f, 90f, 270f);
        if ((bool) (Object) this.armourHit)
        {
          FSMUtility.SendEventToGameObject(this.armourHit, "ARMOUR HIT R");
          break;
        }
        break;
      case 1:
        if ((bool) (Object) gameObject)
          gameObject.transform.eulerAngles = new Vector3(270f, 90f, 270f);
        if ((bool) (Object) this.armourHit)
        {
          FSMUtility.SendEventToGameObject(this.armourHit, "ARMOUR HIT U");
          break;
        }
        break;
      case 2:
        if ((bool) (Object) gameObject)
          gameObject.transform.eulerAngles = new Vector3(0.0f, 90f, 270f);
        if ((bool) (Object) this.armourHit)
        {
          FSMUtility.SendEventToGameObject(this.armourHit, "ARMOUR HIT L");
          break;
        }
        break;
      case 3:
        if ((bool) (Object) gameObject)
          gameObject.transform.eulerAngles = new Vector3(-72.5f, -180f, -180f);
        if ((bool) (Object) this.armourHit)
        {
          FSMUtility.SendEventToGameObject(this.armourHit, "ARMOUR HIT D");
          break;
        }
        break;
    }
    this.didFireThisFrame = true;
  }

  protected void Update() => this.didFireThisFrame = false;
}
