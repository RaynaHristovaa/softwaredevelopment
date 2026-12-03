using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace rabota_v_klass
{
    public class TodoItem
    {
        //private int id;
        //private string title;
        //private string description;
        //private DateTime dueDate;
        //private bool isCompleted;
        //public int Id { get; set; }
        //public string Title { get; set; }

        //public string Description { get; set; }
        //public DateTime DueDate { get; set; }
        //public bool IsCompleted { get; set; }

        //public TodoItem(int id, string title, string description, DateTime dueDate)
        //{
        //    if (id <= 0)
        //        throw new ArgumentOutOfRangeException(nameof(id), "Id трябва да е положително число");

        //    if (string.IsNullOrEmpty(title))
        //        throw new ArgumentNullException("Заглавието е задължително");

        //    Id = id;
        //    Title = title;
        //    Description = description;
        //    DueDate = dueDate;
        //    IsCompleted = false;





        private string title;
        private DateTime dueDate;
        private bool isCompleted;

        public int Id { get; private set; }
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Заглавието е задължително");

                title = value;
            }
        }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
       
        public bool IsCompleted
        {
            get
            {
                return isCompleted;
            }
            private set
            {
                isCompleted = value;
            }
        }
        [JsonConstructor]

        public TodoItem(int id,string tittle,string description,DateTime dueDate,bool isCompleted)

        {
            if (id <=0 )
                throw new ArgumentException(nameof(id),"Id трябва да е положително число");
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = false;
        }
        public TodoItem(int id, string title, string description, DateTime dueDate)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Id трябва да е положително число");
            if (dueDate.Date < DateTime.Today)
                throw new ArgumentException("Крайната дата не трябва да е в миналото");
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = false;

        }

        public void Completed()
        {
            if (IsCompleted)
                throw new InvalidOperationException(
                    "Задачата вече е завършена.");

            isCompleted = true;
        }

        public override string ToString()
        {
            var status = IsCompleted ? "Завършена" : "Незавършена";

            return $"{Id}. {Title} | {Description} | {DueDate:d} | {status}";
        }





    }
    }
