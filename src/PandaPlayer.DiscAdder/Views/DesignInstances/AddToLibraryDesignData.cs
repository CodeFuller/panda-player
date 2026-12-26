using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using PandaPlayer.DiscAdder.ViewModels.Interfaces;
using PandaPlayer.DiscAdder.ViewModels.ViewModelItems;

namespace PandaPlayer.DiscAdder.Views.DesignInstances
{
	internal sealed class AddToLibraryDesignData : IAddToLibraryViewModel
	{
		public event PropertyChangedEventHandler PropertyChanged
		{
			add { }
			remove { }
		}

		public string Name => "Add To Library";

		public bool DataIsReady => true;

		public bool CanAddContent => true;

		public bool DeleteSourceContent
		{
			get => true;
			set => throw new NotImplementedException();
		}

		public int CurrentProgress
		{
			get => 42;
			set => throw new NotImplementedException();
		}

		public int ProgressMaximum
		{
			get => 100;
			set => throw new NotImplementedException();
		}

		public string CurrentProgressPercentage => "42.0%";

		public string ProgressMessages
		{
			get => "Creating disc 'Test Disc'\nAdding song 'Test Song 1'\nAdding song 'Test Song 2'\n";
			set => throw new NotImplementedException();
		}

		public ICommand AddToLibraryCommand => null;

		public void Load(IEnumerable<SongViewItem> songs, IEnumerable<DiscImageViewItem> images)
		{
			throw new NotImplementedException();
		}
	}
}
