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
using System.Collections.Generic;
using System.Text;

namespace MyPipes
{
  class Pipe
  {
    #region Consts
    public const int CONN_UP = 1;
    public const int CONN_RIGHT = 2;
    public const int CONN_DOWN = 4;
    public const int CONN_LEFT = 8;
    public const int CONN_OVERFLOW = 16;
    #endregion

    #region Member Variables
    private int m_connections;
    private bool m_inConnectedSet;
    private int m_x, m_y;
    #endregion

    #region Properties
    public int connections { get { return m_connections; } set { m_connections = value; } }
    public bool inConnectedSet { get { return m_inConnectedSet; } set { m_inConnectedSet = value; } }
    public int x { get { return m_x; } set { m_x = value; } }
    public int y { get { return m_y; } set { m_y = value; } }
    public string State
    {
      get { return String.Format("{0:X2}{1:X2}{2:X1}", m_x, m_y, m_connections); }
      set
      {
        m_x = Convert.ToInt32(value.Substring(0, 2), 16);
        m_y = Convert.ToInt32(value.Substring(2, 2), 16);
        m_connections = Convert.ToInt32(value.Substring(4, 1), 16);
        m_inConnectedSet = false;
      }
    }
    #endregion

    #region Init
    public Pipe()
    {
      m_x = 0;
      m_y = 0;
      m_connections = 0;
      m_inConnectedSet = false;
    }

    public Pipe(string strState)
    {
      State = strState;
    }
    #endregion

    #region Methods

    public void SetConnected(int dir, bool connected)
    {
      if (connected)
      {
        m_connections |= dir;
      }
      else
      {
        m_connections &= (~dir);
      }
    }


    public bool IsConnected(int dir)
    {
      return (m_connections & dir) == dir;
    }


    public void Rotate(bool clockwise)
    {
      if (clockwise)
      {
        m_connections <<= 1;
        // Handle bit overshifting
        if (IsConnected(CONN_OVERFLOW))
        {
          SetConnected(CONN_OVERFLOW, false);
          SetConnected(CONN_UP, true);
        }
      }
      else
      {
        // Handle bit overshifting
        if (IsConnected(CONN_UP))
        {
          SetConnected(CONN_OVERFLOW, true);
        }
        m_connections >>= 1;
      }
    }


    #endregion

  }
}
