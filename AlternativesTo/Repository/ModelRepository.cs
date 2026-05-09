using AlternativesTo.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Streams;

namespace AlternativesTo.Repository
{
    public class ModelRepository
    {
        private const string RecentSearchFileName = "RecentSearches.xml";
        private const string RecentSearchNewFileName = "RecentSearches.Creating.xml";
        public static ObservableCollection<MatchingItem> RecentSearchItems = new ObservableCollection<MatchingItem>();
        private static Task _saveTask;

        public ModelRepository()
        { }

        // using the thread pool to perform the save operation
        // to avoid running this on the UI thread
        private static Task SaveRecentSearches(IEnumerable<MatchingItem> recentSearchItems)
        {
            return Task.Factory.StartNew(() => SaveRecentSearchesAsync(recentSearchItems).Wait());
        }

        async static public Task SaveRecentSearchesAsync(IEnumerable<MatchingItem> recentSearchItems)
        {
            try
            {
                StorageFile file = await ApplicationData.Current.LocalFolder.CreateFileAsync(RecentSearchNewFileName, CreationCollisionOption.ReplaceExisting);
                using (IRandomAccessStream raStream = await file.OpenAsync(FileAccessMode.ReadWrite))
                {
                    using (IOutputStream outStream = raStream.GetOutputStreamAt(0))
                    {
                        DataContractSerializer serializer = new DataContractSerializer(typeof(IEnumerable<MatchingItem>));
                        serializer.WriteObject(outStream.AsStreamForWrite(), recentSearchItems);
                        await outStream.FlushAsync();
                    }
                }

                await file.RenameAsync(RecentSearchFileName, NameCollisionOption.ReplaceExisting);
                file = null;
            }
            catch (Exception)
            { }
        }

        public static Task InsertNewOrUpdatePositionAsync(MatchingItem recentSearchItem)
        {
            MatchingItem matchingItem = RecentSearchItems.FirstOrDefault(item => item.Title.ToLower() == recentSearchItem.Title.ToLower());

            if (matchingItem != null)
            {
                RecentSearchItems.Remove(matchingItem);
            }

            RecentSearchItems.Insert(0, recentSearchItem);

            // save only the top 10 searches
            var copy = RecentSearchItems.Take(10);
            // add the save to a task queue
            return AddItemToSaveQueueAsync(() => SaveRecentSearches(copy));
        }

        private static Task AddItemToSaveQueueAsync(Func<Task> workItemAsync)
        {
            // check if the previous task is complete
            if (_saveTask == null || _saveTask.IsCompleted)
            {
                // if yes, then start the save immediately
                _saveTask = workItemAsync();
            }
            else
            {
                // if not, wait for the current task the complete
                // before starting the next one
                _saveTask = Chain(_saveTask, workItemAsync);
            }
            return _saveTask;
        }

        private static async Task Chain(Task current, Func<Task> workItemAsync)
        {
            // make sure the save operations don't overlap
            await current;
            await workItemAsync();
        }

        public static async Task CompleteAllOutstandingSaveWorkAsync()
        {
            if (_saveTask != null && !_saveTask.IsCompleted)
            {
                await _saveTask;
            }
        }

        public static async Task LoadRecentSearchCategoryModelAsyc()
        {
            var ioTask = Task.Factory.StartNew(() => LoadModelAsyncIoAsync().Result);
            IEnumerable<MatchingItem> storedRecentSearchItems = await ioTask;

            foreach (MatchingItem item in storedRecentSearchItems)
            {
                RecentSearchItems.Add(item);
            }
        }

        private static async Task<IEnumerable<MatchingItem>> LoadModelAsyncIoAsync()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;

            StorageFile file;
            try
            {
                file = await localFolder.GetFileAsync(RecentSearchFileName);
            }
            catch (FileNotFoundException)
            {
                return Enumerable.Empty<MatchingItem>();
            }

            IInputStream inStream = await file.OpenReadAsync();
            DataContractSerializer serializer = new DataContractSerializer(typeof(MatchingItem[]));
            using (Stream clrStream = inStream.AsStreamForRead())
            {
                return (MatchingItem[])serializer.ReadObject(clrStream);
            }
        }
    }
}
