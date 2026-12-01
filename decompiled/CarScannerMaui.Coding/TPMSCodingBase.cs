namespace CarScannerMaui.Coding;

internal abstract class TPMSCodingBase : CustomizableCodingTemplate
{
	private string _ID1 = "";

	private string _ID2 = "";

	private string _ID3 = "";

	private string _ID4 = "";

	private string _ID5 = "";

	private bool _ID1Visible = true;

	private bool _ID2Visible = true;

	private bool _ID3Visible = true;

	private bool _ID4Visible = true;

	private bool _ID5Visible = true;

	public override CodingGroup Group { get; set; } = CodingGroup.TPMS;

	public override AdaptationValueTypes ValueType { get; set; } = AdaptationValueTypes.TPMS;

	public string ID1
	{
		get
		{
			return _ID1;
		}
		set
		{
			_ID1 = value;
			OnPropertyChanged("ID1");
		}
	}

	public string ID2
	{
		get
		{
			return _ID2;
		}
		set
		{
			_ID2 = value;
			OnPropertyChanged("ID2");
		}
	}

	public string ID3
	{
		get
		{
			return _ID3;
		}
		set
		{
			_ID3 = value;
			OnPropertyChanged("ID3");
		}
	}

	public string ID4
	{
		get
		{
			return _ID4;
		}
		set
		{
			_ID4 = value;
			OnPropertyChanged("ID4");
		}
	}

	public string ID5
	{
		get
		{
			return _ID5;
		}
		set
		{
			_ID5 = value;
			OnPropertyChanged("ID5");
		}
	}

	public virtual string ID1Title { get; set; }

	public virtual string ID2Title { get; set; }

	public virtual string ID3Title { get; set; }

	public virtual string ID4Title { get; set; }

	public virtual string ID5Title { get; set; }

	public virtual bool ID1Visible
	{
		get
		{
			return _ID1Visible;
		}
		set
		{
			if (_ID1Visible != value)
			{
				_ID1Visible = value;
				OnPropertyChanged("ID1Visible");
			}
		}
	}

	public virtual bool ID2Visible
	{
		get
		{
			return _ID2Visible;
		}
		set
		{
			if (_ID2Visible != value)
			{
				_ID2Visible = value;
				OnPropertyChanged("ID2Visible");
			}
		}
	}

	public virtual bool ID3Visible
	{
		get
		{
			return _ID3Visible;
		}
		set
		{
			if (_ID3Visible != value)
			{
				_ID3Visible = value;
				OnPropertyChanged("ID3Visible");
			}
		}
	}

	public virtual bool ID4Visible
	{
		get
		{
			return _ID4Visible;
		}
		set
		{
			if (_ID4Visible != value)
			{
				_ID4Visible = value;
				OnPropertyChanged("ID4Visible");
			}
		}
	}

	public virtual bool ID5Visible
	{
		get
		{
			return _ID5Visible;
		}
		set
		{
			if (_ID5Visible != value)
			{
				_ID5Visible = value;
				OnPropertyChanged("ID5Visible");
			}
		}
	}
}
