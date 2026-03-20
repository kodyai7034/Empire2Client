using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class ChatSanitizerTests
    {
        [Test]
        public void Null_ReturnsNull()
        {
            Assert.IsNull(ChatSanitizer.Sanitize(null));
        }

        [Test]
        public void Empty_ReturnsNull()
        {
            Assert.IsNull(ChatSanitizer.Sanitize(""));
        }

        [Test]
        public void WhitespaceOnly_ReturnsNull()
        {
            Assert.IsNull(ChatSanitizer.Sanitize("   "));
        }

        [Test]
        public void PlainText_PassesThrough()
        {
            Assert.AreEqual("Hello world", ChatSanitizer.Sanitize("Hello world"));
        }

        [Test]
        public void RichTextTags_Stripped()
        {
            Assert.AreEqual("bold text", ChatSanitizer.Sanitize("<b>bold text</b>"));
        }

        [Test]
        public void ColorTags_Stripped()
        {
            Assert.AreEqual("red text", ChatSanitizer.Sanitize("<color=#ff0000>red text</color>"));
        }

        [Test]
        public void SizeTags_Stripped()
        {
            Assert.AreEqual("big", ChatSanitizer.Sanitize("<size=99>big</size>"));
        }

        [Test]
        public void NestedTags_AllStripped()
        {
            Assert.AreEqual("nested", ChatSanitizer.Sanitize("<b><color=red><size=50>nested</size></color></b>"));
        }

        [Test]
        public void ExceedsMaxLength_Truncated()
        {
            string longMessage = new string('A', 600);
            string result = ChatSanitizer.Sanitize(longMessage);
            Assert.AreEqual(ChatSanitizer.MaxMessageLength, result.Length);
        }

        [Test]
        public void ExactlyMaxLength_NotTruncated()
        {
            string exactMessage = new string('B', ChatSanitizer.MaxMessageLength);
            Assert.AreEqual(exactMessage, ChatSanitizer.Sanitize(exactMessage));
        }

        [Test]
        public void TagsOnlyContent_ReturnsNull()
        {
            Assert.IsNull(ChatSanitizer.Sanitize("<b></b>"));
        }

        [Test]
        public void LeadingTrailingWhitespace_Trimmed()
        {
            Assert.AreEqual("hello", ChatSanitizer.Sanitize("  hello  "));
        }

        [Test]
        public void MixedContentAndTags_TextPreserved()
        {
            Assert.AreEqual("I am a system message",
                ChatSanitizer.Sanitize("<color=#ff0000>I am</color> a <b>system</b> message"));
        }
    }
}
