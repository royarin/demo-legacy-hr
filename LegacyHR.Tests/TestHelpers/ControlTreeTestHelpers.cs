using System.Web.UI;
using System.Web.UI.WebControls;

namespace LegacyHR.Tests.TestHelpers
{
    public static class ControlTreeTestHelpers
    {
        public static Control CreateNestedControlTree(string targetId, out Control target)
        {
            var root = new Panel { ID = "root" };
            var branch = new Panel { ID = "branch" };
            target = new Label { ID = targetId };
            branch.Controls.Add(target);
            root.Controls.Add(branch);
            return root;
        }
    }
}
