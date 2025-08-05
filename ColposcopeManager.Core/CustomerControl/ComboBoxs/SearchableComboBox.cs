using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ColposcopeManager.Core.CustomerControl
{
    public class SearchableComboBox : ComboBox
    {
        public IEnumerable originalItems;
        static SearchableComboBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SearchableComboBox),
                new FrameworkPropertyMetadata(typeof(SearchableComboBox)));
        }

        public SearchableComboBox()
        {
            IsTextSearchEnabled = false;
            StaysOpenOnEdit = true;
            // 添加文本变化事件处理
            AddHandler(TextBoxBase.TextChangedEvent, new TextChangedEventHandler(OnTextChanged), true);
        }
        public static readonly DependencyProperty TitleMarginProperty =
        DependencyProperty.RegisterAttached("TitleMargin", typeof(Thickness), typeof(SearchableComboBox), new UIPropertyMetadata((Thickness)new Thickness(0, 0, 0, 0)));

        public Thickness TitleMargin
        {
            get { return (Thickness)GetValue(TitleMarginProperty); }
            set { SetValue(TitleMarginProperty, value); }
        }
        //宽度
        public static readonly DependencyProperty ComboBoxWidthProperty =
        DependencyProperty.RegisterAttached("ComboBoxWidth", typeof(double), typeof(SearchableComboBox));
        public double ComboBoxWidth
        {
            get { return (double)GetValue(ComboBoxWidthProperty); }
            set { SetValue(ComboBoxWidthProperty, value); }
        }
        //public static readonly DependencyProperty ComboBoxHeightProperty =
        //DependencyProperty.RegisterAttached("ComboBoxHeight", typeof(double), typeof(SearchableComboBox));
        //public double ComboBoxHeight
        //{
        //    get { return (double)GetValue(ComboBoxHeightProperty); }
        //    set { SetValue(ComboBoxHeightProperty, value); }
        //}
        protected override void OnDropDownClosed(EventArgs e)
        {
            // 恢复原始数据源
            if (originalItems != null)
            {
                ItemsSource = originalItems;
            }
            base.OnDropDownClosed(e);
        }
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsEditable && e.OriginalSource is TextBox textBox && textBox.Name == "PART_EditableTextBox")
            {
                FilterItems(textBox.Text);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Return)
            {
                IsDropDownOpen = false;
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        private void FilterItems(string searchText)
        {
            if (ItemsSource == null) return;
            // 临时保存原始数据源
            if (originalItems == null)
            {
                originalItems = ItemsSource;
            }
            string propertyName = DisplayMemberPath;
            List<object> filteredItems;
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                // 如果没有设置DisplayMemberPath，默认使用ToString()
                filteredItems = originalItems.Cast<object>().Where(item => item.ToString().ToLower().Contains(searchText.ToLower())).ToList();
            }
            else
            {
                filteredItems = originalItems.Cast<object>().Where(item =>
                {
                    var prop = item.GetType().GetProperty(propertyName);
                    var value = prop?.GetValue(item)?.ToString() ?? "";
                    return value.ToLower().Contains(searchText.ToLower());
                }).ToList();
            }
            ItemsSource = filteredItems;
            IsDropDownOpen = true;
            // 如果原选中项仍在过滤后的列表中，保持选中状态
            if (SelectedItem != null && !filteredItems.Contains(SelectedItem))
            {
                SelectedIndex = -1; // 否则清除选中
            }
            // 保持光标在文本末尾
            if (Template.FindName("PART_EditableTextBox", this) is TextBox textBox)
            {
                textBox.CaretIndex = searchText.Length;
            }
        }
    }
}
