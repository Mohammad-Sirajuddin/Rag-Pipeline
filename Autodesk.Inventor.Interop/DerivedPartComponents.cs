// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedPartComponents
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

/// <summary>The DerivedPartComponents collection object provides access to all of the existing objects in a part and provides methods to create additional derived components.</summary>
[Guid("CF891949-B3AD-4A38-9254-7CAFE0F3B7F6")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DerivedPartComponents : IEnumerable
{
  /// <summary>Method that creates a new DerivedPartDefinition using the information supplied by the input DerivedPartDefinition object. If successful, the new DerivedPartComponent is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input object that defines the derived component.</summary>
  /// </param>
  /// <returns />
  [DispId(83928577)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartComponent Add([MarshalAs(UnmanagedType.Interface), In] DerivedPartDefinition Definition);

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83928578)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartUniformScaleDef CreateDefinition([MarshalAs(UnmanagedType.BStr), In] string FullDocumentName);

  /// <summary>Method that creates a new DerivedPartUniformScaleDef object.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the name of the file to create the definition for.</summary>
  /// </param>
  /// <returns />
  [DispId(83928582)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartUniformScaleDef CreateUniformScaleDef([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that creates a new DerivedPartTransformDef object.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the name of the file to create the definition for.</summary>
  /// </param>
  /// <returns />
  [DispId(83928583)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartTransformDef CreateTransformDef([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that creates a new DerivedPartCoordinateSystemDef object.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the name of the file to create the definition for.</summary>
  /// </param>
  /// <returns />
  [DispId(83928584)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartCoordinateSystemDef CreateCoordinateSystemDef([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(83928579)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartUniformScaleDef _CreateUniformScaleDef([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83928580)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartTransformDef _CreateTransformDef([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(83928581)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DerivedPartCoordinateSystemDef _CreateCoordinateSystemDef([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  DerivedPartComponent this[[In] int Value] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns the parent ComponentDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
