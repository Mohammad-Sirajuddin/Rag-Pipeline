// Decompiled with JetBrains decompiler
// Type: Inventor.CustomDictionary
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>CustomDictionary object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("88032CAE-3F85-4B0E-A4C0-9F76F490DDDC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CustomDictionary
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that imports words to this custom dictionary from an existing custom dictionary.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String indicating the full filename of an existing CustomDictionary.</summary>
  /// </param>
  /// <returns />
  [DispId(50463489)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ImportWordsFromExistingDictionary([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that adds a word to this custom dictionary.</summary>
  /// <param name="Word">
  ///     <summary>Input String indicating a word.</summary>
  /// </param>
  /// <returns />
  [DispId(50463490)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddWord([MarshalAs(UnmanagedType.BStr), In] string Word);

  /// <summary>Method that deletes a word from this custom dictionary.</summary>
  /// <param name="Word">
  ///     <summary>Input String indicating a word.</summary>
  /// </param>
  /// <returns />
  [DispId(50463491)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteWord([MarshalAs(UnmanagedType.BStr), In] string Word);

  /// <summary>Method that gets all words in this custom dictionary.</summary>
  /// <param name="Words">
  ///     <summary>Output array of Strings contains all the words in the dictionary.</summary>
  /// </param>
  /// <returns />
  [DispId(50463492)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetWords([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Words);

  /// <summary>Read-only property that returns the name of the CustomDictionary.</summary>
  [DispId(50463493)]
  string Name { [DispId(50463493), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the fully qualified file name of the CustomDictionary.</summary>
  [DispId(50463494)]
  string FullFileName { [DispId(50463494), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that removes the CustomDictionary from the custom dictionaries.</summary>
  /// <returns />
  [DispId(50463495)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove();
}
