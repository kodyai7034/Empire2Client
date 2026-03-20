using NUnit.Framework;
using System.Collections.Generic;

namespace Empire2.Tests
{
    /// <summary>
    /// Tests for dirty flag tracking logic.
    /// Uses a simple HashSet<int> to mirror ServerCharacterManager's implementation.
    /// </summary>
    [TestFixture]
    public class DirtyFlagTests
    {
        private HashSet<int> dirtyFlags;

        [SetUp]
        public void Setup()
        {
            dirtyFlags = new HashSet<int>();
        }

        [Test]
        public void NewCharacter_NotDirty()
        {
            Assert.IsFalse(dirtyFlags.Contains(1));
        }

        [Test]
        public void MarkDirty_SetsDirty()
        {
            dirtyFlags.Add(1);
            Assert.IsTrue(dirtyFlags.Contains(1));
        }

        [Test]
        public void ClearDirty_ClearsDirty()
        {
            dirtyFlags.Add(1);
            dirtyFlags.Remove(1);
            Assert.IsFalse(dirtyFlags.Contains(1));
        }

        [Test]
        public void ClearDirty_WhenNotDirty_NoError()
        {
            dirtyFlags.Remove(1);
            Assert.IsFalse(dirtyFlags.Contains(1));
        }

        [Test]
        public void MultipleConnections_Independent()
        {
            dirtyFlags.Add(1);
            dirtyFlags.Add(2);
            Assert.IsTrue(dirtyFlags.Contains(1));
            Assert.IsTrue(dirtyFlags.Contains(2));

            dirtyFlags.Remove(1);
            Assert.IsFalse(dirtyFlags.Contains(1));
            Assert.IsTrue(dirtyFlags.Contains(2));
        }

        [Test]
        public void MarkDirtyTwice_StillDirty()
        {
            dirtyFlags.Add(1);
            dirtyFlags.Add(1);
            Assert.IsTrue(dirtyFlags.Contains(1));
        }

        [Test]
        public void ClearAll_RemovesAllDirty()
        {
            dirtyFlags.Add(1);
            dirtyFlags.Add(2);
            dirtyFlags.Add(3);
            dirtyFlags.Clear();
            Assert.IsFalse(dirtyFlags.Contains(1));
            Assert.IsFalse(dirtyFlags.Contains(2));
            Assert.IsFalse(dirtyFlags.Contains(3));
        }
    }
}
