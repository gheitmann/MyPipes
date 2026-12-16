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
  enum GameStatus
  {
    Stopped = 0,
    Running,
    ShowLost,
    Lost,
    CalcBonus,
    AddBonus,
    Won,
  }

  class PipeGrid
  {
    #region Private Variables
    private Pipe[,] pipes;
    private int cursorX, cursorY;
    private Random r = new Random(unchecked((int)DateTime.Now.Ticks));
    private Stack<Pipe> connectedPipes;
    private Stack<Pipe> toBeChecked;
    private int rows = 6;
    private int cols = 6;
    private GameStatus status = GameStatus.Stopped;
    private int moves;
    private int minMoves;
    private bool cursorMoved = true;
    #endregion

    #region Properties
    public GameStatus Status { get { return status; } set { status = value; } }
    public int Columns { get { return cols; } }
    public int Rows { get { return rows; } }
    public int CursorX { get { return cursorX; } }
    public int CursorY { get { return cursorY; } }
    public int Moves { get { return moves; } }
    public int MinMoves { get { return minMoves; } }
    public String GridString
    {
        get
        {
            String strGrid = "";
            foreach (Pipe p in pipes)
            {
                strGrid += p.State + " ";
            }
            return strGrid.Trim();
        }
        set
        {
            String[] arrGrid = value.Split(' ');
            foreach (String strPipe in arrGrid)
            {
                Pipe p = new Pipe(strPipe);
                pipes[p.x, p.y] = p;
            }
            checkConnections();
        }
    }
    #endregion

    #region Init
    public void Init(int numCols, int numRows)
    {
      cursorX = 0;
      cursorY = 0;
      initPipes(numCols, numRows);
      buildPipes();
      scramblePipes();
      checkConnections();
      status = GameStatus.Running;
    }
    #endregion

    #region Cursor Movement

    public void MoveCursor(int moveX, int moveY)
    {
      cursorX += moveX;
      cursorY += moveY;
      cursorMoved = true;
    }

    public void SetCursor(int newX, int newY)
    {
      if (newX != cursorX || newY != cursorY)
      {
        cursorMoved = true;
      }
      cursorX = newX;
      cursorY = newY;
    }

    #endregion

    #region Methods

    private void initPipes(int numCols, int numRows)
    {
      Pipe b;
      cols = numCols;
      rows = numRows;
      pipes = new Pipe[cols, rows];

      for (int x = 0; x < cols; ++x)
      {
        for (int y = 0; y < rows; ++y)
        {
          //noinspection ObjectAllocationInLoop
          b = pipes[x, y] = new Pipe();
          b.x = x;
          b.y = y;
        }
      }

      connectedPipes = new Stack<Pipe>();
      toBeChecked = new Stack<Pipe>();
      cursorMoved = true;
      moves = 0;
    }


    public Pipe getPipe(int x, int y)
    {
      if (x < 0 || x >= cols || y < 0 || y >= rows)
      {
        return null;
      }
      else
      {
        return pipes[x, y];
      }
    }


    private void buildPipes()
    {
      // Start with a random pipe segment
      List<Pipe> connected = new List<Pipe>();
      connected.Add(pipes[r.Next() % cols, r.Next() % rows]);

      // Loop while there are some unconnected pipes
      Pipe p, p2 = null;
      int direction, reverseDirection = 0;
      while (connected.Count < rows * cols)
      {
        p = connected[r.Next() % connected.Count];
        direction = 1 << (r.Next()) % 4;

        switch (direction)
        {
          case Pipe.CONN_UP:
            p2 = getPipe(p.x, p.y - 1);
            reverseDirection = Pipe.CONN_DOWN;
            break;
          case Pipe.CONN_DOWN:
            p2 = getPipe(p.x, p.y + 1);
            reverseDirection = Pipe.CONN_UP;
            break;
          case Pipe.CONN_LEFT:
            p2 = getPipe(p.x - 1, p.y);
            reverseDirection = Pipe.CONN_RIGHT;
            break;
          case Pipe.CONN_RIGHT:
            p2 = getPipe(p.x + 1, p.y);
            reverseDirection = Pipe.CONN_LEFT;
            break;
        }

        if (p2 != null && p2.connections == 0)
        {
          p.SetConnected(direction, true);
          p2.SetConnected(reverseDirection, true);
          connected.Add(p2);
        }
      }
    }


    private void scramblePipes()
    {
      Pipe p;
      int rotations;
      int CONN_HOR = Pipe.CONN_LEFT + Pipe.CONN_RIGHT;
      int CONN_VER = Pipe.CONN_UP + Pipe.CONN_DOWN;
      int CONN_ALL = CONN_HOR + CONN_VER;

      moves = 0;
      minMoves = 0;

      for (int x = 0; x < cols; ++x)
      {
        for (int y = 0; y < rows; ++y)
        {
          p = pipes[x, y];
          if (p.connections != CONN_ALL) // there's no point rotating a cross-shaped pipe...
          {
            rotations = (r.Next()) % 20;
            for (int i = 0; i < rotations; ++i)
            {
              p.Rotate(true);
            }
            if (rotations % 4 > 0) // a move is reqired for this pipe
            {
              // a move is reqired for this pipe
              if (!(((p.connections == CONN_HOR) || (p.connections == CONN_VER)) && (rotations % 2 == 0)))
              {
                minMoves++;
              }
            }
          }
        }
      }
    }


    public void checkConnections()
    {
      Pipe p, p2;
      int x, y;

      // Set all pipes to be disconnected
      while (connectedPipes.Count > 0)
      {
        connectedPipes.Pop().inConnectedSet = false;
      }

      p = pipes[cols / 2, rows / 2];
      connectedPipes.Push(p);
      toBeChecked.Push(p);
      p.inConnectedSet = true;

      while (toBeChecked.Count != 0)
      {
        p = toBeChecked.Pop();
        x = p.x;
        y = p.y;

        // Check which surrounding pipes are connected
        if (p.IsConnected(Pipe.CONN_UP))
        {
          p2 = getPipe(x, y - 1);
          if (p2 != null && p2.IsConnected(Pipe.CONN_DOWN) && !p2.inConnectedSet)
          {
            connectedPipes.Push(p2);
            toBeChecked.Push(p2);
            p2.inConnectedSet = true;
          }
        }

        if (p.IsConnected(Pipe.CONN_DOWN))
        {
          p2 = getPipe(x, y + 1);
          if (p2 != null && p2.IsConnected(Pipe.CONN_UP) && !p2.inConnectedSet)
          {
            connectedPipes.Push(p2);
            toBeChecked.Push(p2);
            p2.inConnectedSet = true;
          }
        }

        if (p.IsConnected(Pipe.CONN_LEFT))
        {
          p2 = getPipe(x - 1, y);
          if (p2 != null && p2.IsConnected(Pipe.CONN_RIGHT) && !p2.inConnectedSet)
          {
            connectedPipes.Push(p2);
            toBeChecked.Push(p2);
            p2.inConnectedSet = true;
          }
        }

        if (p.IsConnected(Pipe.CONN_RIGHT))
        {
          p2 = getPipe(x + 1, y);
          if (p2 != null && p2.IsConnected(Pipe.CONN_LEFT) && !p2.inConnectedSet)
          {
            connectedPipes.Push(p2);
            toBeChecked.Push(p2);
            p2.inConnectedSet = true;
          }
        }
      }

      if (connectedPipes.Count == (rows * cols))
      {
        // Winner!
        status = GameStatus.CalcBonus;
      }
    }


    public void RotateCurrentPipe(bool clockwise)
    {
      getPipe(cursorX, cursorY).Rotate(clockwise);
      if (cursorMoved)
      {
          cursorMoved = false;
          moves++;
      }
      checkConnections();
    }


    public void LoadState(String strGrid, int iMoves, int iMinMoves, GameStatus iStatus)
    {
        GridString = strGrid;
        moves = iMoves;
        minMoves = iMinMoves;
        status = iStatus;
    }



    #endregion
  }
}
