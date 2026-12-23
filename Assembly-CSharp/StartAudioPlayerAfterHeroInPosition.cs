// Decompiled with JetBrains decompiler
// Type: StartAudioPlayerAfterHeroInPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class StartAudioPlayerAfterHeroInPosition : MonoBehaviour
{
  protected IEnumerator Start()
  {
    yield return (object) null;
    while ((Object) HeroController.instance == (Object) null || !HeroController.instance.isHeroInPosition)
      yield return (object) null;
    AudioSource component = this.GetComponent<AudioSource>();
    if ((Object) component != (Object) null)
      component.Play();
  }
}
