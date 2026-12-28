using System.ComponentModel;
using Microsoft.AspNetCore.Components;

namespace WildPoker.Web.Pages;

// Redraws the page whenever its view model changes.
public abstract class ViewModelPage<T> : ComponentBase, IDisposable where T : INotifyPropertyChanged
{
    [Inject]
    public T Vm { get; set; } = default!;

    protected override void OnInitialized() => Vm.PropertyChanged += OnViewModelChanged;

    protected virtual void OnViewModelChanged(object? sender, PropertyChangedEventArgs e) => StateHasChanged();

    public virtual void Dispose()
    {
        Vm.PropertyChanged -= OnViewModelChanged;
        GC.SuppressFinalize(this);
    }
}
