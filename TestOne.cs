namespace CsvTwo
{
    public class TestOne
    {
        public void Run()
        {
            // --- 1. Load & Edit Students ---

            const string StudentsPath = "Students.csv";
            const string StudentsHeader = "Id,FirstName,LastName,Phone";
            File.Delete(StudentsPath);

            List<Student> students = CsvStore.Load(StudentsPath, CsvStore.ParseStudent);

            // 2. Seed records including IDs we will update and delete
            students.Add(new Student(1, "Arthur", "Pendelton", "(407) 555-0101"));
            students.Add(new Student(2, "Jane", "Doe", "(407) 555-0102"));
            students.Add(new Student(3, "Delete", "Me", "(407) 555-0103"));
            students.Add(new Student(4, "Susan", "Bogger", "(814) 123-3174")); 

            Student? foundStudent = students.Find(x => x.Id == 2);
            if (foundStudent is null)
            {
                Console.WriteLine("Student ID 2 not found.");
            }
            else
            {
                Console.WriteLine($"Found Student ID 2");
            }

            int StudentIndex = students.FindIndex(x => x.Id == 1);
            if (StudentIndex >= 0)
            {
                Student current = students[StudentIndex];
                students[StudentIndex] = current with 
                { 
                    LastName = "Sneedly", 
                    FirstName = "Bob" 
                };
            }

            int removedStudents = students.RemoveAll(x => x.Id == 3);
            Console.WriteLine($"Deleted {removedStudents} Student rows with ID 3.");

            CsvStore.Save(StudentsPath, StudentsHeader, students, CsvStore.FormatStudent);
            List<Student> reloaded = CsvStore.Load(StudentsPath, CsvStore.ParseStudent);
            Console.WriteLine($"Reloaded {reloaded.Count} Student(s) from {StudentsPath}:");
            foreach (Student s in reloaded)
            {
                Console.WriteLine($"[{s.Id}] {s.FirstName} {s.LastName} {s.Phone}");
            }

            // --- 2. Load & Edit Cars ---

            const string carsPath = "Cars.csv";
            const string carsHeader = "Id,Name,Color,Mileage,Price";
            File.Delete(carsPath);

            List<Car> cars = CsvStore.Load(carsPath, CsvStore.ParseCar);

            cars.Add(new Car(Id: 1, Name: "Civic", Color: "Blue", Mileage: 24500, Price: 18900.00m));
            cars.Add(new Car(Id: 2, Name: "Toyota", Color: "Red", Mileage: 4500, Price: 21700.00m));
            cars.Add(new Car(Id: 3, Name: "Dodge", Color: "Yellow", Mileage: 2700, Price: 18300.00m));

            Car? foundCar = cars.Find(x => x.Id == 3);
            if (foundCar is null)
            {
                Console.WriteLine("Car ID 3 not found.");
            }
            else
            {
                Console.WriteLine($"Found Car ID 3");
            }

            int CarIndex = cars.FindIndex(x => x.Id == 1);
            if (CarIndex >= 0)
            {
                Car current = cars[CarIndex];
                cars[CarIndex] = current with
                {
                    Color = "Green",
                    Price = 15500.00m
                };
            }

            int removedCars = cars.RemoveAll(x => x.Id == 2);
            Console.WriteLine($"Deleted {removedCars} Car with ID 2.");

            foreach (Car c in cars)
            {
                Console.WriteLine($"[{c.Id}] {c.Name} {c.Color} {c.Mileage} {c.Price}");
            }

            CsvStore.Save(carsPath, carsHeader, cars, CsvStore.FormatCar);
            Console.WriteLine($"Saved {cars.Count} Cars.");
        }
    }
}
