


using System;
using SubSonic.Schema;
using System.Collections.Generic;
using SubSonic.DataProviders;
using System.Data;

namespace ATI.Loyalty.Doorman.Data {

    /// <summary>
    /// Table: UC_X_Doorman
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanTable(IDataProvider provider):base("UC_X_Lounge", provider){
                ClassName = "UC_X_Lounge";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Name", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("NonGamingCompPrice", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("RevenueCenter", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public new  IColumn Name{
                get{
                    return this.GetColumn("Name");
                }
            }

        /// <summary>
        /// Gets the name column.
        /// </summary>
        /// <value>
        /// The name column.
        /// </value>
        public static string NameColumn{
			      get{
        			return "Name";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the non gaming comp price.
        /// </summary>
        /// <value>
        /// The non gaming comp price.
        /// </value>
        public IColumn NonGamingCompPrice{
                get{
                    return this.GetColumn("NonGamingCompPrice");
                }
            }

        /// <summary>
        /// Gets the non gaming comp price column.
        /// </summary>
        /// <value>
        /// The non gaming comp price column.
        /// </value>
        public static string NonGamingCompPriceColumn{
			      get{
        			return "NonGamingCompPrice";
      			}
		    }

        /// <summary>
        /// Gets the revenue center.
        /// </summary>
        /// <value>
        /// The revenue center.
        /// </value>
        public IColumn RevenueCenter{
                get{
                    return this.GetColumn("RevenueCenter");
                }
            }

        /// <summary>
        /// Gets the revenue center column.
        /// </summary>
        /// <value>
        /// The revenue center column.
        /// </value>
        public static string RevenueCenterColumn{
			      get{
        			return "RevenueCenter";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_Config
    /// Primary Key: ConfigID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_ConfigTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_ConfigTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_ConfigTable(IDataProvider provider):base("UC_X_Config",provider){
                ClassName = "UC_X_Config";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ConfigID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ConfigCode", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("ConfigDescription", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 255
                });

                Columns.Add(new DatabaseColumn("ConfigValue1", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 255
                });

                Columns.Add(new DatabaseColumn("ConfigValue2", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 255
                });

                Columns.Add(new DatabaseColumn("GroupFlag", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("GroupDictionary", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 255
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("Visible", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Editable", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the configuration identifier.
        /// </summary>
        /// <value>
        /// The configuration identifier.
        /// </value>
        public IColumn ConfigID{
                get{
                    return this.GetColumn("ConfigID");
                }
            }

        /// <summary>
        /// Gets the configuration identifier column.
        /// </summary>
        /// <value>
        /// The configuration identifier column.
        /// </value>
        public static string ConfigIDColumn{
			      get{
        			return "ConfigID";
      			}
		    }

        /// <summary>
        /// Gets the configuration code.
        /// </summary>
        /// <value>
        /// The configuration code.
        /// </value>
        public IColumn ConfigCode{
                get{
                    return this.GetColumn("ConfigCode");
                }
            }

        /// <summary>
        /// Gets the configuration code column.
        /// </summary>
        /// <value>
        /// The configuration code column.
        /// </value>
        public static string ConfigCodeColumn{
			      get{
        			return "ConfigCode";
      			}
		    }

        /// <summary>
        /// Gets the configuration description.
        /// </summary>
        /// <value>
        /// The configuration description.
        /// </value>
        public IColumn ConfigDescription{
                get{
                    return this.GetColumn("ConfigDescription");
                }
            }

        /// <summary>
        /// Gets the configuration description column.
        /// </summary>
        /// <value>
        /// The configuration description column.
        /// </value>
        public static string ConfigDescriptionColumn{
			      get{
        			return "ConfigDescription";
      			}
		    }

        /// <summary>
        /// Gets the configuration value1.
        /// </summary>
        /// <value>
        /// The configuration value1.
        /// </value>
        public IColumn ConfigValue1{
                get{
                    return this.GetColumn("ConfigValue1");
                }
            }

        /// <summary>
        /// Gets the configuration value1 column.
        /// </summary>
        /// <value>
        /// The configuration value1 column.
        /// </value>
        public static string ConfigValue1Column{
			      get{
        			return "ConfigValue1";
      			}
		    }

        /// <summary>
        /// Gets the configuration value2.
        /// </summary>
        /// <value>
        /// The configuration value2.
        /// </value>
        public IColumn ConfigValue2{
                get{
                    return this.GetColumn("ConfigValue2");
                }
            }

        /// <summary>
        /// Gets the configuration value2 column.
        /// </summary>
        /// <value>
        /// The configuration value2 column.
        /// </value>
        public static string ConfigValue2Column{
			      get{
        			return "ConfigValue2";
      			}
		    }

        /// <summary>
        /// Gets the group flag.
        /// </summary>
        /// <value>
        /// The group flag.
        /// </value>
        public IColumn GroupFlag{
                get{
                    return this.GetColumn("GroupFlag");
                }
            }

        /// <summary>
        /// Gets the group flag column.
        /// </summary>
        /// <value>
        /// The group flag column.
        /// </value>
        public static string GroupFlagColumn{
			      get{
        			return "GroupFlag";
      			}
		    }

        /// <summary>
        /// Gets the group dictionary.
        /// </summary>
        /// <value>
        /// The group dictionary.
        /// </value>
        public IColumn GroupDictionary{
                get{
                    return this.GetColumn("GroupDictionary");
                }
            }

        /// <summary>
        /// Gets the group dictionary column.
        /// </summary>
        /// <value>
        /// The group dictionary column.
        /// </value>
        public static string GroupDictionaryColumn{
			      get{
        			return "GroupDictionary";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the visible.
        /// </summary>
        /// <value>
        /// The visible.
        /// </value>
        public IColumn Visible{
                get{
                    return this.GetColumn("Visible");
                }
            }

        /// <summary>
        /// Gets the visible column.
        /// </summary>
        /// <value>
        /// The visible column.
        /// </value>
        public static string VisibleColumn{
			      get{
        			return "Visible";
      			}
		    }

        /// <summary>
        /// Gets the editable.
        /// </summary>
        /// <value>
        /// The editable.
        /// </value>
        public IColumn Editable{
                get{
                    return this.GetColumn("Editable");
                }
            }

        /// <summary>
        /// Gets the editable column.
        /// </summary>
        /// <value>
        /// The editable column.
        /// </value>
        public static string EditableColumn{
			      get{
        			return "Editable";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_PL_Tier
    /// Primary Key: PlayerTierID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_PL_TierTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_PL_TierTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_PL_TierTable(IDataProvider provider):base("UC_PL_Tier",provider){
                ClassName = "UC_PL_Tier";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("PlayerTierID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("PlayerID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TierID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EarnedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ExpirationDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the player tier identifier.
        /// </summary>
        /// <value>
        /// The player tier identifier.
        /// </value>
        public IColumn PlayerTierID{
                get{
                    return this.GetColumn("PlayerTierID");
                }
            }

        /// <summary>
        /// Gets the player tier identifier column.
        /// </summary>
        /// <value>
        /// The player tier identifier column.
        /// </value>
        public static string PlayerTierIDColumn{
			      get{
        			return "PlayerTierID";
      			}
		    }

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public IColumn PlayerID{
                get{
                    return this.GetColumn("PlayerID");
                }
            }

        /// <summary>
        /// Gets the player identifier column.
        /// </summary>
        /// <value>
        /// The player identifier column.
        /// </value>
        public static string PlayerIDColumn{
			      get{
        			return "PlayerID";
      			}
		    }

        /// <summary>
        /// Gets the tier identifier.
        /// </summary>
        /// <value>
        /// The tier identifier.
        /// </value>
        public IColumn TierID{
                get{
                    return this.GetColumn("TierID");
                }
            }

        /// <summary>
        /// Gets the tier identifier column.
        /// </summary>
        /// <value>
        /// The tier identifier column.
        /// </value>
        public static string TierIDColumn{
			      get{
        			return "TierID";
      			}
		    }

        /// <summary>
        /// Gets the earned date.
        /// </summary>
        /// <value>
        /// The earned date.
        /// </value>
        public IColumn EarnedDate{
                get{
                    return this.GetColumn("EarnedDate");
                }
            }

        /// <summary>
        /// Gets the earned date column.
        /// </summary>
        /// <value>
        /// The earned date column.
        /// </value>
        public static string EarnedDateColumn{
			      get{
        			return "EarnedDate";
      			}
		    }

        /// <summary>
        /// Gets the expiration date.
        /// </summary>
        /// <value>
        /// The expiration date.
        /// </value>
        public IColumn ExpirationDate{
                get{
                    return this.GetColumn("ExpirationDate");
                }
            }

        /// <summary>
        /// Gets the expiration date column.
        /// </summary>
        /// <value>
        /// The expiration date column.
        /// </value>
        public static string ExpirationDateColumn{
			      get{
        			return "ExpirationDate";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_PL_Player
    /// Primary Key: PlayerID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_PL_PlayerTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_PL_PlayerTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_PL_PlayerTable(IDataProvider provider):base("UC_PL_Player",provider){
                ClassName = "UC_PL_Player";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("PlayerID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UniversalPlayerID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiStringFixedLength,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 12
                });

                Columns.Add(new DatabaseColumn("FirstName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("MiddleName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LastName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Suffix", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("PreferredName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("FullName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 100
                });

                Columns.Add(new DatabaseColumn("BirthDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("PlayerVIP", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Hosted", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("HexValue", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 32
                });

                Columns.Add(new DatabaseColumn("TitleID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public IColumn PlayerID{
                get{
                    return this.GetColumn("PlayerID");
                }
            }

        /// <summary>
        /// Gets the player identifier column.
        /// </summary>
        /// <value>
        /// The player identifier column.
        /// </value>
        public static string PlayerIDColumn{
			      get{
        			return "PlayerID";
      			}
		    }

        /// <summary>
        /// Gets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public IColumn UniversalPlayerID{
                get{
                    return this.GetColumn("UniversalPlayerID");
                }
            }

        /// <summary>
        /// Gets the universal player identifier column.
        /// </summary>
        /// <value>
        /// The universal player identifier column.
        /// </value>
        public static string UniversalPlayerIDColumn{
			      get{
        			return "UniversalPlayerID";
      			}
		    }

        /// <summary>
        /// Gets the first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public IColumn FirstName{
                get{
                    return this.GetColumn("FirstName");
                }
            }

        /// <summary>
        /// Gets the first name column.
        /// </summary>
        /// <value>
        /// The first name column.
        /// </value>
        public static string FirstNameColumn{
			      get{
        			return "FirstName";
      			}
		    }

        /// <summary>
        /// Gets the name of the middle.
        /// </summary>
        /// <value>
        /// The name of the middle.
        /// </value>
        public IColumn MiddleName{
                get{
                    return this.GetColumn("MiddleName");
                }
            }

        /// <summary>
        /// Gets the middle name column.
        /// </summary>
        /// <value>
        /// The middle name column.
        /// </value>
        public static string MiddleNameColumn{
			      get{
        			return "MiddleName";
      			}
		    }

        /// <summary>
        /// Gets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public IColumn LastName{
                get{
                    return this.GetColumn("LastName");
                }
            }

        /// <summary>
        /// Gets the last name column.
        /// </summary>
        /// <value>
        /// The last name column.
        /// </value>
        public static string LastNameColumn{
			      get{
        			return "LastName";
      			}
		    }

        /// <summary>
        /// Gets the suffix.
        /// </summary>
        /// <value>
        /// The suffix.
        /// </value>
        public IColumn Suffix{
                get{
                    return this.GetColumn("Suffix");
                }
            }

        /// <summary>
        /// Gets the suffix column.
        /// </summary>
        /// <value>
        /// The suffix column.
        /// </value>
        public static string SuffixColumn{
			      get{
        			return "Suffix";
      			}
		    }

        /// <summary>
        /// Gets the name of the preferred.
        /// </summary>
        /// <value>
        /// The name of the preferred.
        /// </value>
        public IColumn PreferredName{
                get{
                    return this.GetColumn("PreferredName");
                }
            }

        /// <summary>
        /// Gets the preferred name column.
        /// </summary>
        /// <value>
        /// The preferred name column.
        /// </value>
        public static string PreferredNameColumn{
			      get{
        			return "PreferredName";
      			}
		    }

        /// <summary>
        /// Gets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public IColumn FullName{
                get{
                    return this.GetColumn("FullName");
                }
            }

        /// <summary>
        /// Gets the full name column.
        /// </summary>
        /// <value>
        /// The full name column.
        /// </value>
        public static string FullNameColumn{
			      get{
        			return "FullName";
      			}
		    }

        /// <summary>
        /// Gets the birth date.
        /// </summary>
        /// <value>
        /// The birth date.
        /// </value>
        public IColumn BirthDate{
                get{
                    return this.GetColumn("BirthDate");
                }
            }

        /// <summary>
        /// Gets the birth date column.
        /// </summary>
        /// <value>
        /// The birth date column.
        /// </value>
        public static string BirthDateColumn{
			      get{
        			return "BirthDate";
      			}
		    }

        /// <summary>
        /// Gets the player vip.
        /// </summary>
        /// <value>
        /// The player vip.
        /// </value>
        public IColumn PlayerVIP{
                get{
                    return this.GetColumn("PlayerVIP");
                }
            }

        /// <summary>
        /// Gets the player vip column.
        /// </summary>
        /// <value>
        /// The player vip column.
        /// </value>
        public static string PlayerVIPColumn{
			      get{
        			return "PlayerVIP";
      			}
		    }

        /// <summary>
        /// Gets the hosted.
        /// </summary>
        /// <value>
        /// The hosted.
        /// </value>
        public IColumn Hosted{
                get{
                    return this.GetColumn("Hosted");
                }
            }

        /// <summary>
        /// Gets the hosted column.
        /// </summary>
        /// <value>
        /// The hosted column.
        /// </value>
        public static string HostedColumn{
			      get{
        			return "Hosted";
      			}
		    }

        /// <summary>
        /// Gets the hexadecimal value.
        /// </summary>
        /// <value>
        /// The hexadecimal value.
        /// </value>
        public IColumn HexValue{
                get{
                    return this.GetColumn("HexValue");
                }
            }

        /// <summary>
        /// Gets the hexadecimal value column.
        /// </summary>
        /// <value>
        /// The hexadecimal value column.
        /// </value>
        public static string HexValueColumn{
			      get{
        			return "HexValue";
      			}
		    }

        /// <summary>
        /// Gets the title identifier.
        /// </summary>
        /// <value>
        /// The title identifier.
        /// </value>
        public IColumn TitleID{
                get{
                    return this.GetColumn("TitleID");
                }
            }

        /// <summary>
        /// Gets the title identifier column.
        /// </summary>
        /// <value>
        /// The title identifier column.
        /// </value>
        public static string TitleIDColumn{
			      get{
        			return "TitleID";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_PL_DoormanTierHist
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_PL_DoormanTierHistTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_PL_DoormanTierHistTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_PL_DoormanTierHistTable(IDataProvider provider):base("UC_PL_LoungeTierHist", provider){
                ClassName = "UC_PL_LoungeTierHist";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TierID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("LoungePrice", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EntriesPerDay", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the tier identifier.
        /// </summary>
        /// <value>
        /// The tier identifier.
        /// </value>
        public IColumn TierID{
                get{
                    return this.GetColumn("TierID");
                }
            }

        /// <summary>
        /// Gets the tier identifier column.
        /// </summary>
        /// <value>
        /// The tier identifier column.
        /// </value>
        public static string TierIDColumn{
			      get{
        			return "TierID";
      			}
		    }

        /// <summary>
        /// Gets the Doorman price.
        /// </summary>
        /// <value>
        /// The Doorman price.
        /// </value>
        public IColumn DoormanPrice{
                get{
                    return this.GetColumn("LoungePrice");
                }
            }

        /// <summary>
        /// Gets the Doorman price column.
        /// </summary>
        /// <value>
        /// The Doorman price column.
        /// </value>
        public static string DoormanPriceColumn{
			      get{
        			return "LoungePrice";
      			}
		    }

        /// <summary>
        /// Gets the entries per day.
        /// </summary>
        /// <value>
        /// The entries per day.
        /// </value>
        public IColumn EntriesPerDay{
                get{
                    return this.GetColumn("EntriesPerDay");
                }
            }

        /// <summary>
        /// Gets the entries per day column.
        /// </summary>
        /// <value>
        /// The entries per day column.
        /// </value>
        public static string EntriesPerDayColumn{
			      get{
        			return "EntriesPerDay";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_PL_DoormanTier
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_PL_DoormanTierTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_PL_DoormanTierTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_PL_DoormanTierTable(IDataProvider provider):base("UC_PL_LoungeTier", provider){
                ClassName = "UC_PL_LoungeTier";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TierID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("FreeEntry", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EntriesPerDay", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the tier identifier.
        /// </summary>
        /// <value>
        /// The tier identifier.
        /// </value>
        public IColumn TierID{
                get{
                    return this.GetColumn("TierID");
                }
            }

        /// <summary>
        /// Gets the tier identifier column.
        /// </summary>
        /// <value>
        /// The tier identifier column.
        /// </value>
        public static string TierIDColumn{
			      get{
        			return "TierID";
      			}
		    }

        /// <summary>
        /// Gets the free entry.
        /// </summary>
        /// <value>
        /// The free entry.
        /// </value>
        public IColumn FreeEntry{
                get{
                    return this.GetColumn("FreeEntry");
                }
            }

        /// <summary>
        /// Gets the free entry column.
        /// </summary>
        /// <value>
        /// The free entry column.
        /// </value>
        public static string FreeEntryColumn{
			      get{
        			return "FreeEntry";
      			}
		    }

        /// <summary>
        /// Gets the entries per day.
        /// </summary>
        /// <value>
        /// The entries per day.
        /// </value>
        public IColumn EntriesPerDay{
                get{
                    return this.GetColumn("EntriesPerDay");
                }
            }

        /// <summary>
        /// Gets the entries per day column.
        /// </summary>
        /// <value>
        /// The entries per day column.
        /// </value>
        public static string EntriesPerDayColumn{
			      get{
        			return "EntriesPerDay";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_DoormanRedemptionType
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanRedemptionTypeTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanRedemptionTypeTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanRedemptionTypeTable(IDataProvider provider):base("UC_X_LoungeRedemptionType", provider){
                ClassName = "UC_X_LoungeRedemptionType";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Type", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public IColumn Type{
                get{
                    return this.GetColumn("Type");
                }
            }

        /// <summary>
        /// Gets the type column.
        /// </summary>
        /// <value>
        /// The type column.
        /// </value>
        public static string TypeColumn{
			      get{
        			return "Type";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_DoormanOverrideScheduleHist
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanOverrideScheduleHistTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanOverrideScheduleHistTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanOverrideScheduleHistTable(IDataProvider provider):base("UC_X_LoungeOverrideScheduleHist", provider){
                ClassName = "UC_X_LoungeOverrideScheduleHist";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Name", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LoungeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Price", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("StartTime", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EndTime", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public new IColumn Name{
                get{
                    return this.GetColumn("Name");
                }
            }

        /// <summary>
        /// Gets the name column.
        /// </summary>
        /// <value>
        /// The name column.
        /// </value>
        public static string NameColumn{
			      get{
        			return "Name";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the Doorman identifier.
        /// </summary>
        /// <value>
        /// The Doorman identifier.
        /// </value>
        public IColumn DoormanID{
                get{
                    return this.GetColumn("LoungeID");
                }
            }

        /// <summary>
        /// Gets the Doorman identifier column.
        /// </summary>
        /// <value>
        /// The Doorman identifier column.
        /// </value>
        public static string DoormanIDColumn{
			      get{
        			return "LoungeID";
      			}
		    }

        /// <summary>
        /// Gets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public IColumn Price{
                get{
                    return this.GetColumn("Price");
                }
            }

        /// <summary>
        /// Gets the price column.
        /// </summary>
        /// <value>
        /// The price column.
        /// </value>
        public static string PriceColumn{
			      get{
        			return "Price";
      			}
		    }

        /// <summary>
        /// Gets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public IColumn StartTime{
                get{
                    return this.GetColumn("StartTime");
                }
            }

        /// <summary>
        /// Gets the start time column.
        /// </summary>
        /// <value>
        /// The start time column.
        /// </value>
        public static string StartTimeColumn{
			      get{
        			return "StartTime";
      			}
		    }

        /// <summary>
        /// Gets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public IColumn EndTime{
                get{
                    return this.GetColumn("EndTime");
                }
            }

        /// <summary>
        /// Gets the end time column.
        /// </summary>
        /// <value>
        /// The end time column.
        /// </value>
        public static string EndTimeColumn{
			      get{
        			return "EndTime";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_Tier
    /// Primary Key: TierID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_TierTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_TierTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_TierTable(IDataProvider provider):base("UC_X_Tier",provider){
                ClassName = "UC_X_Tier";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("TierID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TierName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("TierThreshold", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AutoPromote", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AutoDemote", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InvitationOnly", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Visible", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("SortOrder", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 30
                });

                Columns.Add(new DatabaseColumn("ATITierID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 25
                });

                Columns.Add(new DatabaseColumn("BallyTierID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 25
                });

                Columns.Add(new DatabaseColumn("BallyTierID2", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 25
                });
                    
                
                
            }

        /// <summary>
        /// Gets the tier identifier.
        /// </summary>
        /// <value>
        /// The tier identifier.
        /// </value>
        public IColumn TierID{
                get{
                    return this.GetColumn("TierID");
                }
            }

        /// <summary>
        /// Gets the tier identifier column.
        /// </summary>
        /// <value>
        /// The tier identifier column.
        /// </value>
        public static string TierIDColumn{
			      get{
        			return "TierID";
      			}
		    }

        /// <summary>
        /// Gets the name of the tier.
        /// </summary>
        /// <value>
        /// The name of the tier.
        /// </value>
        public IColumn TierName{
                get{
                    return this.GetColumn("TierName");
                }
            }

        /// <summary>
        /// Gets the tier name column.
        /// </summary>
        /// <value>
        /// The tier name column.
        /// </value>
        public static string TierNameColumn{
			      get{
        			return "TierName";
      			}
		    }

        /// <summary>
        /// Gets the tier threshold.
        /// </summary>
        /// <value>
        /// The tier threshold.
        /// </value>
        public IColumn TierThreshold{
                get{
                    return this.GetColumn("TierThreshold");
                }
            }

        /// <summary>
        /// Gets the tier threshold column.
        /// </summary>
        /// <value>
        /// The tier threshold column.
        /// </value>
        public static string TierThresholdColumn{
			      get{
        			return "TierThreshold";
      			}
		    }

        /// <summary>
        /// Gets the automatic promote.
        /// </summary>
        /// <value>
        /// The automatic promote.
        /// </value>
        public IColumn AutoPromote{
                get{
                    return this.GetColumn("AutoPromote");
                }
            }

        /// <summary>
        /// Gets the automatic promote column.
        /// </summary>
        /// <value>
        /// The automatic promote column.
        /// </value>
        public static string AutoPromoteColumn{
			      get{
        			return "AutoPromote";
      			}
		    }

        /// <summary>
        /// Gets the automatic demote.
        /// </summary>
        /// <value>
        /// The automatic demote.
        /// </value>
        public IColumn AutoDemote{
                get{
                    return this.GetColumn("AutoDemote");
                }
            }

        /// <summary>
        /// Gets the automatic demote column.
        /// </summary>
        /// <value>
        /// The automatic demote column.
        /// </value>
        public static string AutoDemoteColumn{
			      get{
        			return "AutoDemote";
      			}
		    }

        /// <summary>
        /// Gets the invitation only.
        /// </summary>
        /// <value>
        /// The invitation only.
        /// </value>
        public IColumn InvitationOnly{
                get{
                    return this.GetColumn("InvitationOnly");
                }
            }

        /// <summary>
        /// Gets the invitation only column.
        /// </summary>
        /// <value>
        /// The invitation only column.
        /// </value>
        public static string InvitationOnlyColumn{
			      get{
        			return "InvitationOnly";
      			}
		    }

        /// <summary>
        /// Gets the visible.
        /// </summary>
        /// <value>
        /// The visible.
        /// </value>
        public IColumn Visible{
                get{
                    return this.GetColumn("Visible");
                }
            }

        /// <summary>
        /// Gets the visible column.
        /// </summary>
        /// <value>
        /// The visible column.
        /// </value>
        public static string VisibleColumn{
			      get{
        			return "Visible";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public IColumn SortOrder{
                get{
                    return this.GetColumn("SortOrder");
                }
            }

        /// <summary>
        /// Gets the sort order column.
        /// </summary>
        /// <value>
        /// The sort order column.
        /// </value>
        public static string SortOrderColumn{
			      get{
        			return "SortOrder";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the ati tier identifier.
        /// </summary>
        /// <value>
        /// The ati tier identifier.
        /// </value>
        public IColumn ATITierID{
                get{
                    return this.GetColumn("ATITierID");
                }
            }

        /// <summary>
        /// Gets the ati tier identifier column.
        /// </summary>
        /// <value>
        /// The ati tier identifier column.
        /// </value>
        public static string ATITierIDColumn{
			      get{
        			return "ATITierID";
      			}
		    }

        /// <summary>
        /// Gets the bally tier identifier.
        /// </summary>
        /// <value>
        /// The bally tier identifier.
        /// </value>
        public IColumn BallyTierID{
                get{
                    return this.GetColumn("BallyTierID");
                }
            }

        /// <summary>
        /// Gets the bally tier identifier column.
        /// </summary>
        /// <value>
        /// The bally tier identifier column.
        /// </value>
        public static string BallyTierIDColumn{
			      get{
        			return "BallyTierID";
      			}
		    }

        /// <summary>
        /// Gets the bally tier i d2.
        /// </summary>
        /// <value>
        /// The bally tier i d2.
        /// </value>
        public IColumn BallyTierID2{
                get{
                    return this.GetColumn("BallyTierID2");
                }
            }

        /// <summary>
        /// Gets the bally tier i d2 column.
        /// </summary>
        /// <value>
        /// The bally tier i d2 column.
        /// </value>
        public static string BallyTierID2Column{
			      get{
        			return "BallyTierID2";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_ReasonCodeHist
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_ReasonCodeHistTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_ReasonCodeHistTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_ReasonCodeHistTable(IDataProvider provider):base("UC_X_ReasonCodeHist",provider){
                ClassName = "UC_X_ReasonCodeHist";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Code", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public IColumn Code{
                get{
                    return this.GetColumn("Code");
                }
            }

        /// <summary>
        /// Gets the code column.
        /// </summary>
        /// <value>
        /// The code column.
        /// </value>
        public static string CodeColumn{
			      get{
        			return "Code";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_ReasonCode
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_ReasonCodeTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_ReasonCodeTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_ReasonCodeTable(IDataProvider provider):base("UC_X_ReasonCode",provider){
                ClassName = "UC_X_ReasonCode";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Code", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public IColumn Code{
                get{
                    return this.GetColumn("Code");
                }
            }

        /// <summary>
        /// Gets the code column.
        /// </summary>
        /// <value>
        /// The code column.
        /// </value>
        public static string CodeColumn{
			      get{
        			return "Code";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_DoormanScheduleHist
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanScheduleHistTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanScheduleHistTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanScheduleHistTable(IDataProvider provider):base("UC_X_LoungeScheduleHist", provider){
                ClassName = "UC_X_LoungeScheduleHist";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("LoungeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Name", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("OffPeakPrice", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("PeakPrice", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Monday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Tuesday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Wednesday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Thursday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Friday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Saturday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Sunday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the Doorman identifier.
        /// </summary>
        /// <value>
        /// The Doorman identifier.
        /// </value>
        public IColumn DoormanID{
                get{
                    return this.GetColumn("LoungeID");
                }
            }

        /// <summary>
        /// Gets the Doorman identifier column.
        /// </summary>
        /// <value>
        /// The Doorman identifier column.
        /// </value>
        public static string DoormanIDColumn{
			      get{
        			return "LoungeID";
      			}
		    }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public new IColumn Name{
                get{
                    return this.GetColumn("Name");
                }
            }

        /// <summary>
        /// Gets the name column.
        /// </summary>
        /// <value>
        /// The name column.
        /// </value>
        public static string NameColumn{
			      get{
        			return "Name";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the off peak price.
        /// </summary>
        /// <value>
        /// The off peak price.
        /// </value>
        public IColumn OffPeakPrice{
                get{
                    return this.GetColumn("OffPeakPrice");
                }
            }

        /// <summary>
        /// Gets the off peak price column.
        /// </summary>
        /// <value>
        /// The off peak price column.
        /// </value>
        public static string OffPeakPriceColumn{
			      get{
        			return "OffPeakPrice";
      			}
		    }

        /// <summary>
        /// Gets the peak price.
        /// </summary>
        /// <value>
        /// The peak price.
        /// </value>
        public IColumn PeakPrice{
                get{
                    return this.GetColumn("PeakPrice");
                }
            }

        /// <summary>
        /// Gets the peak price column.
        /// </summary>
        /// <value>
        /// The peak price column.
        /// </value>
        public static string PeakPriceColumn{
			      get{
        			return "PeakPrice";
      			}
		    }

        /// <summary>
        /// Gets the monday.
        /// </summary>
        /// <value>
        /// The monday.
        /// </value>
        public IColumn Monday{
                get{
                    return this.GetColumn("Monday");
                }
            }

        /// <summary>
        /// Gets the monday column.
        /// </summary>
        /// <value>
        /// The monday column.
        /// </value>
        public static string MondayColumn{
			      get{
        			return "Monday";
      			}
		    }

        /// <summary>
        /// Gets the tuesday.
        /// </summary>
        /// <value>
        /// The tuesday.
        /// </value>
        public IColumn Tuesday{
                get{
                    return this.GetColumn("Tuesday");
                }
            }

        /// <summary>
        /// Gets the tuesday column.
        /// </summary>
        /// <value>
        /// The tuesday column.
        /// </value>
        public static string TuesdayColumn{
			      get{
        			return "Tuesday";
      			}
		    }

        /// <summary>
        /// Gets the wednesday.
        /// </summary>
        /// <value>
        /// The wednesday.
        /// </value>
        public IColumn Wednesday{
                get{
                    return this.GetColumn("Wednesday");
                }
            }

        /// <summary>
        /// Gets the wednesday column.
        /// </summary>
        /// <value>
        /// The wednesday column.
        /// </value>
        public static string WednesdayColumn{
			      get{
        			return "Wednesday";
      			}
		    }

        /// <summary>
        /// Gets the thursday.
        /// </summary>
        /// <value>
        /// The thursday.
        /// </value>
        public IColumn Thursday{
                get{
                    return this.GetColumn("Thursday");
                }
            }

        /// <summary>
        /// Gets the thursday column.
        /// </summary>
        /// <value>
        /// The thursday column.
        /// </value>
        public static string ThursdayColumn{
			      get{
        			return "Thursday";
      			}
		    }

        /// <summary>
        /// Gets the friday.
        /// </summary>
        /// <value>
        /// The friday.
        /// </value>
        public IColumn Friday{
                get{
                    return this.GetColumn("Friday");
                }
            }

        /// <summary>
        /// Gets the friday column.
        /// </summary>
        /// <value>
        /// The friday column.
        /// </value>
        public static string FridayColumn{
			      get{
        			return "Friday";
      			}
		    }

        /// <summary>
        /// Gets the saturday.
        /// </summary>
        /// <value>
        /// The saturday.
        /// </value>
        public IColumn Saturday{
                get{
                    return this.GetColumn("Saturday");
                }
            }

        /// <summary>
        /// Gets the saturday column.
        /// </summary>
        /// <value>
        /// The saturday column.
        /// </value>
        public static string SaturdayColumn{
			      get{
        			return "Saturday";
      			}
		    }

        /// <summary>
        /// Gets the sunday.
        /// </summary>
        /// <value>
        /// The sunday.
        /// </value>
        public IColumn Sunday{
                get{
                    return this.GetColumn("Sunday");
                }
            }

        /// <summary>
        /// Gets the sunday column.
        /// </summary>
        /// <value>
        /// The sunday column.
        /// </value>
        public static string SundayColumn{
			      get{
        			return "Sunday";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_DoormanSchedule
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanScheduleTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanScheduleTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanScheduleTable(IDataProvider provider):base("UC_X_LoungeSchedule", provider){
                ClassName = "UC_X_LoungeSchedule";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("LoungeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Name", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("OffPeakPrice", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("PeakPrice", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Monday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Tuesday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Wednesday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Thursday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Friday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Saturday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Sunday", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the Doorman identifier.
        /// </summary>
        /// <value>
        /// The Doorman identifier.
        /// </value>
        public IColumn DoormanID{
                get{
                    return this.GetColumn("LoungeID");
                }
            }

        /// <summary>
        /// Gets the Doorman identifier column.
        /// </summary>
        /// <value>
        /// The Doorman identifier column.
        /// </value>
        public static string DoormanIDColumn{
			      get{
        			return "LoungeID";
      			}
		    }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public new IColumn Name{
                get{
                    return this.GetColumn("Name");
                }
            }

        /// <summary>
        /// Gets the name column.
        /// </summary>
        /// <value>
        /// The name column.
        /// </value>
        public static string NameColumn{
			      get{
        			return "Name";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the off peak price.
        /// </summary>
        /// <value>
        /// The off peak price.
        /// </value>
        public IColumn OffPeakPrice{
                get{
                    return this.GetColumn("OffPeakPrice");
                }
            }

        /// <summary>
        /// Gets the off peak price column.
        /// </summary>
        /// <value>
        /// The off peak price column.
        /// </value>
        public static string OffPeakPriceColumn{
			      get{
        			return "OffPeakPrice";
      			}
		    }

        /// <summary>
        /// Gets the peak price.
        /// </summary>
        /// <value>
        /// The peak price.
        /// </value>
        public IColumn PeakPrice{
                get{
                    return this.GetColumn("PeakPrice");
                }
            }

        /// <summary>
        /// Gets the peak price column.
        /// </summary>
        /// <value>
        /// The peak price column.
        /// </value>
        public static string PeakPriceColumn{
			      get{
        			return "PeakPrice";
      			}
		    }

        /// <summary>
        /// Gets the monday.
        /// </summary>
        /// <value>
        /// The monday.
        /// </value>
        public IColumn Monday{
                get{
                    return this.GetColumn("Monday");
                }
            }

        /// <summary>
        /// Gets the monday column.
        /// </summary>
        /// <value>
        /// The monday column.
        /// </value>
        public static string MondayColumn{
			      get{
        			return "Monday";
      			}
		    }

        /// <summary>
        /// Gets the tuesday.
        /// </summary>
        /// <value>
        /// The tuesday.
        /// </value>
        public IColumn Tuesday{
                get{
                    return this.GetColumn("Tuesday");
                }
            }

        /// <summary>
        /// Gets the tuesday column.
        /// </summary>
        /// <value>
        /// The tuesday column.
        /// </value>
        public static string TuesdayColumn{
			      get{
        			return "Tuesday";
      			}
		    }

        /// <summary>
        /// Gets the wednesday.
        /// </summary>
        /// <value>
        /// The wednesday.
        /// </value>
        public IColumn Wednesday{
                get{
                    return this.GetColumn("Wednesday");
                }
            }

        /// <summary>
        /// Gets the wednesday column.
        /// </summary>
        /// <value>
        /// The wednesday column.
        /// </value>
        public static string WednesdayColumn{
			      get{
        			return "Wednesday";
      			}
		    }

        /// <summary>
        /// Gets the thursday.
        /// </summary>
        /// <value>
        /// The thursday.
        /// </value>
        public IColumn Thursday{
                get{
                    return this.GetColumn("Thursday");
                }
            }

        /// <summary>
        /// Gets the thursday column.
        /// </summary>
        /// <value>
        /// The thursday column.
        /// </value>
        public static string ThursdayColumn{
			      get{
        			return "Thursday";
      			}
		    }

        /// <summary>
        /// Gets the friday.
        /// </summary>
        /// <value>
        /// The friday.
        /// </value>
        public IColumn Friday{
                get{
                    return this.GetColumn("Friday");
                }
            }

        /// <summary>
        /// Gets the friday column.
        /// </summary>
        /// <value>
        /// The friday column.
        /// </value>
        public static string FridayColumn{
			      get{
        			return "Friday";
      			}
		    }

        /// <summary>
        /// Gets the saturday.
        /// </summary>
        /// <value>
        /// The saturday.
        /// </value>
        public IColumn Saturday{
                get{
                    return this.GetColumn("Saturday");
                }
            }

        /// <summary>
        /// Gets the saturday column.
        /// </summary>
        /// <value>
        /// The saturday column.
        /// </value>
        public static string SaturdayColumn{
			      get{
        			return "Saturday";
      			}
		    }

        /// <summary>
        /// Gets the sunday.
        /// </summary>
        /// <value>
        /// The sunday.
        /// </value>
        public IColumn Sunday{
                get{
                    return this.GetColumn("Sunday");
                }
            }

        /// <summary>
        /// Gets the sunday column.
        /// </summary>
        /// <value>
        /// The sunday column.
        /// </value>
        public static string SundayColumn{
			      get{
        			return "Sunday";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_DoormanOverrideSchedule
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanOverrideScheduleTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanOverrideScheduleTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanOverrideScheduleTable(IDataProvider provider):base("UC_X_LoungeOverrideSchedule", provider){
                ClassName = "UC_X_LoungeOverrideSchedule";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Name", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LoungeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Price", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("StartTime", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EndTime", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public new IColumn Name{
                get{
                    return this.GetColumn("Name");
                }
            }

        /// <summary>
        /// Gets the name column.
        /// </summary>
        /// <value>
        /// The name column.
        /// </value>
        public static string NameColumn{
			      get{
        			return "Name";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the Doorman identifier.
        /// </summary>
        /// <value>
        /// The Doorman identifier.
        /// </value>
        public IColumn DoormanID{
                get{
                    return this.GetColumn("LoungeID");
                }
            }

        /// <summary>
        /// Gets the Doorman identifier column.
        /// </summary>
        /// <value>
        /// The Doorman identifier column.
        /// </value>
        public static string DoormanIDColumn{
			      get{
        			return "LoungeID";
      			}
		    }

        /// <summary>
        /// Gets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public IColumn Price{
                get{
                    return this.GetColumn("Price");
                }
            }

        /// <summary>
        /// Gets the price column.
        /// </summary>
        /// <value>
        /// The price column.
        /// </value>
        public static string PriceColumn{
			      get{
        			return "Price";
      			}
		    }

        /// <summary>
        /// Gets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public IColumn StartTime{
                get{
                    return this.GetColumn("StartTime");
                }
            }

        /// <summary>
        /// Gets the start time column.
        /// </summary>
        /// <value>
        /// The start time column.
        /// </value>
        public static string StartTimeColumn{
			      get{
        			return "StartTime";
      			}
		    }

        /// <summary>
        /// Gets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public IColumn EndTime{
                get{
                    return this.GetColumn("EndTime");
                }
            }

        /// <summary>
        /// Gets the end time column.
        /// </summary>
        /// <value>
        /// The end time column.
        /// </value>
        public static string EndTimeColumn{
			      get{
        			return "EndTime";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_PL_DoormanRedemption
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_PL_DoormanRedemptionTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_PL_DoormanRedemptionTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_PL_DoormanRedemptionTable(IDataProvider provider):base("UC_PL_LoungeRedemption", provider){
                ClassName = "UC_PL_LoungeRedemption";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("PlayerID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UserID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LoungeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("RedemptionType", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EntryAmount", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("EntryCount", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Date", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ReasonCodeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ComporID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("RefID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public IColumn PlayerID{
                get{
                    return this.GetColumn("PlayerID");
                }
            }

        /// <summary>
        /// Gets the player identifier column.
        /// </summary>
        /// <value>
        /// The player identifier column.
        /// </value>
        public static string PlayerIDColumn{
			      get{
        			return "PlayerID";
      			}
		    }

        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public IColumn UserID{
                get{
                    return this.GetColumn("UserID");
                }
            }

        /// <summary>
        /// Gets the user identifier column.
        /// </summary>
        /// <value>
        /// The user identifier column.
        /// </value>
        public static string UserIDColumn{
			      get{
        			return "UserID";
      			}
		    }

        /// <summary>
        /// Gets the Doorman identifier.
        /// </summary>
        /// <value>
        /// The Doorman identifier.
        /// </value>
        public IColumn DoormanID{
                get{
                    return this.GetColumn("LoungeID");
                }
            }

        /// <summary>
        /// Gets the Doorman identifier column.
        /// </summary>
        /// <value>
        /// The Doorman identifier column.
        /// </value>
        public static string DoormanIDColumn{
			      get{
        			return "LoungeID";
      			}
		    }

        /// <summary>
        /// Gets the type of the redemption.
        /// </summary>
        /// <value>
        /// The type of the redemption.
        /// </value>
        public IColumn RedemptionType{
                get{
                    return this.GetColumn("RedemptionType");
                }
            }

        /// <summary>
        /// Gets the redemption type column.
        /// </summary>
        /// <value>
        /// The redemption type column.
        /// </value>
        public static string RedemptionTypeColumn{
			      get{
        			return "RedemptionType";
      			}
		    }

        /// <summary>
        /// Gets the entry amount.
        /// </summary>
        /// <value>
        /// The entry amount.
        /// </value>
        public IColumn EntryAmount{
                get{
                    return this.GetColumn("EntryAmount");
                }
            }

        /// <summary>
        /// Gets the entry amount column.
        /// </summary>
        /// <value>
        /// The entry amount column.
        /// </value>
        public static string EntryAmountColumn{
			      get{
        			return "EntryAmount";
      			}
		    }

        /// <summary>
        /// Gets the entry count.
        /// </summary>
        /// <value>
        /// The entry count.
        /// </value>
        public IColumn EntryCount{
                get{
                    return this.GetColumn("EntryCount");
                }
            }

        /// <summary>
        /// Gets the entry count column.
        /// </summary>
        /// <value>
        /// The entry count column.
        /// </value>
        public static string EntryCountColumn{
			      get{
        			return "EntryCount";
      			}
		    }

        /// <summary>
        /// Gets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        public IColumn Date{
                get{
                    return this.GetColumn("Date");
                }
            }

        /// <summary>
        /// Gets the date column.
        /// </summary>
        /// <value>
        /// The date column.
        /// </value>
        public static string DateColumn{
			      get{
        			return "Date";
      			}
		    }

        /// <summary>
        /// Gets the reason code identifier.
        /// </summary>
        /// <value>
        /// The reason code identifier.
        /// </value>
        public IColumn ReasonCodeID{
                get{
                    return this.GetColumn("ReasonCodeID");
                }
            }

        /// <summary>
        /// Gets the reason code identifier column.
        /// </summary>
        /// <value>
        /// The reason code identifier column.
        /// </value>
        public static string ReasonCodeIDColumn{
			      get{
        			return "ReasonCodeID";
      			}
		    }

        /// <summary>
        /// Gets the compor identifier.
        /// </summary>
        /// <value>
        /// The compor identifier.
        /// </value>
        public IColumn ComporID{
                get{
                    return this.GetColumn("ComporID");
                }
            }

        /// <summary>
        /// Gets the compor identifier column.
        /// </summary>
        /// <value>
        /// The compor identifier column.
        /// </value>
        public static string ComporIDColumn{
			      get{
        			return "ComporID";
      			}
		    }

        /// <summary>
        /// Gets the reference identifier.
        /// </summary>
        /// <value>
        /// The reference identifier.
        /// </value>
        public IColumn RefID{
                get{
                    return this.GetColumn("RefID");
                }
            }

        /// <summary>
        /// Gets the reference identifier column.
        /// </summary>
        /// <value>
        /// The reference identifier column.
        /// </value>
        public static string RefIDColumn{
			      get{
        			return "RefID";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_PL_DoormanRedemptionOverride
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_PL_DoormanRedemptionOverrideTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_PL_DoormanRedemptionOverrideTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_PL_DoormanRedemptionOverrideTable(IDataProvider provider):base("UC_PL_LoungeRedemptionOverride", provider){
                ClassName = "UC_PL_LoungeRedemptionOverride";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("RedemptionID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = true,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("OverrideUserID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("OverrideAmount", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ReasonCodeID", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = true,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the redemption identifier.
        /// </summary>
        /// <value>
        /// The redemption identifier.
        /// </value>
        public IColumn RedemptionID{
                get{
                    return this.GetColumn("RedemptionID");
                }
            }

        /// <summary>
        /// Gets the redemption identifier column.
        /// </summary>
        /// <value>
        /// The redemption identifier column.
        /// </value>
        public static string RedemptionIDColumn{
			      get{
        			return "RedemptionID";
      			}
		    }

        /// <summary>
        /// Gets the override user identifier.
        /// </summary>
        /// <value>
        /// The override user identifier.
        /// </value>
        public IColumn OverrideUserID{
                get{
                    return this.GetColumn("OverrideUserID");
                }
            }

        /// <summary>
        /// Gets the override user identifier column.
        /// </summary>
        /// <value>
        /// The override user identifier column.
        /// </value>
        public static string OverrideUserIDColumn{
			      get{
        			return "OverrideUserID";
      			}
		    }

        /// <summary>
        /// Gets the override amount.
        /// </summary>
        /// <value>
        /// The override amount.
        /// </value>
        public IColumn OverrideAmount{
                get{
                    return this.GetColumn("OverrideAmount");
                }
            }

        /// <summary>
        /// Gets the override amount column.
        /// </summary>
        /// <value>
        /// The override amount column.
        /// </value>
        public static string OverrideAmountColumn{
			      get{
        			return "OverrideAmount";
      			}
		    }

        /// <summary>
        /// Gets the reason code identifier.
        /// </summary>
        /// <value>
        /// The reason code identifier.
        /// </value>
        public IColumn ReasonCodeID{
                get{
                    return this.GetColumn("ReasonCodeID");
                }
            }

        /// <summary>
        /// Gets the reason code identifier column.
        /// </summary>
        /// <value>
        /// The reason code identifier column.
        /// </value>
        public static string ReasonCodeIDColumn{
			      get{
        			return "ReasonCodeID";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_StoredProcReturnType
    /// Primary Key:
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_StoredProcReturnTypeTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_StoredProcReturnTypeTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_StoredProcReturnTypeTable(IDataProvider provider):base("UC_X_StoredProcReturnType",provider){
                ClassName = "UC_X_StoredProcReturnType";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("STOREDPROCEDURENAME", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 100
                });

                Columns.Add(new DatabaseColumn("RETURNTYPENAME", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });
                    
                
                
            }

        /// <summary>
        /// Gets the storedprocedurename.
        /// </summary>
        /// <value>
        /// The storedprocedurename.
        /// </value>
        public IColumn STOREDPROCEDURENAME{
                get{
                    return this.GetColumn("STOREDPROCEDURENAME");
                }
            }

        /// <summary>
        /// Gets the storedprocedurename column.
        /// </summary>
        /// <value>
        /// The storedprocedurename column.
        /// </value>
        public static string STOREDPROCEDURENAMEColumn{
			      get{
        			return "STOREDPROCEDURENAME";
      			}
		    }

        /// <summary>
        /// Gets the returntypename.
        /// </summary>
        /// <value>
        /// The returntypename.
        /// </value>
        public IColumn RETURNTYPENAME{
                get{
                    return this.GetColumn("RETURNTYPENAME");
                }
            }

        /// <summary>
        /// Gets the returntypename column.
        /// </summary>
        /// <value>
        /// The returntypename column.
        /// </value>
        public static string RETURNTYPENAMEColumn{
			      get{
        			return "RETURNTYPENAME";
      			}
		    }
           
                    
        }

    /// <summary>
    /// Table: UC_X_DoormanHist
    /// Primary Key: ID
    /// </summary>
    /// <seealso cref="SubSonic.Schema.DatabaseTable" />

    public class UC_X_DoormanHistTable: DatabaseTable {

        /// <summary>
        /// Initializes a new instance of the <see cref="UC_X_DoormanHistTable"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public UC_X_DoormanHistTable(IDataProvider provider):base("UC_X_LoungeHist", provider){
                ClassName = "UC_X_LoungeHist";
                SchemaName = "LNG";
                

                Columns.Add(new DatabaseColumn("ID", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int64,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Name", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Description", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("Active", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("CreatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("CreatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("UpdatedBy", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("UpdatedDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public IColumn ID{
                get{
                    return this.GetColumn("ID");
                }
            }

        /// <summary>
        /// Gets the identifier column.
        /// </summary>
        /// <value>
        /// The identifier column.
        /// </value>
        public static string IDColumn{
			      get{
        			return "ID";
      			}
		    }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public new IColumn Name{
                get{
                    return this.GetColumn("Name");
                }
            }

        /// <summary>
        /// Gets the name column.
        /// </summary>
        /// <value>
        /// The name column.
        /// </value>
        public static string NameColumn{
			      get{
        			return "Name";
      			}
		    }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public IColumn Description{
                get{
                    return this.GetColumn("Description");
                }
            }

        /// <summary>
        /// Gets the description column.
        /// </summary>
        /// <value>
        /// The description column.
        /// </value>
        public static string DescriptionColumn{
			      get{
        			return "Description";
      			}
		    }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public IColumn Active{
                get{
                    return this.GetColumn("Active");
                }
            }

        /// <summary>
        /// Gets the active column.
        /// </summary>
        /// <value>
        /// The active column.
        /// </value>
        public static string ActiveColumn{
			      get{
        			return "Active";
      			}
		    }

        /// <summary>
        /// Gets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public IColumn CreatedBy{
                get{
                    return this.GetColumn("CreatedBy");
                }
            }

        /// <summary>
        /// Gets the created by column.
        /// </summary>
        /// <value>
        /// The created by column.
        /// </value>
        public static string CreatedByColumn{
			      get{
        			return "CreatedBy";
      			}
		    }

        /// <summary>
        /// Gets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public IColumn CreatedDate{
                get{
                    return this.GetColumn("CreatedDate");
                }
            }

        /// <summary>
        /// Gets the created date column.
        /// </summary>
        /// <value>
        /// The created date column.
        /// </value>
        public static string CreatedDateColumn{
			      get{
        			return "CreatedDate";
      			}
		    }

        /// <summary>
        /// Gets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public IColumn UpdatedBy{
                get{
                    return this.GetColumn("UpdatedBy");
                }
            }

        /// <summary>
        /// Gets the updated by column.
        /// </summary>
        /// <value>
        /// The updated by column.
        /// </value>
        public static string UpdatedByColumn{
			      get{
        			return "UpdatedBy";
      			}
		    }

        /// <summary>
        /// Gets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public IColumn UpdatedDate{
                get{
                    return this.GetColumn("UpdatedDate");
                }
            }

        /// <summary>
        /// Gets the updated date column.
        /// </summary>
        /// <value>
        /// The updated date column.
        /// </value>
        public static string UpdatedDateColumn{
			      get{
        			return "UpdatedDate";
      			}
		    }
           
                    
        }
        
}