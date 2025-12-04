namespace Module2Review;

public class Students
{
    //Create a property called Name of type string
    //Create a property called ID of type int
    
    public string Name { get; set; }
    public int ID { get; set; }
    
    //Create a property called Grades of type List
    
    public List<double> Grades { get; set; } = new List<double>();
    
    //Create a method called AddGrade in the Student class
    ////The method will accept one parameter.
   // It will be of type double.
   // Name the parameter grade
   // The return type will be void
   // //In the scope of the method add the grade to your Grades list
   
    public void AddGrade(double grade)
    {
        Grades.Add(grade);
    }
    
   // Create a method called AddGrade in the Student class

        //The method will accept a parameter of type double[]
       // Use the params keyword
        //Name the parameter grades
        //The return type will be void.
   // In the scope of the method add the grades to your Grades list using this code: Grades.AddRange(grades)

   public void AddGrade(params double[] grades)
   {
       Grades.AddRange(grades);
   }
    
    
  // Create a method called CalculateAverageGrade in the Student class

      // The method will accept no parameters
      // The return type will be a double.
 //  In the scope of the method, calculate a student’s grade average (use the Grades list).
  // If there are no grades in the Grades list, the method should return 0.
    
  public double CalculateAverageGrade()
  {
      if (Grades.Count == 0)
          return 0;

      double total = 0;

      foreach (double g in Grades)
      {
          total += g;
      }

      return total / Grades.Count;
  }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
}