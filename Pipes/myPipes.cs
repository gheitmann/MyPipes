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

using System.Windows.Forms;

using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;
using MediaPortal.Configuration;

namespace MyPipes
{
  [PluginIcons("Pipes.MyPipesEnabled.png", "Pipes.MyPipesDisabled.png")]
  public class myPipes : GUIWindow, ISetupForm
  {
    #region Member variables & enums
    PipesControl m_wndPipes;  // Link to our control

    enum Controls
    {
      New = 2,
      Sound = 4,
      KeyInterface = 6,
      TimedGame = 8,

      Pipes = 10,
    }

    string pluginTitle;
    public const string defaultPluginTitle = "My Pipes";
    
    public const string configFileName = "MyPipes.xml";
    public const string configSection = "Pipes";

    #endregion

    #region Constructor
    public myPipes()
    {
      //
      // TODO: Add constructor logic here
      //
    }
    #endregion

    #region ISetupForm

    public string PluginName()
    {
      return defaultPluginTitle;
    }

    public string Description()
    {
      return "MyPipes: An addictive puzzle game.  Rotate the pipe segments to connect all the pieces";
    }

    public string Author()
    {
      return "Oren Chapo";
    }

    // show the setup dialog
    public void ShowPlugin()
    {
      System.Windows.Forms.Form setup = new PipesSetup();
      setup.ShowDialog();
    }

    public bool HasSetup()
    {
      return true;
    }

    public bool CanEnable()
    {
      return true;
    }

    public bool DefaultEnabled()
    {
      return true;
    }

    public int GetWindowId()
    {
      return GetID;
    }

    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = pluginTitle;
      strButtonImage = System.String.Empty;
      strButtonImageFocus = System.String.Empty;
      strPictureImage = "hover_Pipes.png";
      return true;
    }

    #endregion

    #region Overrides

    public override int GetID
    {
      get
      {
        return 426144;
      }
      set
      {
      }
    }

    public override bool Init()
    {
      // register our own GUIControl
      GUIControlFactory.RegisterControl("Pipes", typeof(PipesControl));

      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, myPipes.configFileName)))
      {
        pluginTitle = xmlreader.GetValueAsString(myPipes.configSection, "pluginName", defaultPluginTitle);
      }

      return Load(GUIGraphicsContext.Skin + @"\myPipes.xml");
    }

    protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
    {
      switch (controlId)
      {
        case (int)Controls.New:
          {
            m_wndPipes.Start(GetID);
            break;
          }
        case (int)Controls.Sound:
          {
            m_wndPipes.Sound = !m_wndPipes.Sound;
            break;
          }
        case (int)Controls.KeyInterface:
          {
            m_wndPipes.KeyInterface = !m_wndPipes.KeyInterface;
            break;
          }
        case (int)Controls.TimedGame:
          {
            m_wndPipes.TimedGame = !m_wndPipes.TimedGame;
            break;
          }
      }

      base.OnClicked(controlId, control, actionType);
    }

    public override bool OnMessage(GUIMessage message)
    {
      switch (message.Message)
      {
        case GUIMessage.MessageType.GUI_MSG_WINDOW_INIT:
          base.OnMessage(message);
          GUIPropertyManager.SetProperty("#currentmodule", pluginTitle);
          return OnInit();
      }

      return base.OnMessage(message);
    }

    #endregion

    #region Implementation

    public bool OnInit()
    {
      m_wndPipes = GetControl(10) as PipesControl;
      m_wndPipes.RenderBackground(0);

      if (m_wndPipes.Sound)
      {
        GUIControl.SelectControl(GetID, (int)Controls.Sound);
      }
      else
      {
        GUIControl.DeSelectControl(GetID, (int)Controls.Sound);
      }
      if (m_wndPipes.KeyInterface)
      {
        GUIControl.SelectControl(GetID, (int)Controls.KeyInterface);
      }
      else
      {
        GUIControl.DeSelectControl(GetID, (int)Controls.KeyInterface);
      }
      if (m_wndPipes.TimedGame)
      {
        GUIControl.SelectControl(GetID, (int)Controls.TimedGame);
      }
      else
      {
        GUIControl.DeSelectControl(GetID, (int)Controls.TimedGame);
      }

      GUIPropertyManager.SetProperty("#pipes_score", m_wndPipes.Score.ToString());
      GUIPropertyManager.SetProperty("#pipes_highscore", m_wndPipes.HighScore.ToString());
      GUIPropertyManager.SetProperty("#pipes_time", " ");
      GUIPropertyManager.SetProperty("#pipes_status", " ");
      GUIPropertyManager.SetProperty("#pipes_title", pluginTitle);

      return true;
    }

    #endregion
  }
}
