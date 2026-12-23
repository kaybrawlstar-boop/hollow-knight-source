// Decompiled with JetBrains decompiler
// Type: SpriteTweenColorNeutral
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class SpriteTweenColorNeutral : MonoBehaviour
{
  private Color Color = new Color(1f, 1f, 1f, 1f);
  private float Duration = 0.25f;

  private void ColorReturnNeutral()
  {
    iTween.ValueTo(this.gameObject, new Hashtable()
    {
      {
        (object) "from",
        (object) this.GetComponent<tk2dSprite>().color
      },
      {
        (object) "to",
        (object) this.Color
      },
      {
        (object) "time",
        (object) this.Duration
      },
      {
        (object) "OnUpdate",
        (object) "updateSpriteColor"
      },
      {
        (object) "looptype",
        (object) iTween.LoopType.none
      },
      {
        (object) "easetype",
        (object) iTween.EaseType.linear
      }
    });
  }

  private void updateSpriteColor(Color color) => this.GetComponent<tk2dSprite>().color = color;

  private void onEnable()
  {
  }
}
