using Asteroids.UI.Models;

namespace Asteroids.UI.ViewModels
{
    public abstract class BaseWindowViewModel<TModel> : IWindowViewModel
        where TModel : IWindowModel
    {
        protected readonly TModel Model;

        protected BaseWindowViewModel(TModel model)
        {
            Model = model;
        }

        public virtual void Open()
        {
            Model.Initialize();
        }

        public virtual void Close()
        {
            Model.Dispose();
        }
    }
}
