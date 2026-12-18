using Xunit;
using Todo.Core;
using System.Linq;
using System.IO;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add("  task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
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
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void SaveAndLoad_Works()
        {
            var list = new TodoList();
            list.Add("Task 1");
            var item2 = list.Add("Task 2");
            item2.MarkDone();

            string filePath = "test_todo.json";
            list.Save(filePath);

            var loadedList = TodoList.Load(filePath);

            Assert.Equal(2, loadedList.Count);
            Assert.Equal("Task 1", loadedList.Items[0].Title);
            Assert.True(loadedList.Items[1].IsDone);

            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}