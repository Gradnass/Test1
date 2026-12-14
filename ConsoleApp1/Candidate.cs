namespace ConsoleApp1;

class Candidate
{

    // Имя кандидата чтобы знать чья это анкета 

    public string Name { get; set; }

    // Ответ на первый вопрос (работа с серверами и сетями)

    public string ServerExperience { get; set; }

    // Ответ на второй вопрос (опты ПО)

    public string SoftwareExperience { get; set; }

    // Ответ на третий вопрос (языки програмирования) 

    public string ProgrammingLanguages { get; set; }

    // Итоговый вывод HR бота после анализа 

    public string AnalysisSummary { get; set; }

}