// Decompiled with JetBrains decompiler
// Type: Inventor.ShiftStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumeration of the 'shift' key (SHIFT, CTRL and ALT) combination.</summary>
[Guid("84094AF2-BC3B-4EEC-BE9F-6C52F372A6A7")]
public enum ShiftStateEnum
{
  /// <summary>None of the 'shift' keys pressed.</summary>
  kShiftStateNone,
  /// <summary>&lt;SHIFT&gt; key pressed.</summary>
  kShiftStateShift,
  /// <summary>&lt;CTRL&gt; key pressed.</summary>
  kShiftStateCtrl,
  /// <summary>&lt;SHIFT&gt; + &lt;CTRL&gt; keys pressed.</summary>
  kShiftStateShiftCtrl,
  /// <summary>&lt;ALT&gt; key pressed.</summary>
  kShiftStateAlt,
  /// <summary>&lt;SHIFT&gt; + &lt;ALT&gt; keys pressed.</summary>
  kShiftStateShiftAlt,
  /// <summary>&lt;CTRL&gt; + &lt;ALT&gt; keys pressed.</summary>
  kShiftStateCtrlAlt,
  /// <summary>&lt;SHIFT&gt; + &lt;CTRL&gt; + &lt;ALT&gt; keys pressed.</summary>
  kShiftStateShiftCtrlAlt,
}
