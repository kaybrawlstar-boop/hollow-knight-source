// Decompiled with JetBrains decompiler
// Type: InfectedEnemyEffects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InfectedEnemyEffects : MonoBehaviour, IHitEffectReciever
{
  private SpriteFlash spriteFlash;
  [SerializeField]
  private Vector3 effectOrigin;
  [SerializeField]
  private AudioEvent impactAudio;
  [SerializeField]
  private AudioSource audioSourcePrefab;
  [SerializeField]
  private GameObject hitFlashOrangePrefab;
  [SerializeField]
  private GameObject spatterOrangePrefab;
  [SerializeField]
  private GameObject hitPuffPrefab;
  [SerializeField]
  private bool noBlood;
  private bool didFireThisFrame;

  protected void Reset() => this.impactAudio.Reset();

  protected void Awake() => this.spriteFlash = this.GetComponent<SpriteFlash>();

  public void RecieveHitEffect(float attackDirection)
  {
    if (this.didFireThisFrame)
      return;
    if ((Object) this.spriteFlash != (Object) null)
      this.spriteFlash.flashInfected();
    FSMUtility.SendEventToGameObject(this.gameObject, "DAMAGE FLASH", true);
    this.impactAudio.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    this.hitFlashOrangePrefab.Spawn(this.transform.TransformPoint(this.effectOrigin));
    switch (DirectionUtils.GetCardinalDirection(attackDirection))
    {
      case 0:
        if (!this.noBlood)
        {
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 3, (short) 4, 10f, 15f, 120f, 150f);
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 8, (short) 15, 10f, 25f, 30f, 60f);
        }
        this.hitPuffPrefab.Spawn(this.transform.position, Quaternion.Euler(0.0f, 90f, 270f));
        break;
      case 1:
        if (!this.noBlood)
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 8, (short) 10, 20f, 30f, 80f, 100f);
        this.hitPuffPrefab.Spawn(this.transform.position, Quaternion.Euler(270f, 90f, 270f));
        break;
      case 2:
        if (!this.noBlood)
        {
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 3, (short) 4, 10f, 15f, 30f, 60f);
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 8, (short) 10, 15f, 25f, 120f, 150f);
        }
        this.hitPuffPrefab.Spawn(this.transform.position, Quaternion.Euler(180f, 90f, 270f));
        break;
      case 3:
        if (!this.noBlood)
        {
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 4, (short) 5, 15f, 25f, 140f, 180f);
          GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position + this.effectOrigin, (short) 4, (short) 5, 15f, 25f, 360f, 400f);
        }
        this.hitPuffPrefab.Spawn(this.transform.position, Quaternion.Euler(-72.5f, -180f, -180f));
        break;
    }
    this.didFireThisFrame = true;
  }

  protected void Update() => this.didFireThisFrame = false;
}
