
using System.Globalization;
using System.Text;

namespace CsvTwo
{
    public class CsvStore
    {
        /// <summary>Parses a student row.</summary>
        public static Student ParseStudent(List<string> fields)
        {
            if (fields.Count != 4)
                throw new Exception($"Expected 4 fields.");

            return new Student(
                Id: int.Parse(fields[0], CultureInfo.InvariantCulture),
                FirstName: Clean(fields[1]),
                LastName: Clean(fields[2]),
                Phone: Clean(fields[3]));
        }

        public static string FormatStudent(Student student) =>
            string.Join(',',
                student.Id.ToString(CultureInfo.InvariantCulture),
                Clean(student.FirstName),
                Clean(student.LastName),
                Clean(student.Phone));

        /// <summary>Parses a car row.</summary>
        public static Car ParseCar(List<string> fields)
        {
            if (fields.Count != 5)
                throw new Exception($"Expected 5 fields.");

            return new Car(
                Id: int.Parse(fields[0], CultureInfo.InvariantCulture),
                Name: Clean(fields[1]),
                Color: Clean(fields[2]),
                Mileage: int.Parse(fields[3], CultureInfo.InvariantCulture),
                Price: decimal.Parse(fields[4], CultureInfo.InvariantCulture));
        }

        public static string FormatCar(Car car) =>
            string.Join(',',
                car.Id.ToString(CultureInfo.InvariantCulture),
                Clean(car.Name),
                Clean(car.Color),
                car.Mileage.ToString(CultureInfo.InvariantCulture),
                car.Price.ToString(CultureInfo.InvariantCulture));

        // ---  Generic Helpers ---

        /// <summary>Loads records from a CSV file, skipping blank lines.</summary>
        public static List<T> Load<T>(
            string path,
            Func<List<string>, T> parseRow) 
        {
            var result = new List<T>();
            if (!File.Exists(path))
            {
                return result;
            }

            using var reader = new StreamReader(path, Encoding.UTF8);
            string? headerLine = reader.ReadLine();
            if (headerLine is null)
            {
                return result;
            }

            string? line;
            int lineNumber = 1;
            while ((line = reader.ReadLine()) is not null)
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                List<string> fields = ParseLine(line);

                try
                {
                    T item = parseRow(fields);
                    result.Add(item);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Line {lineNumber}: {ex.Message} | Raw: {line}", ex);
                }
            }

            return result;
        }

        /// <summary>Writes rows to a temp file and replaces the target file on completion.</summary>
        public static void Save<T>(string path, string header, IEnumerable<T> rows, Func<T, string> formatRow)
        {
            string tempPath = path + ".tmp";
            var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

            using (var writer = new StreamWriter(tempPath, append: false, utf8NoBom))
            {
                writer.WriteLine(header);
                foreach (T row in rows)
                {
                    writer.WriteLine(formatRow(row));
                }
            }

            File.Move(tempPath, path, overwrite: true);
        }

        private static List<string> ParseLine(string line) => line.Split(',').ToList();

        private static bool IsBlockedChar(char c) => c is '"' or ',' or '\t' or '\r' or '\n';

        // Strips delimiters, quotes, and line/tab breaks since rows are split on plain commas.
        private static string Clean(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
                if (!IsBlockedChar(c)) sb.Append(c);

            return sb.ToString();
        }

    }
}
