namespace MarkE2ETests.Fixtures;

public static class TestData
{
    public static TaskModel Success => new("Ler um livro de TypeScript", false);
    public static TaskModel Duplicate => new("Estudar Playwright", false);
    public static TaskModel Required => new("", false);
    public static TaskModel Update => new("Pagar a fatura do cartão de crédito", false);
    public static TaskModel Delete => new("estudar Ruby", false);
}
