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
    [DataContract]
    public class Category : INotifyPropertyChanged
    {
        public Category()
        {
            _matchingItems = new ObservableCollection<MatchingItem>();
            _matchingItems.CollectionChanged += MatchingItems_CollectionChanged;
        }

        void MatchingItems_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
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

        private string _categoryName;
        private ObservableCollection<MatchingItem> _matchingItems;

        [DataMember]
        public string CategoryName
        {
            get
            {
                return _categoryName;
            }
            set
            {
                if (value != _categoryName)
                {
                    _categoryName = value;
                    OnPropertyChanged("CategoryName");
                }
            }
        }

        [DataMember]
        public ObservableCollection<MatchingItem> MatchingItems
        {
            get
            {
                return _matchingItems;
            }
            set
            {
                if (value != _matchingItems)
                {
                    _matchingItems = value;
                    OnPropertyChanged("MatchingItems");
                }
            }
        }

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
