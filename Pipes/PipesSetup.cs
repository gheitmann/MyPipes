#region Copyright (C) 2005-2010 Team MediaPortal

// Copyright (C) 2005-2010 Team MediaPortal
// http://www.team-mediaportal.com
// 
// MediaPortal is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// MediaPortal is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with MediaPortal. If not, see <http://www.gnu.org/licenses/>.
//
// Source code from the following open-source projects was used
// in the development of this plugin:
//
// 1. The "Pipes" mobile phone game by Michael Kerley:
//    http://www.michaelkerley.net/wp/pipes-j2me/
// 2. The "Click Mania" plugin by Bavarian:
//    http://forum.team-mediaportal.com/mediaportal-plugins-47/click-mania-plugin-3107/

#endregion

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

using MediaPortal.Configuration;

namespace MyPipes
{
  public partial class PipesSetup : MediaPortal.UserInterface.Controls.MPForm
  {
    public PipesSetup()
    {
      InitializeComponent();
    }

    private void PipesSetup_Load(object sender, EventArgs e)
    {
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, myPipes.configFileName)))
      {
        textBoxTitle.Text = xmlreader.GetValueAsString(myPipes.configSection, "pluginName", myPipes.defaultPluginTitle);
      }
    }

    private void buttonOK_Click(object sender, EventArgs e)
    {
      if (textBoxTitle.Text.Length == 0)
        textBoxTitle.Text = myPipes.defaultPluginTitle;

      using (MediaPortal.Profile.Settings xmlwriter = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, myPipes.configFileName)))
      {
        xmlwriter.SetValue(myPipes.configSection, "pluginName", textBoxTitle.Text.ToString());
      }

      this.Close();
    }

    private void buttonCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }
  }
}
