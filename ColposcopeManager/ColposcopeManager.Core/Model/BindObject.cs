using ColposcopeManager.Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Model
{
    public sealed class BindObject<T> : BindModelBase
    {
        private T value;

        public T Value
        {
            get
            {
                return value;
            }
            set
            {
                T oldValue = this.value;
                SetProperty(ref this.value, value, "Value");
                this.ValueChanged?.Invoke(this, new PropertyValueUpdatedEventArgs<T>(oldValue, value));
            }
        }

        public event TypedEventHandler<BindObject<T>, PropertyValueUpdatedEventArgs<T>> ValueChanged;

        public BindObject(T defaultValue = default(T))
        {
            Value = defaultValue;
        }

        public override bool ShouldCheckValueMatching()
        {
            return true;
        }

        public void Set(T value)
        {
            Value = value;
        }

        public static implicit operator BindObject<T>(T value)
        {
            return new BindObject<T>(value);
        }

        public static implicit operator T(BindObject<T> value)
        {
            return value.Value;
        }
    }
}
