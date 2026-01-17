using System;
using System.Collections.Generic;

namespace AspCoreWebAPICRUD.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public string StudentGender { get; set; } = null!;

    public int StudentAge { get; set; }

    public int StudentStansard { get; set; }
}
