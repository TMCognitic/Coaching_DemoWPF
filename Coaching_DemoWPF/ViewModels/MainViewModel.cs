using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coaching_DemoWPF.ViewModels
{
    public class MainViewModel
    {
        private ObservableCollection<object>? _items;

        public ObservableCollection<object> Items
        {
            get
            {
                return _items ??= new ObservableCollection<object>();
            }
        }

        public MainViewModel()
        {
            Items.Add(42);
            Items.Add("Hello World");
            Items.Add(new SimpleQuestionViewModel("Est-ce que je réponds à vos question ?"));
        }
    }
}
