// Decompiled with JetBrains decompiler
// Type: FakeBat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
[RequireComponent(typeof (MeshRenderer))]
[RequireComponent(typeof (tk2dSpriteAnimator))]
public class FakeBat : MonoBehaviour
{
  private Rigidbody2D body;
  private MeshRenderer meshRenderer;
  private tk2dSpriteAnimator spriteAnimator;
  private FakeBat.States state;
  private float turnCooldown;
  [SerializeField]
  private Transform grimm;
  private const float Z = 0.0f;
  private static List<FakeBat> fakeBats;

  protected void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.spriteAnimator = this.GetComponent<tk2dSpriteAnimator>();
    this.state = FakeBat.States.WaitingForBossAwake;
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  protected static void Init() => FakeBat.fakeBats = new List<FakeBat>();

  protected void OnEnable() => FakeBat.fakeBats.Add(this);

  protected void OnDisable() => FakeBat.fakeBats.Remove(this);

  protected void Start()
  {
    float num = Random.Range(0.7f, 0.9f);
    this.transform.SetScaleX(num);
    this.transform.SetScaleY(num);
    this.transform.SetPositionZ(0.0f);
  }

  protected void Update() => this.turnCooldown -= Time.deltaTime;

  public static void NotifyAllBossAwake()
  {
    foreach (FakeBat fakeBat in FakeBat.fakeBats)
    {
      if (!((Object) fakeBat == (Object) null))
        fakeBat.NotifyBossAwake();
    }
  }

  public void NotifyBossAwake() => this.state = FakeBat.States.Dormant;

  public static void SendAllOut()
  {
    foreach (FakeBat fakeBat in FakeBat.fakeBats)
    {
      if (!((Object) fakeBat == (Object) null))
        fakeBat.SendOut();
    }
  }

  public void SendOut()
  {
    if (this.state != FakeBat.States.Dormant)
      return;
    this.StartCoroutine("SendOutRoutine");
    this.StopCoroutine("BringInRoutine");
  }

  protected IEnumerator SendOutRoutine()
  {
    this.state = FakeBat.States.Out;
    this.transform.SetPosition2D((Vector2) this.grimm.transform.position);
    this.transform.SetPositionZ(0.0f);
    this.meshRenderer.enabled = true;
    this.spriteAnimator.Play("Bat Fly");
    int? selectedDirection = new int?();
    while (true)
    {
      float minInclusive1;
      float maxInclusive1;
      float minInclusive2;
      float maxInclusive2;
      int index1;
      float num;
      switch (selectedDirection ?? Random.Range(0, 4))
      {
        case 1:
          minInclusive1 = 1f;
          maxInclusive1 = 4f;
          minInclusive2 = 2f;
          maxInclusive2 = 3f;
          index1 = 1;
          num = 0.3f;
          break;
        case 2:
          minInclusive1 = -5f;
          maxInclusive1 = -3f;
          minInclusive2 = 0.5f;
          maxInclusive2 = 2f;
          index1 = 0;
          num = 0.5f;
          break;
        case 3:
          minInclusive1 = 1f;
          maxInclusive1 = 4f;
          minInclusive2 = -3f;
          maxInclusive2 = -2f;
          index1 = 1;
          num = 0.3f;
          break;
        default:
          minInclusive1 = 3f;
          maxInclusive1 = 5f;
          minInclusive2 = 0.5f;
          maxInclusive2 = 2f;
          index1 = 0;
          num = 0.5f;
          break;
      }
      int index2 = (index1 + 1) % 2;
      Vector2 accel = new Vector2(Random.Range(minInclusive1, maxInclusive1), Random.Range(minInclusive2, maxInclusive2));
      if (Random.Range(0, 1) == 0)
        accel[index2] = -accel[index2];
      Vector2 velocity = this.body.velocity;
      velocity[index1] *= num;
      this.body.velocity = velocity;
      accel *= 0.5f;
      Vector2 maxSpeed = accel * 10f;
      maxSpeed.x = Mathf.Abs(maxSpeed.x);
      maxSpeed.y = Mathf.Abs(maxSpeed.y);
      float timer;
      for (timer = 0.2f; (double) timer > 0.0; timer -= Time.deltaTime)
      {
        this.FaceDirection((double) this.body.velocity.x > 0.0 ? 1 : -1, false);
        this.Accelerate(accel, new Vector2(15f, 10f));
        yield return (object) null;
      }
      selectedDirection = new int?();
      for (timer = Random.Range(0.5f, 1.5f); !selectedDirection.HasValue && (double) timer > 0.0; timer -= Time.deltaTime)
      {
        this.FaceDirection((double) this.body.velocity.x > 0.0 ? 1 : -1, false);
        this.Accelerate(accel, maxSpeed);
        Vector2 position = (Vector2) this.transform.position;
        if ((double) position.x < 73.0)
        {
          selectedDirection = new int?(0);
          break;
        }
        if ((double) position.x > 99.0)
        {
          selectedDirection = new int?(2);
          break;
        }
        if ((double) position.y < 8.0)
        {
          selectedDirection = new int?(1);
          break;
        }
        if ((double) position.y > 15.0)
        {
          selectedDirection = new int?(3);
          break;
        }
        yield return (object) null;
      }
      accel = new Vector2();
      maxSpeed = new Vector2();
    }
  }

  public static void BringAllIn()
  {
    foreach (FakeBat fakeBat in FakeBat.fakeBats)
    {
      if (!((Object) fakeBat == (Object) null))
        fakeBat.BringIn();
    }
  }

  public void BringIn()
  {
    this.StartCoroutine("BringInRoutine");
    this.StopCoroutine("SendOutRoutine");
  }

  protected IEnumerator BringInRoutine()
  {
    this.state = FakeBat.States.In;
    this.FaceDirection((double) this.grimm.transform.position.x - (double) this.body.velocity.x > 0.0 ? 1 : -1, true);
    this.body.velocity = Vector2.zero;
    while (true)
    {
      Vector2 position1 = (Vector2) this.transform.position;
      Vector2 position2 = (Vector2) this.grimm.transform.position;
      Vector2 target = position2;
      double maxDistanceDelta = 25.0 * (double) Time.deltaTime;
      Vector2 vector2 = Vector2.MoveTowards(position1, target, (float) maxDistanceDelta);
      this.transform.SetPosition2D(vector2);
      if ((double) Vector2.Distance(vector2, position2) >= (double) Mathf.Epsilon)
        yield return (object) null;
      else
        break;
    }
    this.spriteAnimator.Play("Bat End");
    while ((double) this.spriteAnimator.ClipTimeSeconds < (double) this.spriteAnimator.CurrentClip.Duration - (double) Mathf.Epsilon)
      yield return (object) null;
    this.meshRenderer.enabled = false;
    this.transform.SetPositionY(-50f);
    this.state = FakeBat.States.Dormant;
  }

  private void FaceDirection(int sign, bool snap)
  {
    float num = Mathf.Abs(this.transform.localScale.x) * (float) sign;
    if (Mathf.Approximately(this.transform.localScale.x, num) || !snap && (double) this.turnCooldown > 0.0)
      return;
    if (!snap)
    {
      this.spriteAnimator.Play("Bat TurnToFly");
      this.spriteAnimator.PlayFromFrame(0);
      this.turnCooldown = 0.5f;
    }
    this.transform.SetScaleX(num);
  }

  private void Accelerate(Vector2 fixedAcceleration, Vector2 speedLimit)
  {
    Vector2 vector2 = this.body.velocity + fixedAcceleration / Time.fixedDeltaTime * Time.deltaTime;
    vector2.x = Mathf.Clamp(vector2.x, -speedLimit.x, speedLimit.x);
    vector2.y = Mathf.Clamp(vector2.y, -speedLimit.y, speedLimit.y);
    this.body.velocity = vector2;
  }

  private enum States
  {
    WaitingForBossAwake,
    Dormant,
    In,
    Out,
  }
}
