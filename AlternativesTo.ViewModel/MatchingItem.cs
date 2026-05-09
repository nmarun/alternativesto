using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.ViewModel
{
    [DataContract]
    [KnownType(typeof(CustomSearch))]
    public class MatchingItem : INotifyPropertyChanged
    {
        private string _title;
        private string _imagePath;
        private string _smallImagePath;

        [DataMember]
        public string Title
        {
            get { return _title; }
            set
            {
                if (value != _title)
                {
                    _title = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        [DataMember]
        public string ImagePath
        {
            get
            {
                return _imagePath;
            }
            set
            {
                if (value != _imagePath)
                {
                    _imagePath = value;
                    OnPropertyChanged("ImagePath");
                }
            }
        }

        [DataMember]
        public string SmallImagePath
        {
            get
            {
                return _smallImagePath;
            }
            set
            {
                if (value != _smallImagePath)
                {
                    _smallImagePath = value;
                    OnPropertyChanged("SmallImagePath");
                }
            }
        }

        // needed for AdvertLink class
        public MatchingItem()
        {

        }

        public MatchingItem(string title, string imagePath, string smallImagePath)
        {
            Title = title;
            ImagePath = imagePath;
            SmallImagePath = smallImagePath;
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

    public class QuickLink : MatchingItem
    {
        public QuickLink(string title, string imagePath, string smallImagePath)
            : base(title, imagePath, smallImagePath)
        { }
    }

    public class AdvertLink : MatchingItem
    {
    }

    [DataContract]
    public class CustomSearch : MatchingItem
    {
        public CustomSearch(string title, string imagePath, string smallImagePath, AlternateSoftwareRequest alternateSoftwareRequest)
            : base(title, imagePath, smallImagePath)
        {
            AlternateSoftwareRequest = alternateSoftwareRequest;
        }

        [DataMember]
        public AlternateSoftwareRequest AlternateSoftwareRequest { get; set; }
    }
}
