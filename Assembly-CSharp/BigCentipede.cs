// Decompiled with JetBrains decompiler
// Type: BigCentipede
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BigCentipede : MonoBehaviour
{
  private Rigidbody2D body;
  private MeshRenderer meshRenderer;
  private AudioSource audioSource;
  private BigCentipedeSection[] sections;
  [SerializeField]
  private ParticleSystem entryDust;
  [SerializeField]
  private ParticleSystem exitDust;
  private Vector2 entryPoint;
  private Vector2 exitPoint;
  [SerializeField]
  private float burrowTime;
  [SerializeField]
  private float moveSpeed;
  private Vector2 direction;
  private bool fadingAudio;
  private bool isBurrowing;
  private float burrowTimer;
  [SerializeField]
  private Transform entry;
  [SerializeField]
  private Transform exit;

  public Vector2 EntryPoint => this.entryPoint;

  public Vector2 ExitPoint => this.exitPoint;

  public Vector2 Direction => this.direction;

  protected void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.audioSource = this.GetComponent<AudioSource>();
    this.sections = this.GetComponentsInChildren<BigCentipedeSection>();
    if (!(bool) (Object) this.audioSource)
      return;
    this.audioSource.pitch = Random.Range(0.8f, 1.15f);
  }

  protected void Start()
  {
    this.direction = ((Vector2) this.transform.right).normalized;
    this.entryDust.transform.parent = (Transform) null;
    if ((Object) this.entry != (Object) null)
    {
      this.entryPoint = (Vector2) this.entry.transform.position;
      this.entryDust.transform.SetPosition2D((Vector2) this.entry.transform.position);
    }
    else
      this.entryPoint = (Vector2) this.transform.position - this.direction * 12f;
    this.exitDust.transform.parent = (Transform) null;
    if ((Object) this.exit != (Object) null)
    {
      this.exitPoint = (Vector2) this.exit.transform.position;
      this.exitDust.transform.SetPosition2D((Vector2) this.exit.transform.position);
    }
    else
      this.exitPoint = (Vector2) this.transform.position + this.direction * 6f;
    this.UnBurrow(false);
  }

  private void UnBurrow(bool changePosition)
  {
    this.entryDust.Play();
    this.isBurrowing = false;
    if (changePosition)
      this.transform.SetPosition2D(this.entryPoint - this.direction * 2.6f);
    this.exitDust.Stop();
    this.meshRenderer.enabled = true;
    this.audioSource.volume = 0.0f;
    this.fadingAudio = true;
  }

  private void Burrow()
  {
    this.exitDust.Play();
    this.isBurrowing = true;
    this.burrowTimer = 0.0f;
    this.meshRenderer.enabled = false;
  }

  protected void FixedUpdate()
  {
    this.body.MovePosition(this.body.position + this.direction * this.moveSpeed * Time.fixedDeltaTime);
  }

  protected void Update()
  {
    Vector2 position = (Vector2) this.transform.position;
    if (!this.isBurrowing)
    {
      if ((double) Vector2.Dot(position, this.direction) > (double) Vector2.Dot(this.exitPoint, this.direction))
        this.Burrow();
    }
    else
    {
      this.burrowTimer += Time.deltaTime;
      if ((double) this.burrowTimer > (double) this.burrowTime)
        this.UnBurrow(true);
    }
    if (!this.fadingAudio)
      return;
    this.audioSource.volume += Time.deltaTime * 1.5f;
    if ((double) this.audioSource.volume <= 1.0)
      return;
    this.audioSource.volume = 1f;
    this.fadingAudio = false;
  }
}
