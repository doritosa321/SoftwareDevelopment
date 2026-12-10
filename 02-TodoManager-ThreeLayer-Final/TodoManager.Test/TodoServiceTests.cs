using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager_ThreeLayer_Final;
using NUnit.Framework;

namespace TodoManager_ThreeLayer_Final
{
    internal class TodoServiceTests
    {
        private string filePath;
        private TodoService service;

        [SetUp]
        public void SetUp()
        {
            filePath = "test-todos.json";

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileStorage fileStorage = new FileStorage(filePath);
            service = new TodoService(fileStorage);
        }

        [Test]
        public void Add_WhenDataValid_AddTodos()
        {
            service.Add("Първа задача", "математика", DateTime.Today.AddDays(1));
            service.Add("Втора задача", "математика", DateTime.Today.AddDays(1));

            var todos = service.GetAll();
            Assert.That(todos.Count,Is.EqualTo(1));
            Assert.That(todos[0].Title, Is.EqualTo("Втора задача"));
            Assert.That(todos[0].Id,Is.EqualTo(1));
        }

    }
}