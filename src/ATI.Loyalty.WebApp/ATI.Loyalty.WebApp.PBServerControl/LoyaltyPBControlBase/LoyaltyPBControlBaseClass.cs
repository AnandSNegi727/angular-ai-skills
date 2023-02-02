using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace ATI.Loyalty.WebApp.PBServerControl.LoyaltyPBControlBase
{
    public abstract class LoyaltyPBControlBaseClass : ScriptControl
  {
    protected IList<string> cssReferenceList;

    public LoyaltyPBControlBaseClass()
    {
      this.cssReferenceList = (IList<string>) new List<string>();
    }

    protected override IEnumerable<ScriptReference> GetScriptReferences()
    {
      IList<ScriptReference> scriptReferenceList = (IList<ScriptReference>) new List<ScriptReference>();
      ScriptReference scriptReference1 = new ScriptReference("ATI.Loyalty.WebApp.PBServerControl.Js.common.jquery-1.9.1.min.js", this.GetType().Assembly.FullName);
      scriptReferenceList.Add(scriptReference1);
      ScriptReference scriptReference2 = new ScriptReference("ATI.Loyalty.WebApp.PBServerControl.Js.common.jquery-migrate-1.2.1.js", this.GetType().Assembly.FullName);
      scriptReferenceList.Add(scriptReference2);
      ScriptReference scriptReference3 = new ScriptReference("ATI.Loyalty.WebApp.PBServerControl.Js.common.date.js", this.GetType().Assembly.FullName);
      scriptReferenceList.Add(scriptReference3);
      this.AddScriptReferences(scriptReferenceList);
      return (IEnumerable<ScriptReference>) Enumerable.ToArray<ScriptReference>((IEnumerable<ScriptReference>) scriptReferenceList);
    }

    protected override IEnumerable<ScriptDescriptor> GetScriptDescriptors()
    {
      ScriptControlDescriptor descriptor = new ScriptControlDescriptor(this.GetType().FullName, this.ClientID);
      this.AddScriptDescriptors(descriptor);
      yield return (ScriptDescriptor) descriptor;
    }

    protected void RegisterCssReferences()
    {
      Control control = (Control) this;
      Type controlType = this.GetType();
      ClientScriptManager clientScriptManager = control.Page.ClientScript;
      this.AddCssReferences(this.cssReferenceList);
      (this.cssReferenceList as List<string>).ForEach((Action<string>) (current =>
      {
        string local_0 = clientScriptManager.GetWebResourceUrl(controlType, current);
        clientScriptManager.RegisterClientScriptBlock(controlType, current, string.Empty, false);
        HtmlLink local_1 = new HtmlLink();
        local_1.Href = local_0;
        local_1.Attributes.Add("type", "text/css");
        local_1.Attributes.Add("rel", "stylesheet");
        this.Page.Header.Controls.Add((Control) local_1);
      }));
    }

    protected abstract void AddScriptDescriptors(ScriptControlDescriptor descriptor);

    protected abstract void AddScriptReferences(IList<ScriptReference> scriptReferenceList);

    protected abstract void AddCssReferences(IList<string> cssReferenceList);
  }
}
