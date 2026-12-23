// Decompiled with JetBrains decompiler
// Type: tk2dSpriteFromTexture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using tk2dRuntime;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/Sprite/tk2dSpriteFromTexture")]
[ExecuteInEditMode]
public class tk2dSpriteFromTexture : MonoBehaviour
{
  public Texture texture;
  public tk2dSpriteCollectionSize spriteCollectionSize = new tk2dSpriteCollectionSize();
  public tk2dBaseSprite.Anchor anchor = tk2dBaseSprite.Anchor.MiddleCenter;
  private tk2dSpriteCollectionData spriteCollection;
  private tk2dBaseSprite _sprite;

  private tk2dBaseSprite Sprite
  {
    get
    {
      if ((Object) this._sprite == (Object) null)
      {
        this._sprite = this.GetComponent<tk2dBaseSprite>();
        if ((Object) this._sprite == (Object) null)
        {
          Debug.Log((object) "tk2dSpriteFromTexture - Missing sprite object. Creating.");
          this._sprite = (tk2dBaseSprite) this.gameObject.AddComponent<tk2dSprite>();
        }
      }
      return this._sprite;
    }
  }

  private void Awake() => this.Create(this.spriteCollectionSize, this.texture, this.anchor);

  public bool HasSpriteCollection => (Object) this.spriteCollection != (Object) null;

  private void OnDestroy()
  {
    this.DestroyInternal();
    Renderer component = this.GetComponent<Renderer>();
    if (!((Object) component != (Object) null))
      return;
    component.material = (Material) null;
  }

  public void Create(
    tk2dSpriteCollectionSize spriteCollectionSize,
    Texture texture,
    tk2dBaseSprite.Anchor anchor)
  {
    this.DestroyInternal();
    if (!((Object) texture != (Object) null))
      return;
    this.spriteCollectionSize.CopyFrom(spriteCollectionSize);
    this.texture = texture;
    this.anchor = anchor;
    GameObject parentObject = new GameObject("tk2dSpriteFromTexture - " + texture.name);
    parentObject.transform.localPosition = Vector3.zero;
    parentObject.transform.localRotation = Quaternion.identity;
    parentObject.transform.localScale = Vector3.one;
    parentObject.hideFlags = HideFlags.DontSave;
    Vector2 anchorOffset = tk2dSpriteGeomGen.GetAnchorOffset(anchor, (float) texture.width, (float) texture.height);
    this.spriteCollection = SpriteCollectionGenerator.CreateFromTexture(parentObject, texture, spriteCollectionSize, new Vector2((float) texture.width, (float) texture.height), new string[1]
    {
      "unnamed"
    }, new Rect[1]
    {
      new Rect(0.0f, 0.0f, (float) texture.width, (float) texture.height)
    }, (Rect[]) null, new Vector2[1]{ anchorOffset }, new bool[1]);
    string str = "SpriteFromTexture " + texture.name;
    this.spriteCollection.spriteCollectionName = str;
    this.spriteCollection.spriteDefinitions[0].material.name = str;
    this.spriteCollection.spriteDefinitions[0].material.hideFlags = HideFlags.DontSave | HideFlags.HideInInspector;
    this.Sprite.SetSprite(this.spriteCollection, 0);
  }

  public void Clear() => this.DestroyInternal();

  public void ForceBuild()
  {
    this.DestroyInternal();
    this.Create(this.spriteCollectionSize, this.texture, this.anchor);
  }

  private void DestroyInternal()
  {
    if (!((Object) this.spriteCollection != (Object) null))
      return;
    if ((Object) this.spriteCollection.spriteDefinitions[0].material != (Object) null)
      Object.DestroyImmediate((Object) this.spriteCollection.spriteDefinitions[0].material);
    Object.DestroyImmediate((Object) this.spriteCollection.gameObject);
    this.spriteCollection = (tk2dSpriteCollectionData) null;
  }
}
