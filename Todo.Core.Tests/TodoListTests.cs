using System;
using System.Linq;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_TrimsTitle_AndIncreasesCount()
        {
            var list = new TodoList();

            var item = list.Add(" task ");

            Assert.Equal(1, list.Count);
            Assert.Equal("task", item.Title);
            Assert.Same(item, list.Items.Single());
        }

        [Fact]
        public void Add_EmptyTitle_Throws()
        {
            var list = new TodoList();

            Assert.Throws<ArgumentException>(() => list.Add("   "));
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");

            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Remove_UnknownId_ReturnsFalse()
        {
            var list = new TodoList();

            Assert.False(list.Remove(Guid.NewGuid()));
        }

        [Fact]
        public void Find_ReturnsMatches_CaseInsensitive()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");

            var found = list.Find("buy").ToList();

            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void MarkDone_And_MarkUndone_Work()
        {
            var item = new TodoItem("x");

            Assert.False(item.IsDone);
            item.MarkDone();
            Assert.True(item.IsDone);
            item.MarkUndone();
            Assert.False(item.IsDone);
        }

        [Fact]
        public void Rename_TrimsTitle()
        {
            var item = new TodoItem("old");

            item.Rename(" new ");

            Assert.Equal("new", item.Title);
        }

        [Fact]
        public void Rename_Empty_Throws()
        {
            var item = new TodoItem("old");

            Assert.Throws<ArgumentException>(() => item.Rename(" "));
        }
    }
}