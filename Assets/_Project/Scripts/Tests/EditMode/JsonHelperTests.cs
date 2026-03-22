using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class JsonHelperTests
    {
        // ── BuildObject ────────────────────────────────────────

        [Test]
        public void BuildObject_StringValue_EscapesQuotes()
        {
            var json = JsonHelper.BuildObject(("name", "say \"hello\""));
            Assert.AreEqual("{\"name\":\"say \\\"hello\\\"\"}", json);
        }

        [Test]
        public void BuildObject_IntValue()
        {
            var json = JsonHelper.BuildObject(("level", 50));
            Assert.AreEqual("{\"level\":50}", json);
        }

        [Test]
        public void BuildObject_BoolValue_Lowercase()
        {
            var json = JsonHelper.BuildObject(("active", true), ("dead", false));
            Assert.AreEqual("{\"active\":true,\"dead\":false}", json);
        }

        [Test]
        public void BuildObject_NullValue()
        {
            var json = JsonHelper.BuildObject(("data", null));
            Assert.AreEqual("{\"data\":null}", json);
        }

        [Test]
        public void BuildObject_FloatValue_InvariantCulture()
        {
            var json = JsonHelper.BuildObject(("x", 1.5f));
            Assert.IsTrue(json.Contains("1.5"), $"Expected 1.5 but got: {json}");
        }

        [Test]
        public void BuildObject_MultipleFields()
        {
            var json = JsonHelper.BuildObject(("a", 1), ("b", "two"));
            Assert.AreEqual("{\"a\":1,\"b\":\"two\"}", json);
        }

        // ── ParseObject ────────────────────────────────────────

        [Test]
        public void ParseObject_SimpleKV()
        {
            var dict = JsonHelper.ParseObject("{\"name\":\"test\",\"level\":5}");
            Assert.AreEqual("test", dict["name"]);
            Assert.AreEqual("5", dict["level"]);
        }

        [Test]
        public void ParseObject_EscapedString()
        {
            var dict = JsonHelper.ParseObject("{\"msg\":\"say \\\"hi\\\"\"}");
            Assert.AreEqual("say \\\"hi\\\"", dict["msg"]);
        }

        [Test]
        public void ParseObject_EmptyObject()
        {
            var dict = JsonHelper.ParseObject("{}");
            Assert.AreEqual(0, dict.Count);
        }

        // ── ParseArray ─────────────────────────────────────────

        [Test]
        public void ParseArray_EmptyArray()
        {
            var rows = JsonHelper.ParseArray("[]");
            Assert.AreEqual(0, rows.Count);
        }

        [Test]
        public void ParseArray_SingleRow()
        {
            var rows = JsonHelper.ParseArray("[{\"id\":1}]");
            Assert.AreEqual(1, rows.Count);
            Assert.AreEqual(1, rows[0].GetInt("id"));
        }

        [Test]
        public void ParseArray_MultipleRows()
        {
            var rows = JsonHelper.ParseArray("[{\"id\":1},{\"id\":2}]");
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual(2, rows[1].GetInt("id"));
        }

        [Test]
        public void ParseArray_LeadingWhitespace()
        {
            var rows = JsonHelper.ParseArray("  [{\"id\":1}]");
            Assert.AreEqual(1, rows.Count);
        }

        [Test]
        public void ParseArray_NullInput()
        {
            var rows = JsonHelper.ParseArray(null);
            Assert.AreEqual(0, rows.Count);
        }

        // ── JsonRow ────────────────────────────────────────────

        [Test]
        public void JsonRow_GetString_Missing_ReturnsEmpty()
        {
            var rows = JsonHelper.ParseArray("[{\"a\":\"1\"}]");
            Assert.AreEqual("", rows[0].GetString("missing"));
        }

        [Test]
        public void JsonRow_GetInt_Invalid_ReturnsZero()
        {
            var rows = JsonHelper.ParseArray("[{\"a\":\"notanumber\"}]");
            Assert.AreEqual(0, rows[0].GetInt("a"));
        }
    }
}
