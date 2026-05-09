using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.ViewModel
{
    public class RootModel : INotifyPropertyChanged
    {
        private ObservableCollection<Category> _categories;

        public RootModel()
        {
            _categories = new ObservableCollection<Category>();
            _categories.CollectionChanged += Categories_CollectionChanged;
        }

        void Categories_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems)
                {
                    (item as INotifyPropertyChanged).PropertyChanged -= new PropertyChangedEventHandler(item_PropertyChanged);
                }
            }

            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    (item as INotifyPropertyChanged).PropertyChanged += new PropertyChangedEventHandler(item_PropertyChanged);
                }
            }
        }

        void item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {

        }

        public ObservableCollection<Category> Categories
        {
            get
            {
                return _categories;
            }

            set
            {
                if (value != _categories)
                {
                    _categories = value;
                    OnPropertyChanged("Categories");
                }

            }
        }

        public AltContext AltContext { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
