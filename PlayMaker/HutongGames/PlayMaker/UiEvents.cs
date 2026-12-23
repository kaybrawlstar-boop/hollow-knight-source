// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.UiEvents
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[Flags]
[Serializable]
public enum UiEvents
{
  None = 0,
  Click = 1,
  BeginDrag = 2,
  Drag = 4,
  EndDrag = 8,
  Drop = 16, // 0x00000010
  PointerClick = 32, // 0x00000020
  PointerDown = 64, // 0x00000040
  PointerEnter = 128, // 0x00000080
  PointerExit = 256, // 0x00000100
  PointerUp = 512, // 0x00000200
  EndEdit = 1024, // 0x00000400
  BoolValueChanged = 2048, // 0x00000800
  FloatValueChanged = 4096, // 0x00001000
  IntValueChanged = 8192, // 0x00002000
  Vector2ValueChanged = 16384, // 0x00004000
  DragEvents = EndDrag | Drag | BeginDrag, // 0x0000000E
  PointerEvents = PointerUp | PointerExit | PointerEnter | PointerDown | PointerClick, // 0x000003E0
}
