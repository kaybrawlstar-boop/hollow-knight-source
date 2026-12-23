// Decompiled with JetBrains decompiler
// Type: DustyPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DustyPlatform : MonoBehaviour
{
  private BoxCollider2D bodyCollider;
  [SerializeField]
  private float inset;
  [SerializeField]
  private LayerMask dustIgnoredLayers;
  [SerializeField]
  private RandomAudioClipTable dustFallClips;
  [SerializeField]
  private AudioSource dustFallSourcePrefab;
  [SerializeField]
  private ParticleSystem dustPrefab;
  [SerializeField]
  private ParticleSystem rocksPrefab;
  [SerializeField]
  private float dustRateAreaFactor;
  [SerializeField]
  private float dustRateConstant;
  [SerializeField]
  private GameObject streamPrefab;
  [SerializeField]
  private Vector3 streamOffset;
  [SerializeField]
  private float streamEmissionMin;
  [SerializeField]
  private float streamEmissionMax;
  [SerializeField]
  private float rocksChance;
  [SerializeField]
  private float rocksDelay;
  [SerializeField]
  private Transform rockPrefab;
  [SerializeField]
  private int rockCountMin;
  [SerializeField]
  private int rockCountMax;
  private float rocksDelayTimer;
  [SerializeField]
  private float cooldownDuration;
  private float cooldownTimer;
  private bool isRunning;

  protected void Reset()
  {
    this.inset = 0.3f;
    this.dustIgnoredLayers.value = 327680 /*0x050000*/;
    this.dustRateAreaFactor = 10f;
    this.dustRateConstant = 5f;
    this.streamOffset = new Vector3(0.0f, 0.1f, 0.01f);
    this.streamEmissionMin = 3f;
    this.streamEmissionMax = 10f;
    this.rocksChance = 0.5f;
    this.rocksDelay = 0.25f;
    this.rockCountMin = 1;
    this.rockCountMax = 3;
    this.cooldownDuration = 0.45f;
  }

  protected void Awake() => this.bodyCollider = this.GetComponent<BoxCollider2D>();

  protected void Update()
  {
    if (!this.isRunning)
      return;
    bool flag = true;
    if ((double) this.rocksDelayTimer > 0.0)
    {
      this.rocksDelayTimer -= Time.deltaTime;
      if ((double) this.rocksDelayTimer <= 0.0)
        this.SpawnRocks();
      else
        flag = false;
    }
    if ((double) this.cooldownTimer > 0.0)
    {
      this.cooldownTimer -= Time.deltaTime;
      if ((double) this.cooldownTimer > 0.0)
        flag = false;
    }
    if (!flag)
      return;
    this.isRunning = false;
  }

  protected void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.isRunning || (this.dustIgnoredLayers.value & 1 << collision.collider.gameObject.layer) != 0)
      return;
    Vector2 vector2_1 = Vector2.zero;
    if (collision.contacts.Length != 0)
      vector2_1 = collision.contacts[0].normal;
    if ((double) Mathf.Abs(vector2_1.y - -1f) > 0.10000000149011612)
      return;
    this.dustFallClips.SpawnAndPlayOneShot(this.dustFallSourcePrefab, this.transform.position);
    Vector2 vector2_2 = this.bodyCollider.size - new Vector2(this.inset, this.inset);
    Vector3 position = this.transform.position with
    {
      z = -0.1f
    };
    if ((Object) this.dustPrefab != (Object) null)
    {
      ParticleSystem ps = this.dustPrefab.Spawn<ParticleSystem>(position);
      this.SetRateOverTime(ps, vector2_2.x * vector2_2.y * this.dustRateAreaFactor + this.dustRateConstant);
      ps.transform.localScale = new Vector3(vector2_2.x, vector2_2.y, ps.transform.localScale.z);
    }
    if ((Object) this.streamPrefab != (Object) null)
    {
      GameObject gameObject = this.streamPrefab.Spawn(position + new Vector3(0.0f, (float) (-(double) this.bodyCollider.size.y * 0.5), 0.01f) + this.streamOffset);
      gameObject.GetComponentInChildren<ParticleSystem>();
      gameObject.transform.localScale = gameObject.transform.localScale with
      {
        x = vector2_2.x
      };
    }
    if ((double) Random.value < (double) this.rocksChance && (Object) this.rocksPrefab != (Object) null)
    {
      ParticleSystem particleSystem = this.rocksPrefab.Spawn<ParticleSystem>(position);
      particleSystem.transform.position = new Vector3(particleSystem.transform.position.x, particleSystem.transform.position.y, 3f / 1000f);
      particleSystem.transform.localScale = new Vector3(vector2_2.x, vector2_2.y, particleSystem.transform.localScale.z);
    }
    this.cooldownTimer = this.cooldownDuration;
    this.isRunning = true;
  }

  private void SpawnRocks()
  {
  }

  private void SetRateOverTime(ParticleSystem ps, float rateOverTime)
  {
    ps.emission.rateOverTime = (ParticleSystem.MinMaxCurve) rateOverTime;
  }
}
