using NUnit.Framework;
using System.Text.Json;
using TodoManager_ThreeLayer_Final;

namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoManagerTest
    {

        private TodoItem todo;
        [SetUp]
        public void SetUp()
        {
            todo = new TodoItem(1,
                "Учебна задача", "",
                DateTime.Today);
        }
        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(1, false, false)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, true)]
        public void Deserialize_WithDifferentDueDates_PreservesCompletionStatus(
            int dayFromToday,
            bool savedStatus,
            bool expectedStatus
            )
        {
            //Arrange
            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "Учебна задача",
                Description = "Подготовка за контролно",
                DueDate = dueDate,
                IsCompleted = savedStatus

            });


            //Act
            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);


            //Assert
            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));



        }
        [TestCase("")]
        [TestCase(" ")]
        [TestCase(" A ")]
        [TestCase("Ab")]

        public void Title_WhenInvalid_ThrowArgumentException(string title)
        {

            TodoItem todo = new TodoItem(1, "Учебна задача", "", DateTime.Today);
            Assert.Throws<ArgumentException>(() => todo.Title = title);

        }
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(-10)]
        public void Id_WhenInvalid_ThrowArgumentOutOfRangeException(int id)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () =>
                {
                    new TodoItem(id, "Учебна задача", "", DateTime.Today);
                }
                );
        }
        public void Completed_WhenActive_MarksAsCompleted()
        {
            todo.Completed();
            Assert.That(todo.IsCompleted, Is.True);
        }
        
    }
}

