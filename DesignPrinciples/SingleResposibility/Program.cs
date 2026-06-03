namespace SingleResposibility
{

    class Student
    {
        public void GetStudent() { }
        public void SaveStudenttoDb() { }
        public void GetReportCard() { }

        //here in this example of a class it having multiple reasons to change for suppose the change in db may change the 2nd function etc
    }

    class SingleResponsibilityStudent
    {
        public void GetStudent() { }
    }

    class SingleResponsiblityDb()
    {
        public void SaveStudentDb() { }
    }

    class SingleResponsibilityReport()
    {
        public void GetReport() { }
    }
    //here we divided the responsibilities of the classes.
    internal class Program
    {
        static void Main(string[] args)
        {
            //each class should have only one reason to change meaning only responsibility for a class
        }
    }
}
