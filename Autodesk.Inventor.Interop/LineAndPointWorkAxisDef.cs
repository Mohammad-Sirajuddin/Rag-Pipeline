// Decompiled with JetBrains decompiler
// Type: Inventor.LineAndPointWorkAxisDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work axis that is along a line and passes through a point.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("18A18CCA-283E-4E06-9358-1949A91CECF1")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface LineAndPointWorkAxisDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent WorkAxis object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkAxis Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the line used to define a work axis that is along a line and passes through a point. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  [DispId(83979265)]
  object Line { [DispId(83979265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the point used to define a work axis that is along a line and passes through a point.. This object can be a vertex, WorkPoint, SketchPoint, or SketchPoint3D object.</summary>
  [DispId(83979266)]
  object Point { [DispId(83979266), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that gets all of the data defining a work axis that is along a line and passes through a point.</summary>
  /// <param name="Line">
  ///     <summary>Object that represents a line. This object can be a linear Edge, WorkAxis, SketchLine, or SketchLine3D object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Output object that represents a point. This object can be a vertex, WorkPoint, SketchPoint, or SketchPoint3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83979267)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Line, [MarshalAs(UnmanagedType.IDispatch)] out object Point);
}
