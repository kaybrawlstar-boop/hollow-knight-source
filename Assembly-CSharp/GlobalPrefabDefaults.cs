// Decompiled with JetBrains decompiler
// Type: GlobalPrefabDefaults
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class GlobalPrefabDefaults : MonoBehaviour
{
  public static GlobalPrefabDefaults Instance;
  public GameObject bloodSplatterParticle;
  public float speedMultiplier = 1.2f;
  public float amountMultiplier = 1.3f;
  private ParticleSystem.MinMaxGradient initialBloodColour;

  private void Awake() => GlobalPrefabDefaults.Instance = this;

  private void Start()
  {
    if (!(bool) (Object) this.bloodSplatterParticle)
      return;
    ParticleSystem component = this.bloodSplatterParticle.GetComponent<ParticleSystem>();
    if (!(bool) (Object) component)
      return;
    this.initialBloodColour = component.main.startColor;
  }

  public void SpawnBlood(
    Vector3 position,
    short minCount,
    short maxCount,
    float minSpeed,
    float maxSpeed,
    float angleMin = 0.0f,
    float angleMax = 360f,
    Color? colorOverride = null)
  {
    if (!(bool) (Object) this.bloodSplatterParticle)
      return;
    ParticleSystem component = this.bloodSplatterParticle.Spawn().GetComponent<ParticleSystem>();
    if (!(bool) (Object) component)
      return;
    component.Stop();
    component.emission.SetBursts(new ParticleSystem.Burst[1]
    {
      new ParticleSystem.Burst(0.0f, (short) Mathf.RoundToInt((float) minCount * this.amountMultiplier), (short) Mathf.RoundToInt((float) maxCount * this.amountMultiplier))
    });
    ParticleSystem.MainModule main = component.main with
    {
      maxParticles = Mathf.RoundToInt((float) maxCount * this.amountMultiplier),
      startSpeed = new ParticleSystem.MinMaxCurve(minSpeed * this.speedMultiplier, maxSpeed * this.speedMultiplier),
      startColor = colorOverride.HasValue ? new ParticleSystem.MinMaxGradient(colorOverride.Value) : this.initialBloodColour
    };
    float num;
    component.shape.arc = num = angleMax - angleMin;
    component.transform.SetRotation2D(angleMin);
    component.transform.position = position;
    component.Play();
  }
}
