// Decompiled with JetBrains decompiler
// Type: Inventor.GeneralDataTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different family parameter value types.</summary>
[Guid("4CCC6B1E-7682-4867-8F9F-D79C67765C84")]
public enum GeneralDataTypeEnum
{
  /// <summary>Implies the value is a boolean.</summary>
  kBooleanGeneralData = 52481, // 0x0000CD01
  /// <summary>Implies the value is a collection.</summary>
  kCollectionGeneralData = 52482, // 0x0000CD02
  /// <summary>Implies the value is a double.</summary>
  kDoubleGeneralData = 52483, // 0x0000CD03
  /// <summary>Implies the value is an integer.</summary>
  kIntegerGeneralData = 52484, // 0x0000CD04
  /// <summary>Implies the value is a string.</summary>
  kStringGeneralData = 52485, // 0x0000CD05
  /// <summary>Implies the value is an IDispatch-based XML-DOM.</summary>
  kIDispatchGeneralData = 52486, // 0x0000CD06
  /// <summary>Implies the value is a v-table interface-based XML-DOM.</summary>
  kVTableGeneralData = 52487, // 0x0000CD07
}
