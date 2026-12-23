// Decompiled with JetBrains decompiler
// Type: TownGrass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class TownGrass : MonoBehaviour
{
  public GameObject[] debris;
  public GameObject nailEffectPrefab;
  public AudioClip[] cutSound;
  public AudioSource source;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!GrassCut.ShouldCut(collision))
      return;
    int num = (int) Mathf.Sign(collision.transform.position.x - this.transform.position.x);
    Vector3 position = (collision.transform.position + this.transform.position) / 2f;
    if ((bool) (Object) this.nailEffectPrefab)
    {
      GameObject gameObject = this.nailEffectPrefab.Spawn(position);
      Vector3 localScale = gameObject.transform.localScale;
      localScale.x = Mathf.Abs(localScale.x) * (float) -num;
      gameObject.transform.localScale = localScale;
    }
    else
      Debug.Log((object) ("No nail effect assigned to " + this.gameObject.name));
    if (this.debris.Length != 0)
    {
      foreach (GameObject debri in this.debris)
      {
        debri.SetActive(true);
        debri.transform.SetParent((Transform) null, true);
      }
    }
    else
      Debug.Log((object) ("No debris assigned to " + this.gameObject.name));
    if ((bool) (Object) this.source && this.cutSound.Length != 0)
    {
      this.source.transform.SetParent((Transform) null, true);
      this.source.PlayOneShot(this.cutSound[Random.Range(0, this.cutSound.Length)]);
    }
    this.gameObject.SetActive(false);
  }
}
