namespace SportManager;

internal interface IViewFactory
{
    IMainView CreateMainView();
    ITableEditorView CreateTableEditorView(TableDefinition definition);
    IQueryReportsView CreateQueryReportsView();
}

internal sealed class WinFormsViewFactory : IViewFactory
{
    public IMainView CreateMainView() => new MainForm();

    public ITableEditorView CreateTableEditorView(TableDefinition definition) =>
        new TableEditorForm(definition);

    public IQueryReportsView CreateQueryReportsView() => new QueryReportsForm();
}
