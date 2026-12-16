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
using System.Xml.Serialization;
using System.Drawing;

using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;
using MediaPortal.Util;
using MediaPortal.Drawing;

namespace MyPipes
{
  public class PipesControl : GUIControl
  {
    #region Member variables

    PipeGrid grid = new PipeGrid(); // a single-board game logic without visualisation
    Settings m_Settings = new Settings();	// Serialization 
    GUIImage[] m_imgBackgrounds;				// some backgrounds
    GUIImage[] m_imgPipes;					// pipes in different directions
    GUIImage[] m_imgCursors;                   // something for the remote control user
    int m_ncCount = 0;           // Counter for the cursor image   
    int m_nCursorTick = 0;           // cursor animation delay implementation
    int m_nCursorDelay = 25;			// the delay itself 
    int m_nxScale = 1;			// x scaling factor 
    int m_nyScale = 1;			// y scaling factor
    int m_nxOffset = 0;			// x offset of the board
    int m_nyOffset = 0;			// y offset of the board
    int m_nBoardWidth = 0;			// width of the board
    int m_nBoardHeight = 0;			// height of the board
    System.DateTime m_dtStartTime;     // save the start time for the game timer  
    int m_dwPosX = 592;
    int m_dwPosY = 88;
    int m_nScore = 0;
    int m_nLevel = 1;
    int m_nBonus = 0;
    int m_nTimeLimit = 0;
    bool m_bSoundPlaying = false;

    protected long m_dwColorDiffuse = 0xFFFFFFFF;	//

    #endregion

    #region Properties

    public int Score
    {
      get { return m_nScore; }
      set
      {
          m_nScore = value;
          m_Settings.Score = value;
          m_Settings.Save();
          GUIPropertyManager.SetProperty("#pipes_score", m_nScore.ToString());
      }
    }

    public int Moves
    {
      get { return grid.Moves; }
    }

    public int HighScore
    {
      get { return (m_Settings != null ? m_Settings.Highscore : 0); }
      set
      {
        if (m_Settings != null)
        {
          m_Settings.Highscore = value;
          m_Settings.Save();
          GUIPropertyManager.SetProperty("#pipes_highscore", HighScore.ToString());
        }
      }
    }

    public bool Sound
    {
      get { return (m_Settings != null ? m_Settings.Sound : false); }
      set
      {
        if (m_Settings != null)
        {
          m_Settings.Sound = value;
          m_Settings.Save();
        }
        if (value) GUIControl.SelectControl(GetID, 4);
        else GUIControl.DeSelectControl(GetID, 4);
      }
    }

    public bool KeyInterface
    {
      get { return (m_Settings != null ? m_Settings.KeyInterface : false); }
      set
      {
        if (m_Settings != null)
        {
          m_Settings.KeyInterface = value;
          m_Settings.Save();
        }
        if (value) GUIControl.SelectControl(GetID, 6);
        else GUIControl.DeSelectControl(GetID, 6);
      }
    }

    public bool TimedGame
    {
      get { return (m_Settings != null ? m_Settings.TimedGame : false); }
      set
      {
        if (m_Settings != null)
        {
          m_Settings.TimedGame = value;
          m_Settings.Save();
        }
        if (value) GUIControl.SelectControl(GetID, 8);
        else GUIControl.DeSelectControl(GetID, 8);
      }
    }

    #endregion

    #region Serialization

    [System.Serializable]
    public class Settings
    {
      protected int m_nHighscore;
      protected bool m_bKeyInterface;
      protected bool m_bSound;
      protected bool m_bTimedGame;
      protected string m_sGrid;
      protected int m_nScore;
      protected int m_nStatus;
      protected int m_nTicks;
      protected int m_nLevel;
      protected int m_nMoves;
      protected int m_nMinMoves;
      
      public Settings()
      {
        m_nHighscore = 0;
        m_bKeyInterface = true;
        m_bSound = false;
        m_bTimedGame = false;
        m_sGrid = "";
        m_nScore = 0;
        m_nStatus = (int)GameStatus.Stopped;
        m_nTicks = 0;
      }

      [XmlElement("Highscore")]
      public int Highscore
      {
        get { return m_nHighscore; }
        set { m_nHighscore = value; }
      }

      [XmlElement("KeyInterface")]
      public bool KeyInterface
      {
        get { return m_bKeyInterface; }
        set { m_bKeyInterface = value; }
      }

      [XmlElement("Sound")]
      public bool Sound
      {
        get { return m_bSound; }
        set { m_bSound = value; }
      }

      [XmlElement("TimedGame")]
      public bool TimedGame
      {
        get { return m_bTimedGame; }
        set { m_bTimedGame = value; }
      }

      [XmlElement("Grid")]
      public string Grid
      {
          get { return m_sGrid; }
          set { m_sGrid = value; }
      }

      [XmlElement("Score")]
      public int Score
      {
          get { return m_nScore; }
          set { m_nScore = value; }
      }

      [XmlElement("Status")]
      public int Status
      {
          get { return m_nStatus; }
          set { m_nStatus = value; }
      }

      [XmlElement("Ticks")]
      public int Ticks
      {
          get { return m_nTicks; }
          set { m_nTicks = value; }
      }

      [XmlElement("Level")]
      public int Level
      {
          get { return m_nLevel; }
          set { m_nLevel = value; }
      }

      [XmlElement("Moves")]
      public int Moves
      {
          get { return m_nMoves; }
          set { m_nMoves = value; }
      }

      [XmlElement("MinMoves")]
      public int MinMoves
      {
          get { return m_nMinMoves; }
          set { m_nMinMoves = value; }
      }

      public void Load()
      {
        using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MyPipes.xml")))
        {
          m_nHighscore = xmlreader.GetValueAsInt("Pipes", "highscore", 0);
          m_bKeyInterface = xmlreader.GetValueAsBool("Pipes", "keyinterface", true);
          m_bSound = xmlreader.GetValueAsBool("Pipes", "sound", true);
          m_bTimedGame = xmlreader.GetValueAsBool("Pipes", "timedgame", false);
          m_sGrid = xmlreader.GetValueAsString("Pipes", "grid", "");
          m_nScore = xmlreader.GetValueAsInt("Pipes", "score", 0);
          m_nStatus = xmlreader.GetValueAsInt("Pipes", "status", (int)GameStatus.Stopped );
          m_nTicks = xmlreader.GetValueAsInt("Pipes", "ticks", 0);
          m_nLevel = xmlreader.GetValueAsInt("Pipes", "level", 0);
          m_nMoves = xmlreader.GetValueAsInt("Pipes", "moves", 0);
          m_nMinMoves = xmlreader.GetValueAsInt("Pipes", "minmoves", 0);
        }
      }

      public void Save()
      {
        using (MediaPortal.Profile.Settings xmlwriter = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MyPipes.xml")))
        {
          xmlwriter.SetValue("Pipes", "highscore", m_nHighscore);
          xmlwriter.SetValueAsBool("Pipes", "keyinterface", m_bKeyInterface);
          xmlwriter.SetValueAsBool("Pipes", "sound", m_bSound);
          xmlwriter.SetValueAsBool("Pipes", "timedgame", m_bTimedGame);
          xmlwriter.SetValue("Pipes", "grid", m_sGrid);
          xmlwriter.SetValue("Pipes", "score", m_nScore);
          xmlwriter.SetValue("Pipes", "status", m_nStatus);
          xmlwriter.SetValue("Pipes", "ticks", m_nTicks);
          xmlwriter.SetValue("Pipes", "level", m_nLevel);
          xmlwriter.SetValue("Pipes", "moves", m_nMoves);
          xmlwriter.SetValue("Pipes", "minmoves", m_nMinMoves);
        }
      }
    }

    #endregion Serialization

    #region Init, Start Game & Next Level
    public PipesControl(int nParentID)
      : base(nParentID)
    {
      m_dtStartTime = System.DateTime.Now;  // store start time
      m_Settings.Load();
      if (m_Settings.Level == 0)
      {
          Score = 0;
          m_bSoundPlaying = false;
      }
      else
      {
          m_bSoundPlaying = false;
          m_dtStartTime = m_dtStartTime.AddTicks(0 - (m_Settings.Ticks * 10000));
          m_nLevel = m_Settings.Level;
          if (m_nLevel == 1)
          {
              grid.Init(3, 2);
              CalculateTimeLimit();
          }
          else
          {
              grid.Init(m_nLevel + 1, m_nLevel + 1);
              CalculateTimeLimit();
          }
          grid.LoadState(m_Settings.Grid, m_Settings.Moves, m_Settings.MinMoves, (GameStatus)m_Settings.Status);
          Score = m_Settings.Score;
      }

      m_ncCount = 0;
      m_nCursorTick = System.Environment.TickCount;
      GUIPropertyManager.SetProperty("#pipes_status", " ");
      GUIPropertyManager.SetProperty("#pipes_level", m_nLevel.ToString());
      GUIPropertyManager.SetProperty("#pipes_moves", grid.Moves.ToString() + " / " + grid.MinMoves.ToString());
    }


    public void Start(int m_dwWindowID)
    {
      m_bSoundPlaying = false;
      bool doStartNew = false;
      if (grid.Status == GameStatus.Lost || grid.Status == GameStatus.Stopped || m_nLevel == 1)
      {
          doStartNew = true;
      }
      else
      {
          GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow(
            (int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
          dlg.SetHeading("Start New Game");
          dlg.SetLine(1, "This will clear the current game and ");
          dlg.SetLine(2, "start over from level 1. Are you sure?");
          dlg.SetLine(3, System.String.Empty);
          dlg.DoModal(GUIWindowManager.ActiveWindow);
          doStartNew = (dlg.IsConfirmed);
      }

      if (doStartNew)
      {
          GUIControl.FocusControl(m_dwWindowID, GetID);
          GUIPropertyManager.SetProperty("#pipes_status", " ");
          m_dtStartTime = System.DateTime.Now;  // store start time
          m_nLevel = 1;
          GUIPropertyManager.SetProperty("#pipes_level", m_nLevel.ToString());
          grid.Init(3, 2);
          CalculateTimeLimit();
          m_ncCount = 0;
          m_nCursorTick = System.Environment.TickCount;
          GUIPropertyManager.SetProperty("#pipes_moves", grid.Moves.ToString() + " / " + grid.MinMoves.ToString());
          SaveGameState();
          LoadGraphics();
          AllocResources();
          Score = 0;
      }
    }

    private void NextLevel()
    {
      m_bSoundPlaying = false;
      GUIPropertyManager.SetProperty("#pipes_status", " ");
      m_dtStartTime = System.DateTime.Now;  // store start time
      m_nLevel++;
      GUIPropertyManager.SetProperty("#pipes_level", m_nLevel.ToString());
      grid.Init(m_nLevel + 1, m_nLevel + 1);
      CalculateTimeLimit();
      m_ncCount = 0;
      m_nCursorTick = System.Environment.TickCount;
      GUIPropertyManager.SetProperty("#pipes_moves", grid.Moves.ToString() + " / " + grid.MinMoves.ToString());
      SaveGameState();
      LoadGraphics();
      AllocResources();
    }
    #endregion

    #region Load Graphics Resources
    private void LoadGraphics()
    {
      m_nBoardWidth = this.Width;
      m_nBoardHeight = this.Height;

      m_nxScale = m_nBoardWidth / (grid.Columns + 1);
      m_nyScale = m_nBoardHeight / (grid.Rows + 1);
      m_nxScale = System.Math.Min(m_nxScale, m_nyScale);
      m_nyScale = m_nxScale;
      m_nBoardHeight = m_nyScale * grid.Rows;
      m_nBoardWidth = m_nxScale * grid.Columns;
      m_dwPosX = this._positionX;
      m_dwPosY = this._positionY;
      m_nxOffset = m_dwPosX + ((this.Width - (m_nxScale * grid.Columns)) / 2);
      m_nyOffset = m_dwPosY + ((this.Height - (m_nyScale * grid.Rows)) / 2);
      m_imgPipes = new GUIImage[32];

      for (int i = 0; i < 16; i++)
      {
        m_imgPipes[i] = new GUIImage(GetID, i + 10001, m_dwPosX, m_dwPosY, m_nxScale, m_nyScale, GUIGraphicsContext.Skin + @"\media\Pipes\pipe_red_" + i.ToString() + ".png", m_dwColorDiffuse);
        m_imgPipes[i + 16] = new GUIImage(GetID, i + 10011, m_dwPosX, m_dwPosY, m_nxScale, m_nyScale, GUIGraphicsContext.Skin + @"\media\Pipes\pipe_green_" + i.ToString() + ".png", m_dwColorDiffuse);
      }

      m_imgBackgrounds = new GUIImage[]
			{
				new GUIImage(GetID, 10041, m_dwPosX, m_dwPosY, this.Width, this.Height, GUIGraphicsContext.Skin + @"\media\Pipes\background.png", m_dwColorDiffuse),
				new GUIImage(GetID, 10042, m_dwPosX, m_dwPosY, this.Width, this.Height, GUIGraphicsContext.Skin + @"\media\Pipes\background_focus.png", m_dwColorDiffuse),
			};

      m_imgCursors = new GUIImage[]
			{
				new GUIImage(GetID, 10051, m_dwPosX, m_dwPosY, m_nxScale, m_nyScale, GUIGraphicsContext.Skin + @"\media\Pipes\cursor0.png", Color.Black),
				new GUIImage(GetID, 10052, m_dwPosX, m_dwPosY, m_nxScale, m_nyScale, GUIGraphicsContext.Skin + @"\media\Pipes\cursor1.png", Color.Black),
				new GUIImage(GetID, 10053, m_dwPosX, m_dwPosY, m_nxScale, m_nyScale, GUIGraphicsContext.Skin + @"\media\Pipes\cursor2.png", Color.Black),
				new GUIImage(GetID, 10054, m_dwPosX, m_dwPosY, m_nxScale, m_nyScale, GUIGraphicsContext.Skin + @"\media\Pipes\cursor3.png", Color.Black),
			};
    }

    #endregion

    #region Overrides

    public override void FinalizeConstruction()
    {
      base.FinalizeConstruction();
      LoadGraphics();
    }


    public override void AllocResources()
    {
      base.AllocResources();

      if (m_imgPipes != null)
      {
        foreach (GUIImage image in m_imgPipes)
        {
          image.AllocResources();
        }
      }


      if (m_imgBackgrounds != null)
      {
        foreach (GUIImage image in m_imgBackgrounds)
        {
          image.AllocResources();
        }
      }

      if (m_imgCursors != null)
      {
        foreach (GUIImage image in m_imgCursors)
        {
          image.AllocResources();
        }
      }
    }

    public override void OnAction(Action action)
    {
      if (grid.Status != GameStatus.Stopped)
      {
        switch (action.wID)
        {
          case Action.ActionType.ACTION_SELECT_ITEM:
          //case Action.ActionType.ACTION_KEY_PRESSED:
            if ((KeyInterface == true) && (grid.Status == GameStatus.Running))
            {
              grid.RotateCurrentPipe(true);
              GUIPropertyManager.SetProperty("#pipes_moves", grid.Moves.ToString() + " / " + grid.MinMoves.ToString());
              SaveGameState();
            }
            else if (grid.Status == GameStatus.Won)
            {
              NextLevel();
            }
            else 
            {
              base.OnAction(action);
            }
            break;

          case Action.ActionType.ACTION_MOUSE_CLICK:
            if (grid.Status == GameStatus.Running)
            {
              // calc the block where the mouse was clicked on
              int x = (int)((int)action.fAmount1 - m_nxOffset) / m_nxScale;
              int y = (int)((int)action.fAmount2 - m_nyOffset) / m_nyScale;
              if ((x > -1) & (x < grid.Columns) & (y > -1) & (y < grid.Rows))
              {
                grid.SetCursor(x, y);
                grid.RotateCurrentPipe(true);
                GUIPropertyManager.SetProperty("#pipes_moves", grid.Moves.ToString() + " / " + grid.MinMoves.ToString());
                SaveGameState();
              }
            }
            else if (grid.Status == GameStatus.Won)
            {
              NextLevel();
            }
            else
            {
              base.OnAction(action);
            }
            break;

          case Action.ActionType.ACTION_MOVE_UP:
            if (KeyInterface && grid.CursorY > 0) grid.MoveCursor(0, -1);
            break;
          case Action.ActionType.ACTION_MOVE_DOWN:
            if (KeyInterface && grid.CursorY < grid.Rows - 1) grid.MoveCursor(0, +1);
            break;
          case Action.ActionType.ACTION_MOVE_LEFT:
            if (KeyInterface && grid.CursorX > 0) grid.MoveCursor(-1, 0);
            else
              base.OnAction(action);
            break;
          case Action.ActionType.ACTION_MOVE_RIGHT:
            if (KeyInterface && grid.CursorX < grid.Columns - 1) grid.MoveCursor(1, 0);
            break;
          default:
            base.OnAction(action);
            break;
        }
      }
      else
      {
        base.OnAction(action);
      }
    }


    public override void Render(float timePassed)
    {
      RenderBackground(timePassed);

      if (grid.Status != GameStatus.Stopped)
      {
        // show timer only when game is running
        if (grid.Status < GameStatus.ShowLost)
        {
          System.TimeSpan ts;
          if (m_Settings.TimedGame)
          {
            System.DateTime dt = m_dtStartTime.Add(new System.TimeSpan(10000000 * (long)m_nTimeLimit + 9990000));
            ts = dt.Subtract(System.DateTime.Now);
            if (ts.Ticks <= 9990000)
            {
              grid.Status = GameStatus.ShowLost;
              SaveGameState();
            }
            GUIPropertyManager.SetProperty("#pipes_time", System.String.Format("{0:D2}:{1:D2}:{2:D2}", ts.Hours < 0 ? 0 : ts.Hours, ts.Minutes < 0 ? 0 : ts.Minutes, ts.Seconds < 0 ? 0 : ts.Seconds));
            // play "tick" sounds every 2 seconds in the last 10 seconds
            int t = (int)(ts.Ticks / 10000) - 1000;
            if ((!m_bSoundPlaying) && Sound && (
              (t > 9000 && t < 10000) ||
              (t > 7000 && t < 8000) ||
              (t > 5000 && t < 6000) ||
              (t > 3000 && t < 4000) ||
              (t > 1000 && t < 2000)
              ))
            {
              Utils.PlaySound("Pipes.Beep.wav", false, true);
              m_bSoundPlaying = true;
            }
            if ((m_bSoundPlaying) && (
              (t > 8000 && t < 9000) ||
              (t > 6000 && t < 7000) ||
              (t > 4000 && t < 5000) ||
              (t > 2000 && t < 3000) ||
              (t > 0 && t < 1000)
              ))
            {
                m_bSoundPlaying = false;
            }
          }
          else
          {
            ts = System.DateTime.Now.Subtract(m_dtStartTime);
            GUIPropertyManager.SetProperty("#pipes_time", " ");
          }
        }

        for (int i = 0; i < grid.Columns; i++)
        {
          int posX = m_nxOffset + (int)(i * m_nxScale);
          for (int j = 0; j < grid.Rows; j++)
          {
            int posY = m_nyOffset + (int)(j * m_nyScale);
            int ndx = grid.getPipe(i, j).connections;
            if (grid.getPipe(i, j).inConnectedSet) ndx += 16;

            if (m_imgPipes != null && m_imgPipes[ndx] != null)
            {
              m_imgPipes[ndx].SetPosition(posX, posY);
              m_imgPipes[ndx].Render(timePassed);
            }
          }

          switch (grid.Status)
          {
            case GameStatus.CalcBonus:
              if (Sound == true) Utils.PlaySound("Pipes.Won.wav", false, true);
              GUIPropertyManager.SetProperty("#pipes_status", CalculateBonus());
              grid.Status = GameStatus.AddBonus;
              SaveGameState();
              break;
            case GameStatus.AddBonus:
              if (m_nBonus == 0)
              {
                grid.Status = GameStatus.Won;
                if (Score > HighScore) { HighScore = Score; }
              }
              else
              {
                m_nBonus--;
                Score++;
              }
              break;
            case GameStatus.ShowLost:
              GUIPropertyManager.SetProperty("#pipes_status", "Game Over!");
              if (Sound == true) Utils.PlaySound("Pipes.GameOver.wav", false, true);
              grid.Status = GameStatus.Lost;
              break;
          }
          RenderCursor(timePassed);
        }
      }
    }

    #endregion

    #region Other Methods

    public void RenderBackground(float timePassed)
    {
      if (IsFocused)
      {
        m_imgBackgrounds[1].Render(timePassed);
      }
      else
      {
        m_imgBackgrounds[0].Render(timePassed);
      }
    }

    public void RenderCursor(float timePassed)
    {
      if ((KeyInterface) && (m_imgCursors != null))
      {
        int posX = m_nxOffset + (int)(grid.CursorX * m_nxScale);  //can be optimized
        int posY = m_nyOffset + (int)(grid.CursorY * m_nyScale);  //can be optimized
        m_imgCursors[m_ncCount].SetPosition(posX, posY);
        m_imgCursors[m_ncCount].Render(timePassed);
        if ((System.Environment.TickCount - m_nCursorTick) > m_nCursorDelay)
        {
          m_nCursorTick = System.Environment.TickCount;
          m_ncCount += 1;
          if (m_ncCount >= m_imgCursors.Length)
          {
            m_ncCount = 0;
          }
        }
      }
    }

    private void CalculateTimeLimit()
    {
      switch (m_nLevel)
      {
        case 1:
        case 2:
        case 3:
        case 4:
        case 5:
          m_nTimeLimit = (m_nLevel + 1) * 15;
          break;
        case 6:
        case 7:
        case 8:
          m_nTimeLimit = (m_nLevel - 2) * 30;
          break;
        case 9:
        case 10:
        case 11:
          m_nTimeLimit = (m_nLevel - 4) * 45;
          break;
        default:
          m_nTimeLimit = (m_nLevel - 6) * 60;
          break;
      }
    }

    private string CalculateBonus()
    {
      int movesBonus = 0;
      int extraMoves = grid.Rows - (grid.Moves - grid.MinMoves);
      if (extraMoves > 0)
      {
          movesBonus = extraMoves * extraMoves;
      }
      string strResult = System.String.Format("Solved!!! Bonus: {0}", movesBonus);

      int timeBonus = 0;
      if (m_Settings.TimedGame)
      {
        System.TimeSpan ts = System.DateTime.Now.Subtract(m_dtStartTime);
        int timePlayed = (int)ts.TotalSeconds;
        if (timePlayed < m_nTimeLimit)
        {
          timeBonus = (m_nTimeLimit - timePlayed);
        }
        strResult += System.String.Format(" + {0} = {1}", timeBonus, movesBonus + timeBonus);
      }

      m_nBonus = movesBonus + timeBonus;
      return strResult;
    }

    public void SaveGameState()
    {
      m_Settings.Grid = grid.GridString;
      m_Settings.Score = Score;
      m_Settings.Highscore = HighScore;
      m_Settings.Status = (int)grid.Status;
      m_Settings.Ticks = (int)((System.DateTime.Now.Ticks - m_dtStartTime.Ticks) / 10000);
      m_Settings.Level = m_nLevel;
      m_Settings.Moves = grid.Moves;
      m_Settings.MinMoves = grid.MinMoves;
      m_Settings.Save();
    }

    #endregion
  }
}
