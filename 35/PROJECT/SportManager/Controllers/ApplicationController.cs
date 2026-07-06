namespace SportManager;

internal sealed class ApplicationController : IApplicationNavigator
{
    private readonly ISportRepository _repository;
    private readonly IReportExporter _reportExporter;
    private readonly IApplicationService _applicationService;
    private readonly IViewFactory _viewFactory;

    public ApplicationController(
        ISportRepository repository,
        IReportExporter reportExporter,
        IApplicationService applicationService,
        IViewFactory viewFactory)
    {
        _repository = repository;
        _reportExporter = reportExporter;
        _applicationService = applicationService;
        _viewFactory = viewFactory;
    }

    public void RunMain()
    {
        using var view = _viewFactory.CreateMainView();
        _ = new MainController(view, _repository, _applicationService, this);
        view.Run();
    }

    public void OpenTable(TableDefinition definition)
    {
        using var view = _viewFactory.CreateTableEditorView(definition);
        _ = new TableEditorController(view, _repository, definition);
        view.ShowModal();
    }

    public void OpenReports()
    {
        using var view = _viewFactory.CreateQueryReportsView();
        _ = new QueryReportsController(view, _repository, _reportExporter, _applicationService);
        view.ShowModal();
    }

    public void RunTablePreview(TableDefinition definition)
    {
        using var view = _viewFactory.CreateTableEditorView(definition);
        _ = new TableEditorController(view, _repository, definition);
        view.Run();
    }

    public void RunReportsPreview()
    {
        using var view = _viewFactory.CreateQueryReportsView();
        _ = new QueryReportsController(view, _repository, _reportExporter, _applicationService, true);
        view.Run();
    }
}
