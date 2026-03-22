using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class NameValidatorTests
    {
        [Test] public void ValidName_ReturnsNull() => Assert.IsNull(NameValidator.Validate("Arthas"));
        [Test] public void TooShort_ReturnsError() => Assert.IsNotNull(NameValidator.Validate("Ab"));
        [Test] public void TooLong_ReturnsError() => Assert.IsNotNull(NameValidator.Validate("Abcdefghijklmnopqrstu"));
        [Test] public void Empty_ReturnsError() => Assert.IsNotNull(NameValidator.Validate(""));
        [Test] public void Null_ReturnsError() => Assert.IsNotNull(NameValidator.Validate(null));
        [Test] public void Whitespace_ReturnsError() => Assert.IsNotNull(NameValidator.Validate("   "));
        [Test] public void Numbers_ReturnsError() => Assert.IsNotNull(NameValidator.Validate("Player1"));
        [Test] public void Spaces_ReturnsError() => Assert.IsNotNull(NameValidator.Validate("First Last"));
        [Test] public void SpecialChars_ReturnsError() => Assert.IsNotNull(NameValidator.Validate("Name!"));

        [Test] public void MinLength_Valid() => Assert.IsNull(NameValidator.Validate("Abc"));
        [Test] public void MaxLength_Valid() => Assert.IsNull(NameValidator.Validate("Abcdefghijklmnopqrst"));

        [Test] public void Format_CapitalizesFirst() => Assert.AreEqual("Arthas", NameValidator.Format("arthas"));
        [Test] public void Format_LowercasesRest() => Assert.AreEqual("Arthas", NameValidator.Format("ARTHAS"));
        [Test] public void Format_SingleChar() => Assert.AreEqual("A", NameValidator.Format("a"));
        [Test] public void Format_Null_ReturnsNull() => Assert.IsNull(NameValidator.Format(null));
    }
}
