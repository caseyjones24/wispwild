// Unity's own switch for leaving out the checks it adds around every reference and every list when it turns C# into C++ (for the Xbox).
// It is found by its name, so it is written out here as Unity asks. Used only on the translated game and on the few classes under it,
// where a reference has already been looked at and a number is always inside its list.
using System;

namespace Unity.IL2CPP.CompilerServices {
  public enum Option { NullChecks = 1, ArrayBoundsChecks = 2, DivideByZeroChecks = 3 }
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
  public sealed class Il2CppSetOptionAttribute : Attribute { public Option Option { get; } public object Value { get; } public Il2CppSetOptionAttribute(Option option, object value) { Option = option; Value = value; } }
}
