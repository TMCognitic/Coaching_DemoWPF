using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coaching_DemoWPF.ViewModels
{
    public class SimpleQuestionViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string? _answer;

        public string Text { get; }

        public SimpleQuestionViewModel(string text)
        {
            Text = text;
        }

        public string? Answer
        {
            get
            {
                return _answer;
            }

            set
            {
                if(EqualityComparer<string>.Default.Equals(_answer, value))
                    return;

                _answer = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Answer"));
            }
        }

    }
}
