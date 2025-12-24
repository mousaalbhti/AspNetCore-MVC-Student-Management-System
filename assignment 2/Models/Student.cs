namespace assignment_2.Models
{
    public class Student
    {
        public int IdNo { get; set; }
        public string Fname { get; set; }
        public int FexamMark { get; set; }
        public int ScexamMark { get; set; }
        public int FnexamMark { get; set; }
        public int Total => FexamMark + ScexamMark + FnexamMark;
        public string Grade => CalculateGrade();

        private string CalculateGrade()
        {
            if (Total >= 90)
                return "A";
            if (Total >= 80)
                return "B";
            if (Total >= 70)
                return "C";
            if (Total >= 60)
                return "D";
            return "F";
        }
    }
}