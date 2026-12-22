// ГОТОВЫЙ КЛАСС: посещаемость одного студента. Этот файл НЕ МЕНЯТЬ.
// Marks — отметки по парам подряд: '+' был, 'н' пропуск, 'у' уважительная причина (болел, справка).

public class Attendance
{
    public string Name { get; }
    public string Marks { get; }

    public Attendance(string name, string marks)
    {
        Name = name;
        Marks = marks;
    }
}
