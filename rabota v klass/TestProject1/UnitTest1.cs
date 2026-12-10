using Microsoft.VisualBasic;
using System.Text.Json;
using rabota_v_klass;

namespace TestProject1
{
    [TestFixture]
    public class Tests
    {
        private TodoItem todo;
        [SetUp]
        public void Setup()
        {
            todo = new TodoItem(1, "Учебна задача", "", DateTime.Today);
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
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

            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);
            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
            Title = "Учебна задача",
            Description = "Подготовка за контролно",
            DueDate = dueDate,
            IsCompleted = savedStatus

        });



            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);



            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));
        }

        
    }
}