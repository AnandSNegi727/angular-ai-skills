using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using ATI.Loyalty.Rewards.DAL;

namespace DoormanTest
{
    public partial class DragdropRule : System.Web.UI.Page
    {
       // List<Person1> _source;




        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void btnDragDrop_Click(object sender, EventArgs e)
        {
            RulesDAL rulesDal = new RulesDAL();
            rulesDal.UpdateRuleSortOrder( Convert.ToInt64(hidTargetID.Value),Convert.ToInt64(this.hidSourceID.Value), true);
            this.wdgSource.DataSourceID = "odsRule";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session["RuleStatus"] = 2;
            this.wdgSource.DataSourceID = "odsRule";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session["RuleStatus"] = 3;
            this.wdgSource.DataSourceID = "odsRule";
        }
    }


    public class Person1 : IList
    {

        private int id;

        public int Id
        {
            get { return id; }
            set
            {
                id = value;

            }
        }


        private string firstName;
        public string FirstName
        {
            get { return firstName; }
            set
            {
                firstName = value;

            }
        }

        private string lastName;

        public string LastName
        {
            get { return lastName; }
            set
            {
                lastName = value;

            }
        }



        public Person1() { }

        public Person1(int id, string firstName, string lastName)
        {
            this.id = Id;

            this.firstName = FirstName;
            this.lastName = LastName;
            this.id = Id;

        }

        #region IList Members




        public int Add(object value)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public bool Contains(object value)
        {
            throw new NotImplementedException();
        }

        public int IndexOf(object value)
        {
            throw new NotImplementedException();
        }

        public void Insert(int index, object value)
        {
            throw new NotImplementedException();
        }

        public bool IsFixedSize
        {
            get { throw new NotImplementedException(); }
        }

        public bool IsReadOnly
        {
            get { throw new NotImplementedException(); }
        }

        public void Remove(object value)
        {

            throw new NotImplementedException();

        }

        public void RemoveAt(int index)
        {
            if ((index >= 0) && (index < Count))
            {


            }
        }

        public object this[int index]
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        #endregion

        #region ICollection Members

        public void CopyTo(Array array, int index)
        {
            throw new NotImplementedException();
        }

        public int Count
        {
            get { throw new NotImplementedException(); }
        }

        public bool IsSynchronized
        {
            get { throw new NotImplementedException(); }
        }

        public object SyncRoot
        {
            get { throw new NotImplementedException(); }
        }

        #endregion

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}