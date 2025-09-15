using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl
{
    public sealed class SelectionArea : MultiSelector
    {
        #region Constructors

        public SelectionArea()
        {
            ClipToBounds = true;
            StartPosition = new Point(double.NegativeInfinity, double.NegativeInfinity);
            CurrentPosition = StartPosition;
            adorner = new TemplatedAdorner(this);
            Focusable = true;
            CanSelectMultipleItems = true;

        }


        static SelectionArea()
        {
            focusedAreas = new Dictionary<string, SelectionArea>()
            {
                { "Scope", null }
            };


        }

        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonDown(e);
            Keyboard.Focus(this);
        }
        protected override void OnLostFocus(RoutedEventArgs e)
        {
            base.OnLostFocus(e);
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            //HandleLeftMouseUp();
        }


        #endregion Constructors
        #region Public Properties

        public static readonly DependencyProperty SelectionTypeProperty = DependencyProperty.Register("SelectionType", typeof(SelectionType), typeof(SelectionArea), new PropertyMetadata(SelectionType.Lasso));

        public SelectionType SelectionType
        {
            get => (SelectionType)GetValue(SelectionTypeProperty);
            set => SetValue(SelectionTypeProperty, value);
        }

        public static readonly DependencyProperty UseScopedSelectionProperty = DependencyProperty.Register("UseScopedSelection", typeof(bool), typeof(SelectionArea));

        public bool UseScopedSelection
        {
            get => (bool)GetValue(UseScopedSelectionProperty);
            set => SetValue(UseScopedSelectionProperty, value);
        }

        public static readonly DependencyProperty ScopeProperty = DependencyProperty.Register("Scope", typeof(string), typeof(SelectionArea), new PropertyMetadata("Scope", OnScopeChanged));

        public string Scope
        {
            get => (string)GetValue(ScopeProperty);
            set => SetValue(ScopeProperty, value);
        }

        private static void OnScopeChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            string scope = (string)e.NewValue;

            if (!focusedAreas.ContainsKey(scope))
            {
                focusedAreas.Add(scope, null);
            }
        }

        public static readonly DependencyProperty LassoTemplateProperty = DependencyProperty.Register("LassoTemplate", typeof(ControlTemplate), typeof(SelectionArea), new PropertyMetadata(OnLassoTemplateChanged));

        public ControlTemplate LassoTemplate
        {
            get => GetValue(LassoTemplateProperty) as ControlTemplate;
            set => SetValue(LassoTemplateProperty, value);
        }

        private static void OnLassoTemplateChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            (target as SelectionArea).adorner.Refresh(e.NewValue as ControlTemplate);
        }

        public static DependencyProperty LassoGeometryProperty = DependencyProperty.Register("LassoGeometry", typeof(Geometry), typeof(SelectionArea), new PropertyMetadata(OnLassoGeometryChanged));

        public Geometry LassoGeometry
        {
            get => GetValue(LassoGeometryProperty) as Geometry;
            set => SetValue(LassoGeometryProperty, value);
        }

        private static void OnLassoGeometryChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            SelectionArea area = target as SelectionArea;

            if (area.LassoArrangeType == LassoArrangeType.LassoBounds && e.NewValue is Geometry geometry)
            {
                area.adorner.Refresh(geometry.Bounds, null);
            }
        }

        public static readonly DependencyProperty LassoArrangeTypeProperty = DependencyProperty.Register("LassoArrangeType", typeof(LassoArrangeType), typeof(SelectionArea), new PropertyMetadata(OnLassoArrangeTypeChanged));

        public LassoArrangeType LassoArrangeType
        {
            get => (LassoArrangeType)GetValue(LassoArrangeTypeProperty);
            set => SetValue(LassoArrangeTypeProperty, value);
        }

        private static void OnLassoArrangeTypeChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            SelectionArea area = target as SelectionArea;
            Geometry geometry = null;
            Transform transform = null;

            switch ((LassoArrangeType)e.NewValue)
            {
                case LassoArrangeType.LassoBounds:
                    geometry = area.LassoGeometry;
                    break;
                case LassoArrangeType.ClipBounds:
                    geometry = area.clipGeometry;

                    if (geometry != null)
                    {
                        transform = (Transform)geometry.Transform.Inverse;
                    }
                    break;
                default:
                    break;
            }

            if (geometry != null)
            {
                area.adorner.Refresh(geometry.Bounds, transform);
            }
        }

        public static readonly DependencyProperty StartPositionProperty = DependencyProperty.Register("StartPosition", typeof(Point), typeof(SelectionArea));

        public Point StartPosition
        {
            get => (Point)GetValue(StartPositionProperty);
            private set => SetValue(StartPositionProperty, value);
        }

        public static readonly DependencyProperty CurrentPositionProperty = DependencyProperty.Register("CurrentPosition", typeof(Point), typeof(SelectionArea));

        public Point CurrentPosition
        {
            get => (Point)GetValue(CurrentPositionProperty);
            private set => SetValue(CurrentPositionProperty, value);
        }

        #endregion Public Properties

        #region Internal Methods

        internal void NotifyItemClicked(SelectionAreaItem item, bool handleFocus = true)
        {
            clickedItem = null;

            switch (SelectionType)
            {
                case SelectionType.Single:
                    if (!item.IsSelected)
                    {
                        ClearTargetArea();
                        Select(item);
                    }
                    else if (IsControlKeyPressed)
                    {
                        Unselect(item);
                    }
                    break;
                case SelectionType.Multiple:
                    if (UseScopedSelection && FocusedArea != this)
                    {
                        ClearTargetArea();
                    }
                    ToggleSelect(item);
                    break;
                case SelectionType.Extended:
                case SelectionType.Lasso:
                    if (!CanPerformSelection)
                    {
                        return;
                    }

                    if (IsControlKeyPressed)
                    {
                        ToggleSelect(item);
                    }
                    else if (!item.IsSelected)
                    {
                        ClearTargetArea();
                        Select(item);
                    }
                    else
                    {
                        clickedItem = item;
                    }
                    break;
                default:
                    break;
            }

            FocusedArea = this;
            if (handleFocus)
            {
                Mouse.Capture(this);
            }
            Keyboard.Focus(this);
        }

        #endregion Internal Methods

        #region Protected Methods

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            adornerLayer = AdornerLayer.GetAdornerLayer(this);

            if (adornerLayer == null)
            {
                throw new Exception("Could not get an AdornerLayer object. Initialization cannot continue.");
            }
        }

        protected override DependencyObject GetContainerForItemOverride()
        {
            return new SelectionAreaItem();
        }

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is SelectionAreaItem;
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            switch (SelectionType)
            {
                case SelectionType.Single:
                    ClearTargetArea();
                    break;
                case SelectionType.Multiple:
                case SelectionType.Extended:
                    break;
                case SelectionType.Lasso:
                    if (!CanPerformSelection)
                    {
                        return;
                    }

                    if (!IsControlKeyPressed)
                    {
                        ClearTargetArea();
                    }

                    StartPosition = Mouse.GetPosition(this);
                    CurrentPosition = StartPosition;

                    clickedItem = null;
                    FocusedArea = this;

                    adornerLayer.Clip = clipGeometry;
                    adornerLayer.Add(adorner);

                    isMouseDown = true;
                    e.Handled = true;

                    Mouse.Capture(this);
                    break;
                default:
                    break;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!isMouseDown)
            {
                return;
            }

            CurrentPosition = Mouse.GetPosition(this);
            e.Handled = true;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            HandleLeftMouseUp();
        }

        private void HandleLeftMouseUp()
        {
            Mouse.Capture(null);

            if (clickedItem != null)
            {
                UnselectAllExceptThisItem(clickedItem);
            }

            if (!isMouseDown)
            {
                return;
            }

            SelectionAreaItem item = null;

            if (LassoGeometry != null)
            {
                var capturedItems = new List<SelectionAreaItem>();

                VisualTreeHelper.HitTest(this,
                    a =>
                    {
                        item = a as SelectionAreaItem;

                        if (item != null && item.ParentSelectionArea == this)
                        {
                            return HitTestFilterBehavior.ContinueSkipChildren;
                        }

                        return HitTestFilterBehavior.ContinueSkipSelf;
                    },
                    a =>
                    {
                        switch (((GeometryHitTestResult)a).IntersectionDetail)
                        {
                            case IntersectionDetail.FullyInside:
                            case IntersectionDetail.Intersects:
                                capturedItems.Add(a.VisualHit as SelectionAreaItem);
                                break;
                        }

                        return HitTestResultBehavior.Continue;
                    },
                    new GeometryHitTestParameters(LassoGeometry));

                Select(capturedItems);
            }

            if (SelectedItems.Count == 0)
            {
                item = ContainerFromElement(null, this) as SelectionAreaItem;

                if (item != null)
                {
                    SelectionArea area = item.ParentSelectionArea;

                    area?.NotifyItemClicked(item);
                }
            }

            StartPosition = new Point(double.NegativeInfinity, double.NegativeInfinity);
            CurrentPosition = StartPosition;

            isMouseDown = false;
            adornerLayer.Remove(adorner);
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            clipGeometry = new RectangleGeometry(VisualTreeHelper.GetDescendantBounds(this))
            {
                Transform = (Transform)TransformToVisual(adornerLayer)
            };
            clipGeometry.Freeze();

            if (LassoArrangeType == LassoArrangeType.ClipBounds)
            {
                adorner.Refresh(clipGeometry.Bounds, (Transform)clipGeometry.Transform.Inverse);
            }
        }

        #endregion Protected Methods

        #region Private Properties

        private bool IsControlKeyPressed => (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

        private SelectionArea FocusedArea
        {
            get => focusedAreas[Scope];
            set => focusedAreas[Scope] = value;
        }

        private bool CanPerformSelection =>
            !UseScopedSelection
            || !IsControlKeyPressed
            || FocusedArea == null
            || FocusedArea == this
            || FocusedArea.SelectedItems.Count == 0;

        #endregion Private Properties

        #region Private Methods

        private void Select(SelectionAreaItem item)
        {
            if (!IsUpdatingSelectedItems)
            {
                BeginUpdateSelectedItems();
                SelectedItems.Add(ItemContainerGenerator.ItemFromContainer(item));
                EndUpdateSelectedItems();
            }
        }

        private void Select(List<SelectionAreaItem> items)
        {
            if (!IsUpdatingSelectedItems)
            {
                BeginUpdateSelectedItems();
                items.ForEach(a => SelectedItems.Add(ItemContainerGenerator.ItemFromContainer(a)));
                EndUpdateSelectedItems();
            }
        }

        private void Unselect(SelectionAreaItem item)
        {
            if (!IsUpdatingSelectedItems)
            {
                BeginUpdateSelectedItems();
                SelectedItems.Remove(ItemContainerGenerator.ItemFromContainer(item));
                EndUpdateSelectedItems();
            }
        }

        private void ToggleSelect(SelectionAreaItem item)
        {
            if (item.IsSelected)
            {
                Unselect(item);
            }
            else
            {
                Select(item);
            }
        }

        private void UnselectAllExceptThisItem(SelectionAreaItem item)
        {
            if (!IsUpdatingSelectedItems)
            {
                BeginUpdateSelectedItems();
                SelectedItems.Cast<object>().Where(a => item != ItemContainerGenerator.ContainerFromItem(a)).ToList().ForEach(a => SelectedItems.Remove(a));
                EndUpdateSelectedItems();
            }
        }

        internal void ClearTargetArea()
        {
            SelectionArea area = UseScopedSelection ? FocusedArea : this;

            area?.UnselectAll();
        }

        #endregion Private Methods

        #region Private Fields

        private bool isMouseDown;
        private AdornerLayer adornerLayer;
        private TemplatedAdorner adorner;
        private RectangleGeometry clipGeometry;
        private static SelectionAreaItem clickedItem;
        private static Dictionary<string, SelectionArea> focusedAreas;

        #endregion Private Fields
    }


    public class TemplatedAdorner : Adorner
    {
        #region Constructors

        public TemplatedAdorner(UIElement adornedElement) : base(adornedElement)
        {
            lasso = new Control();

            visualChildren = new VisualCollection(this)
            {
                lasso,
            };

            IsHitTestVisible = false;
        }

        #endregion Constructors

        #region Public Methods

        public void Refresh(Rect rect, Transform transform)
        {
            if (rect == Rect.Empty)
            {
                return;
            }

            this.rect = rect;
            lasso.RenderTransform = transform;
            InvalidateArrange();
        }

        public void Refresh(ControlTemplate template)
        {
            lasso.Template = template;
        }

        #endregion Public Methods

        #region Protected Properties

        protected override int VisualChildrenCount
        {
            get
            {
                return 1;
            }
        }

        #endregion Protected Properties

        #region Protected Methods

        protected override Visual GetVisualChild(int index)
        {
            return lasso;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            lasso.Arrange(rect);
            return base.ArrangeOverride(finalSize);
        }

        #endregion Protected Methods

        #region Private Fields

        private Rect rect;
        private Control lasso;
        private VisualCollection visualChildren;

        #endregion Private Fields
    }

    public sealed class SelectionAreaItem : ContentControl
    {
        #region Public Events

        public static readonly RoutedEvent SelectedEvent = Selector.SelectedEvent.AddOwner(typeof(SelectionAreaItem));

        public event RoutedEventHandler Selected
        {
            add => AddHandler(SelectedEvent, value);
            remove => RemoveHandler(SelectedEvent, value);
        }

        public static readonly RoutedEvent UnselectedEvent = Selector.UnselectedEvent.AddOwner(typeof(SelectionAreaItem));

        public event RoutedEventHandler Unselected
        {
            add => AddHandler(UnselectedEvent, value);
            remove => RemoveHandler(UnselectedEvent, value);
        }

        #endregion Public Events

        #region Public Properties

        public static readonly DependencyProperty IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(SelectionAreaItem), new FrameworkPropertyMetadata(false, OnIsSelectedChanged));

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        private static void OnIsSelectedChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            SelectionAreaItem item = target as SelectionAreaItem;

            if ((bool)e.NewValue)
            {
                item.RaiseEvent(new RoutedEventArgs(Selector.SelectedEvent, item));
            }
            else
            {
                item.RaiseEvent(new RoutedEventArgs(Selector.UnselectedEvent, item));
            }
        }

        #endregion Public Properties

        #region Internal Properties

        internal SelectionArea ParentSelectionArea => ItemsControl.ItemsControlFromItemContainer(this) as SelectionArea;

        #endregion Internal Properties

        #region Protected Methods

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            SelectionArea parent = ParentSelectionArea;

            parent?.NotifyItemClicked(this);

            e.Handled = true;
        }

        protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseRightButtonDown(e);
            SelectionArea parent = ParentSelectionArea;

            //为了让ContextMenu能顺利显示，不对Mouse进行焦点操作
            parent?.NotifyItemClicked(this, false);

            e.Handled = true;
        }


        protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
        {
            if (VisualTreeHelper.GetDescendantBounds(this).Contains(hitTestParameters.HitPoint))
            {
                return new PointHitTestResult(this, hitTestParameters.HitPoint);
            }

            return null;
        }

        protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
        {
            var geometry = new RectangleGeometry(VisualTreeHelper.GetDescendantBounds(this));
            return new GeometryHitTestResult(this, geometry.FillContainsWithDetail(hitTestParameters.HitGeometry));
        }

        #endregion Protected Methods
    }

    public enum SelectionType
    {
        Single,
        Multiple,
        Extended,
        Lasso
    }

    public enum LassoArrangeType
    {
        LassoBounds,
        ClipBounds
    }

    public sealed class RectangleGeometryConverter : MarkupExtension, IMultiValueConverter
    {
        public override object ProvideValue(System.IServiceProvider serviceProvider)
        {
            return this;
        }

        #region IMultiValueConverter Members

        public object Convert(object[] values, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return new RectangleGeometry(new Rect((Point)values[0], (Point)values[1]));
        }

        public object[] ConvertBack(object value, System.Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new System.NotImplementedException();
        }

        #endregion
    }

}
