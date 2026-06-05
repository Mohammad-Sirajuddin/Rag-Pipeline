// Decompiled with JetBrains decompiler
// Type: Inventor.UnfoldMethods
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

/// <summary>Provides access to the unfold method list (collection of &lt;link Inventor::UnfoldMethod, UnfoldMethod&gt; objects) for a particular sheet metal style.</summary>
[Guid("5D0AB9A7-FCDB-4815-837B-BDCADEE5CEB2")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface UnfoldMethods : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  UnfoldMethod this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a linear unfold method to the collection and returns the created UnfoldMethod object.</summary>
  /// <param name="Name">
  ///     <summary>Input String used to specify the name of the UnfoldMethod. This name must be unique with respect to other UnfoldMethod objects. If a unique name is not provided, an error will occur.</summary>
  /// </param>
  /// <param name="Value">
  ///     <summary>Input String used to specify the k Factor value for this UnfoldMethod object. This can be an expression. This parameter determines where the bend allowance is calculated. The allowable range is from 0 to 1. The bend allowance is calculated using the following equation: 2*Pi*(Bend Radius + Linear Offset*Thickness/2)*(Bend Angle/360)</summary>
  /// </param>
  /// <returns />
  [DispId(150996225 /*0x09000501*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnfoldMethod AddLinearUnfoldMethod([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string Value);

  /// <summary>Method that adds a BendTable unfold method to the collection and returns the created UnfoldMethod object.</summary>
  /// <param name="Name">
  ///     <summary>Input String used to specify the name of bendtable UnfoldMethod. This name must be unique with respect to other UnfoldMethod objects. If a unique name is not provided, an error will occur.</summary>
  /// </param>
  /// <param name="FileName">
  ///     <summary>Input String used to specify the name of the bend table. This is a text file in the format specified in the Sheet Metal documentation. When the UnfoldMethod object is created, the bend table information is extracted from the input file and saved in the sheet metal document. Not relationship is maintained to the original bend table file to it can moved or deleted without any loss of bend table info. This also means that if the text file is changed later, the UnfoldMethod object will not detect the changes and it will have no impact on the bend table.</summary>
  /// </param>
  /// <returns />
  [DispId(150996226 /*0x09000502*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnfoldMethod AddBendTableFromFile([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Method that adds an equation linear unfold method to the collection and returns the created UnfoldMethod object. The new unfold method will have a single equation that specifies that the bend compensation will be 0 for a bend from 0 to 180 degrees. You can edit the equation to the desired equation using the functionality of the returned UnfoldMethod object.</summary>
  /// <param name="Name">
  ///     <summary>Input String used to specify the name of the UnfoldMethod. This name must be unique with respect to other UnfoldMethod objects. If a unique name is not provided, an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(150996227 /*0x09000503*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnfoldMethod AddEquationUnfoldMethod([MarshalAs(UnmanagedType.BStr), In] string Name);
}
