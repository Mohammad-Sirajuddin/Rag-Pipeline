// Decompiled with JetBrains decompiler
// Type: Inventor.HelicalCurveShapeDefinitionRows
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>HelicalCurveShapeDefinitionRows object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("40AA25E1-641B-4765-9904-65F26FA457FF")]
[ComImport]
public interface HelicalCurveShapeDefinitionRows : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  HelicalCurveShapeDefinitionRow this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Adds a new HelicalCurveShapeDefinitionRow.</summary>
  /// <param name="Diameter">
  ///     <summary>Input value that defines the diameter of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Pitch">
  ///     <summary>Optional input value that defines the pitch of the helical curve. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is required if  the ShapeDefinitionType is specified as kPitchAndRevolutionShapeType or kPitchAndHeightShapeType.</summary>
  /// </param>
  /// <param name="Revolution">
  ///     <summary>Optional input Double value that defines the revolution of the helical curve. This is required if  the ShapeDefinitionType is specified as kPitchAndRevolutionShapeType or kRevolutionAndHeightShapeType.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Optional input value that defines the overall height of the helical curve till this row. This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. This is required if  the ShapeDefinitionType is specified as kPitchAndHeightShapeType or kRevolutionAndHeightShapeType.</summary>
  /// </param>
  /// <param name="Index">
  ///     <summary>Optional input value that specifies the index of the row to insert. If not provided this defaults to 0 means it will be placed at last.</summary>
  /// </param>
  /// <returns />
  [DispId(84075009)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HelicalCurveShapeDefinitionRow Add(
    [MarshalAs(UnmanagedType.Struct), In] object Diameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Pitch,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Revolution,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Height,
    [MarshalAs(UnmanagedType.Struct), In] object Index = 0);
}
