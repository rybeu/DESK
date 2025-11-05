using CommunityToolkit.Mvvm.Input;
using HSLiczniki.Models;

namespace HSLiczniki.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}