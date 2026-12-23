// Decompiled with JetBrains decompiler
// Type: EndBossSceneTimer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class EndBossSceneTimer : MonoBehaviour
{
  [SerializeField]
  private float delay = 10f;

  private void OnEnable() => this.StartCoroutine((IEnumerator) this.Delayed());

  private void OnDisable() => this.StopAllCoroutines();

  private IEnumerator Delayed()
  {
    yield return (object) new WaitForSeconds(this.delay);
    if ((bool) (Object) BossSceneController.Instance)
      BossSceneController.Instance.EndBossScene();
  }
}
