// Decompiled with JetBrains decompiler
// Type: GrassCut
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class GrassCut : MonoBehaviour
{
  public SpriteRenderer[] disable;
  public SpriteRenderer[] enable;
  [Space]
  public Collider2D[] disableColliders;
  public Collider2D[] enableColliders;
  [Space]
  public GameObject particles;
  public GameObject cutEffectPrefab;
  private Collider2D col;

  private void Awake() => this.col = this.GetComponent<Collider2D>();

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!GrassCut.ShouldCut(collision))
      return;
    GrassBehaviour componentInParent = this.GetComponentInParent<GrassBehaviour>();
    foreach (Renderer renderer in this.disable)
      renderer.enabled = false;
    foreach (Renderer renderer in this.enable)
      renderer.enabled = true;
    foreach (Behaviour disableCollider in this.disableColliders)
      disableCollider.enabled = false;
    foreach (Behaviour enableCollider in this.enableColliders)
      enableCollider.enabled = true;
    if ((bool) (Object) this.particles)
    {
      Renderer component = this.particles.GetComponent<Renderer>();
      if ((bool) (Object) component && (bool) (Object) componentInParent)
        component.material.color = componentInParent.SharedMaterial.color;
      this.particles.SetActive(true);
      this.particles.transform.position = new Vector3(this.particles.transform.position.x, this.particles.transform.position.y, this.particles.transform.position.z);
    }
    if ((bool) (Object) componentInParent)
      componentInParent.CutReact(collision);
    if ((bool) (Object) this.cutEffectPrefab)
    {
      Vector3 position = (collision.bounds.center + this.col.bounds.center) / 2f;
      float num = Mathf.Sign(this.transform.position.x - collision.transform.position.x);
      this.cutEffectPrefab.Spawn(position);
      this.cutEffectPrefab.transform.SetScaleX((float) (-(double) num * 0.60000002384185791));
      this.cutEffectPrefab.transform.SetScaleY(1f);
    }
    Object.Destroy((Object) this);
  }

  public static bool ShouldCut(Collider2D collision)
  {
    return collision.tag == "Nail Attack" || collision.tag == "HeroBox" && HeroController.instance.cState.superDashing || collision.tag == "Sharp Shadow";
  }
}
