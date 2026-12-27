namespace SchoolDB_Labb3
{
    internal class Grade
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public int TeacherId { get; set; }

        public string GradeValue { get; set; }

        public DateTime GradeDate { get; set; }
    }
}