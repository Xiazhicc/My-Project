using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.Core.Dialogs
{
    public abstract class ConfirmDialogViewModel : BindableBase, IDialogAware
    {
        public string Title => "";
        private string _dialogTitle;
        public string DialogTitle
        {
            get => _dialogTitle;
            set => SetProperty(ref _dialogTitle, value);

        }
        public DelegateCommand ConfirmCommand { get; }
        public DelegateCommand CancelCommand { get; }
        public ConfirmDialogViewModel()
        {
            ConfirmCommand = new DelegateCommand(() => Confirm());
            CancelCommand = new DelegateCommand(() => CloseDialog());
        }
        /// <summary>
        /// 提交保存
        /// </summary>
        public abstract void Confirm();
        /// <summary>
        /// 取消
        /// </summary>
        public void CloseDialog()
        {
            var result = new DialogResult(ButtonResult.Cancel);
            OnRequestClose(result);
        }
        public event Action<IDialogResult> RequestClose;

        protected void OnRequestClose(IDialogResult result)
        {
            RequestClose?.Invoke(result);
        }

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
        }
        /// <summary>
        /// 初始化数据
        /// </summary>
        public abstract void InitData(IDialogParameters parameters);
        public void OnDialogOpened(IDialogParameters parameters)
        {
            InitData(parameters);
        }
    }
}
