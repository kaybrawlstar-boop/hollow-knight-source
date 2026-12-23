// Decompiled with JetBrains decompiler
// Type: BreakableObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class BreakableObject : MonoBehaviour
{
  public GameObject[] flingDebris;
  public float attackMagnitude = 6f;
  [Space]
  public BreakableObject.Direction right;
  public BreakableObject.Direction left;
  public BreakableObject.Direction up;
  public BreakableObject.Direction down;
  [Space]
  public Probability.ProbabilityGameObject[] containingParticles;
  public BreakableObject.FlingObject[] flingObjectRegister;
  [Space]
  public GameObject objectNailEffectPrefab;
  public GameObject midpointNailEffectPrefab;
  public GameObject spellHitEffectPrefab;
  [Space]
  public AudioClip[] cutSound;
  public float pitchMin = 0.9f;
  public float pitchMax = 1.1f;
  private AudioSource source;
  private bool activated;

  private void Awake() => this.source = this.GetComponent<AudioSource>();

  private void Start()
  {
    if ((double) Mathf.Abs(this.transform.position.z - 0.004f) <= 1.0)
      return;
    if ((bool) (UnityEngine.Object) this.source)
      this.source.enabled = false;
    Collider2D component = this.GetComponent<Collider2D>();
    if ((bool) (UnityEngine.Object) component)
      component.enabled = false;
    this.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated)
      return;
    bool flag = false;
    int num1 = (int) Mathf.Sign(this.transform.position.x - collision.transform.position.x);
    float num2 = 1f;
    BreakableObject.Direction direction = (BreakableObject.Direction) null;
    if (collision.tag == "Nail Attack")
    {
      flag = true;
      num2 = this.attackMagnitude;
      if ((bool) (UnityEngine.Object) this.objectNailEffectPrefab)
      {
        GameObject gameObject = this.objectNailEffectPrefab.Spawn(this.transform.position);
        Vector3 localScale = gameObject.transform.localScale;
        localScale.x = Mathf.Abs(localScale.x) * (float) num1;
        gameObject.transform.localScale = localScale;
      }
      if ((bool) (UnityEngine.Object) this.midpointNailEffectPrefab)
      {
        GameObject gameObject = this.midpointNailEffectPrefab.Spawn((collision.transform.position + this.transform.position) / 2f);
        Vector3 localScale = gameObject.transform.localScale;
        localScale.x = Mathf.Abs(localScale.x) * (float) num1;
        gameObject.transform.localScale = localScale;
      }
      float num3 = PlayMakerFSM.FindFsmOnGameObject(collision.gameObject, "damages_enemy").FsmVariables.FindFsmFloat("direction").Value;
      if ((double) num3 < 45.0)
        direction = this.right;
      else if ((double) num3 < 135.0)
        direction = this.up;
      else if ((double) num3 < 225.0)
        direction = this.left;
      else if ((double) num3 < 360.0)
        direction = this.down;
      if (direction != null && (bool) (UnityEngine.Object) direction.effectPrefab)
      {
        GameObject gameObject = direction.effectPrefab.Spawn(this.transform.position);
        if ((bool) (UnityEngine.Object) gameObject)
        {
          gameObject.transform.localScale = direction.scale;
          gameObject.transform.localEulerAngles = direction.rotation;
        }
      }
    }
    else if (collision.tag == "Hero Spell")
    {
      flag = true;
      if ((bool) (UnityEngine.Object) this.spellHitEffectPrefab)
        this.spellHitEffectPrefab.Spawn(this.transform.position);
      else
        Debug.Log((object) ("No spell hit effect assigned to: " + this.gameObject.name));
    }
    if (!flag)
      return;
    if (this.containingParticles.Length != 0)
    {
      GameObject prefab = Probability.GetRandomGameObjectByProbability(this.containingParticles);
      if ((bool) (UnityEngine.Object) prefab)
      {
        if ((UnityEngine.Object) prefab.transform.parent != (UnityEngine.Object) this.transform)
        {
          BreakableObject.FlingObject flingObject1 = (BreakableObject.FlingObject) null;
          foreach (BreakableObject.FlingObject flingObject2 in this.flingObjectRegister)
          {
            if ((UnityEngine.Object) flingObject2.referenceObject == (UnityEngine.Object) prefab)
            {
              flingObject1 = flingObject2;
              break;
            }
          }
          if (flingObject1 != null)
            flingObject1.Fling(this.transform.position);
          else
            prefab = prefab.Spawn(this.transform.position);
        }
        prefab.SetActive(true);
      }
    }
    foreach (GameObject flingDebri in this.flingDebris)
    {
      if ((bool) (UnityEngine.Object) flingDebri)
      {
        flingDebri.SetActive(true);
        double num4 = (double) UnityEngine.Random.Range(direction.minFlingSpeed, direction.maxFlingSpeed) * (double) num2;
        float num5 = UnityEngine.Random.Range(direction.minFlingAngle, direction.maxFlingAngle);
        Vector2 force = new Vector2((float) num4 * Mathf.Cos(num5 * ((float) Math.PI / 180f)), (float) num4 * Mathf.Sin(num5 * ((float) Math.PI / 180f)));
        Rigidbody2D component = flingDebri.GetComponent<Rigidbody2D>();
        if ((bool) (UnityEngine.Object) component)
          component.AddForce(force, ForceMode2D.Impulse);
      }
    }
    if ((bool) (UnityEngine.Object) this.source && this.cutSound.Length != 0)
    {
      this.source.clip = this.cutSound[UnityEngine.Random.Range(0, this.cutSound.Length)];
      this.source.pitch = UnityEngine.Random.Range(this.pitchMin, this.pitchMax);
      this.source.Play();
    }
    GameCameras objectOfType = UnityEngine.Object.FindObjectOfType<GameCameras>();
    if ((bool) (UnityEngine.Object) objectOfType)
      objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
    SpriteRenderer component1 = this.GetComponent<SpriteRenderer>();
    if ((bool) (UnityEngine.Object) component1)
      component1.enabled = false;
    this.activated = true;
  }

  [Serializable]
  public class Direction
  {
    public GameObject effectPrefab;
    public Vector3 scale = Vector3.one;
    public Vector3 rotation;
    [Space]
    public float minFlingSpeed = 4f;
    public float maxFlingSpeed = 4f;
    public float minFlingAngle = 5f;
    public float maxFlingAngle = 5f;
  }

  [Serializable]
  public class FlingObject
  {
    public GameObject referenceObject;
    [Space]
    public int spawnMin = 25;
    public int spawnMax = 30;
    public float speedMin = 9f;
    public float speedMax = 20f;
    public float angleMin = 20f;
    public float angleMax = 160f;
    public Vector2 originVariation = new Vector2(0.5f, 0.5f);

    public void Fling(Vector3 origin)
    {
      if (!(bool) (UnityEngine.Object) this.referenceObject)
        return;
      int num1 = UnityEngine.Random.Range(this.spawnMin, this.spawnMax + 1);
      for (int index = 0; index < num1; ++index)
      {
        GameObject gameObject = this.referenceObject.Spawn();
        if ((bool) (UnityEngine.Object) gameObject)
        {
          gameObject.transform.position = origin + new Vector3(UnityEngine.Random.Range(-this.originVariation.x, this.originVariation.x), UnityEngine.Random.Range(-this.originVariation.y, this.originVariation.y), 0.0f);
          double num2 = (double) UnityEngine.Random.Range(this.speedMin, this.speedMax);
          float num3 = UnityEngine.Random.Range(this.angleMin, this.angleMax);
          Vector2 force = new Vector2((float) num2 * Mathf.Cos(num3 * ((float) Math.PI / 180f)), (float) num2 * Mathf.Sin(num3 * ((float) Math.PI / 180f)));
          Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
          if ((bool) (UnityEngine.Object) component)
            component.AddForce(force, ForceMode2D.Impulse);
        }
      }
    }
  }
}
