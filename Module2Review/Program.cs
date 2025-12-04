// See https://aka.ms/new-console-template for more information

using Module2Review;



    
    //In the main method, create a List of type Student. Name it students
        
    List<Students> students = new List<Students>();
    
    //In the main method, create 4 instances (also called objects) of type Student.

    Students student1 = new Students();
    student1.Name = "John";
    student1.ID = 1;
    students.Add(student1);
    //Populate the list with your instances.
    Students student2 = new Students();
    student2.Name = "Mary";
    student2.ID = 2;
    students.Add(student2);
    //Populate the list with your instances.
    Students student3 = new Students();
    student3.Name = "Fill";
    student3.ID = 3;
    students.Add(student3);
    //Populate the list with your instances.
    Students student4 = new Students();
    student4.Name = "James";
    student4.ID = 4;
    students.Add(student4);
    //Populate the list with your instances.

    //Call the AddGrade() method twice for each instance (or student) you create.
    
    student1.AddGrade(94.3);
    student1.AddGrade(70.0, 58.9, 85.4);

    student2.AddGrade(88.2);
    student2.AddGrade(70.5, 80.0);

    student3.AddGrade(99.1);
    student3.AddGrade(60.0, 75.4, 82.3);

    student4.AddGrade(85.0);
    student4.AddGrade(90.2, 77.7);
    
    //Loop through your list and Display Info
    //Display the id, name, the list of grades, and average grade for each student
    
    foreach (var student in students)
    {
        Console.WriteLine($"ID: {student.ID}, Name: {student.Name}");
        Console.Write("Grades: ");
        foreach (var grade in student.Grades)
        {
            Console.Write($"{grade} ");
        }
        Console.WriteLine($"\nAverage Grade: {student.CalculateAverageGrade():F2}\n");
   
    }






















