// Decompiled with JetBrains decompiler
// Type: SpawnJarControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class SpawnJarControl : MonoBehaviour
{
  public float spawnY = 106.52f;
  public float breakY = 94.55f;
  public ParticleSystem readyDust;
  public ParticleSystem dustTrail;
  public ParticleSystem ptBreakS;
  public ParticleSystem ptBreakL;
  public GameObject strikeNailR;
  public AudioEventRandom breakSound;
  public AudioSource audioSourcePrefab;
  private GameObject enemyToSpawn;
  private int enemyHealth;
  private CircleCollider2D col;
  private Rigidbody2D body;
  private SpriteRenderer sprite;

  private void Awake()
  {
    this.col = this.GetComponent<CircleCollider2D>();
    this.body = this.GetComponent<Rigidbody2D>();
    this.sprite = this.GetComponent<SpriteRenderer>();
  }

  private void OnEnable()
  {
    this.col.enabled = false;
    this.sprite.enabled = false;
    this.StartCoroutine((IEnumerator) this.Behaviour());
  }

  private IEnumerator Behaviour()
  {
    this.transform.SetPositionY(this.spawnY);
    this.transform.SetPositionZ(0.01f);
    this.readyDust.Play();
    yield return (object) new WaitForSeconds(0.5f);
    this.col.enabled = true;
    this.body.velocity = new Vector2(0.0f, -25f);
    this.body.angularVelocity = Random.Range(0, 2) > 0 ? -300f : 300f;
    this.readyDust.Stop();
    this.dustTrail.Play();
    this.sprite.enabled = true;
    while ((double) this.transform.position.y > (double) this.breakY)
      yield return (object) null;
    this.transform.SetPositionY(this.breakY);
    GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
    this.dustTrail.Stop();
    this.ptBreakS.Play();
    this.ptBreakL.Play();
    this.strikeNailR.Spawn(this.transform.position);
    this.col.enabled = false;
    this.body.velocity = Vector2.zero;
    this.body.angularVelocity = 0.0f;
    this.sprite.enabled = false;
    this.breakSound.SpawnAndPlayOneShot(this.audioSourcePrefab, this.transform.position);
    if ((bool) (Object) this.enemyToSpawn)
    {
      GameObject gameObject = this.enemyToSpawn.Spawn(this.transform.position);
      HealthManager component = gameObject.GetComponent<HealthManager>();
      if ((bool) (Object) component)
        component.hp = this.enemyHealth;
      gameObject.tag = "Boss";
    }
    yield return (object) new WaitForSeconds(2f);
    this.gameObject.Recycle();
  }

  public void SetEnemySpawn(GameObject prefab, int health)
  {
    this.enemyToSpawn = prefab;
    this.enemyHealth = health;
  }
}
