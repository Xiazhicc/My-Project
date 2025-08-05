using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools
{
    public class ToolBoxItem : BindableBase
    {

        public string Text { get; set; }
        public string FontText { get; set; }

        public string ToolTip { get; set; }

        public Type Type { get; set; }
        public string Icon { get; set; }
        private bool _IsSelected;
        public bool IsSelected
        {
            get => _IsSelected;
            set => SetProperty(ref _IsSelected, value);
        }

        public ToolBoxItem(string text, string icon, Type type)
        {
            Text = text;
            Icon = icon;
            Type = type;
        }
        public ToolBoxItem(string text, string icon, string fontText, Type type)
        {
            Text = text;
            Icon = icon;
            FontText = fontText;
            Type = type;
        }
    }
}
