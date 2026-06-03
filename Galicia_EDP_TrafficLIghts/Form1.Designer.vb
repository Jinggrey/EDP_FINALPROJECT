<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    ' Timers for state machine and simulation ticks
    Friend WithEvents SignalEngineTimer As System.Windows.Forms.Timer
    Friend WithEvents PhysicsEngineTimer As System.Windows.Forms.Timer

    ' Main road track panels
    Friend WithEvents pnlRoadVertLeft As System.Windows.Forms.Panel
    Friend WithEvents pnlRoadVertRight As System.Windows.Forms.Panel
    Friend WithEvents pnlRoadHorizTop As System.Windows.Forms.Panel
    Friend WithEvents pnlRoadHorizBottom As System.Windows.Forms.Panel

    ' Invisible stop zone triggers (TL = Top-Left, TR = Top-Right, BL = Bottom-Left, BR = Bottom-Right)
    Friend StopZone_TL_North As System.Windows.Forms.Panel
    Friend StopZone_TL_South As System.Windows.Forms.Panel
    Friend StopZone_TL_West As System.Windows.Forms.Panel
    Friend StopZone_TL_East As System.Windows.Forms.Panel

    Friend StopZone_TR_North As System.Windows.Forms.Panel
    Friend StopZone_TR_South As System.Windows.Forms.Panel
    Friend StopZone_TR_West As System.Windows.Forms.Panel
    Friend StopZone_TR_East As System.Windows.Forms.Panel

    Friend StopZone_BL_North As System.Windows.Forms.Panel
    Friend StopZone_BL_South As System.Windows.Forms.Panel
    Friend StopZone_BL_West As System.Windows.Forms.Panel
    Friend StopZone_BL_East As System.Windows.Forms.Panel

    Friend StopZone_BR_North As System.Windows.Forms.Panel
    Friend StopZone_BR_South As System.Windows.Forms.Panel
    Friend StopZone_BR_West As System.Windows.Forms.Panel
    Friend StopZone_BR_East As System.Windows.Forms.Panel

    ' PictureBoxes displaying traffic light states (16 total)
    Friend SignalDisplay_TL_North As System.Windows.Forms.PictureBox
    Friend SignalDisplay_TL_South As System.Windows.Forms.PictureBox
    Friend SignalDisplay_TL_West As System.Windows.Forms.PictureBox
    Friend SignalDisplay_TL_East As System.Windows.Forms.PictureBox

    Friend SignalDisplay_TR_North As System.Windows.Forms.PictureBox
    Friend SignalDisplay_TR_South As System.Windows.Forms.PictureBox
    Friend SignalDisplay_TR_West As System.Windows.Forms.PictureBox
    Friend SignalDisplay_TR_East As System.Windows.Forms.PictureBox

    Friend SignalDisplay_BL_North As System.Windows.Forms.PictureBox
    Friend SignalDisplay_BL_South As System.Windows.Forms.PictureBox
    Friend SignalDisplay_BL_West As System.Windows.Forms.PictureBox
    Friend SignalDisplay_BL_East As System.Windows.Forms.PictureBox

    Friend SignalDisplay_BR_North As System.Windows.Forms.PictureBox
    Friend SignalDisplay_BR_South As System.Windows.Forms.PictureBox
    Friend SignalDisplay_BR_West As System.Windows.Forms.PictureBox
    Friend SignalDisplay_BR_East As System.Windows.Forms.PictureBox

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()

        ' Timers
        Me.SignalEngineTimer = New System.Windows.Forms.Timer(Me.components)
        Me.PhysicsEngineTimer = New System.Windows.Forms.Timer(Me.components)

        ' Road Panels
        Me.pnlRoadVertLeft = New System.Windows.Forms.Panel()
        Me.pnlRoadVertRight = New System.Windows.Forms.Panel()
        Me.pnlRoadHorizTop = New System.Windows.Forms.Panel()
        Me.pnlRoadHorizBottom = New System.Windows.Forms.Panel()

        ' Stop Zones (TL)
        Me.StopZone_TL_North = New System.Windows.Forms.Panel()
        Me.StopZone_TL_South = New System.Windows.Forms.Panel()
        Me.StopZone_TL_West = New System.Windows.Forms.Panel()
        Me.StopZone_TL_East = New System.Windows.Forms.Panel()

        ' Stop Zones (TR)
        Me.StopZone_TR_North = New System.Windows.Forms.Panel()
        Me.StopZone_TR_South = New System.Windows.Forms.Panel()
        Me.StopZone_TR_West = New System.Windows.Forms.Panel()
        Me.StopZone_TR_East = New System.Windows.Forms.Panel()

        ' Stop Zones (BL)
        Me.StopZone_BL_North = New System.Windows.Forms.Panel()
        Me.StopZone_BL_South = New System.Windows.Forms.Panel()
        Me.StopZone_BL_West = New System.Windows.Forms.Panel()
        Me.StopZone_BL_East = New System.Windows.Forms.Panel()

        ' Stop Zones (BR)
        Me.StopZone_BR_North = New System.Windows.Forms.Panel()
        Me.StopZone_BR_South = New System.Windows.Forms.Panel()
        Me.StopZone_BR_West = New System.Windows.Forms.Panel()
        Me.StopZone_BR_East = New System.Windows.Forms.Panel()

        ' Signal Displays (TL)
        Me.SignalDisplay_TL_North = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_TL_South = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_TL_West = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_TL_East = New System.Windows.Forms.PictureBox()

        ' Signal Displays (TR)
        Me.SignalDisplay_TR_North = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_TR_South = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_TR_West = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_TR_East = New System.Windows.Forms.PictureBox()

        ' Signal Displays (BL)
        Me.SignalDisplay_BL_North = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_BL_South = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_BL_West = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_BL_East = New System.Windows.Forms.PictureBox()

        ' Signal Displays (BR)
        Me.SignalDisplay_BR_North = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_BR_South = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_BR_West = New System.Windows.Forms.PictureBox()
        Me.SignalDisplay_BR_East = New System.Windows.Forms.PictureBox()

        CType(Me.SignalDisplay_TL_North, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_TL_South, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_TL_West, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_TL_East, System.ComponentModel.ISupportInitialize).BeginInit()

        CType(Me.SignalDisplay_TR_North, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_TR_South, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_TR_West, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_TR_East, System.ComponentModel.ISupportInitialize).BeginInit()

        CType(Me.SignalDisplay_BL_North, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_BL_South, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_BL_West, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_BL_East, System.ComponentModel.ISupportInitialize).BeginInit()

        CType(Me.SignalDisplay_BR_North, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_BR_South, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_BR_West, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SignalDisplay_BR_East, System.ComponentModel.ISupportInitialize).BeginInit()

        Me.SuspendLayout()

        '
        ' SignalEngineTimer
        '
        Me.SignalEngineTimer.Interval = 1000
        '
        ' PhysicsEngineTimer
        '
        Me.PhysicsEngineTimer.Interval = 50

        '
        ' pnlRoadVertLeft
        '
        Me.pnlRoadVertLeft.BackColor = System.Drawing.Color.FromArgb(38, 41, 48)
        Me.pnlRoadVertLeft.Location = New System.Drawing.Point(350, 0)
        Me.pnlRoadVertLeft.Name = "pnlRoadVertLeft"
        Me.pnlRoadVertLeft.Size = New System.Drawing.Size(90, 800)

        '
        ' pnlRoadVertRight
        '
        Me.pnlRoadVertRight.BackColor = System.Drawing.Color.FromArgb(38, 41, 48)
        Me.pnlRoadVertRight.Location = New System.Drawing.Point(810, 0)
        Me.pnlRoadVertRight.Name = "pnlRoadVertRight"
        Me.pnlRoadVertRight.Size = New System.Drawing.Size(90, 800)

        '
        ' pnlRoadHorizTop
        '
        Me.pnlRoadHorizTop.BackColor = System.Drawing.Color.FromArgb(38, 41, 48)
        Me.pnlRoadHorizTop.Location = New System.Drawing.Point(0, 180)
        Me.pnlRoadHorizTop.Name = "pnlRoadHorizTop"
        Me.pnlRoadHorizTop.Size = New System.Drawing.Size(1250, 98)

        '
        ' pnlRoadHorizBottom
        '
        Me.pnlRoadHorizBottom.BackColor = System.Drawing.Color.FromArgb(38, 41, 48)
        Me.pnlRoadHorizBottom.Location = New System.Drawing.Point(0, 500)
        Me.pnlRoadHorizBottom.Name = "pnlRoadHorizBottom"
        Me.pnlRoadHorizBottom.Size = New System.Drawing.Size(1250, 98)

        '
        ' Stop Zones (TL)
        '
        Me.StopZone_TL_North.Location = New System.Drawing.Point(350, 150)
        Me.StopZone_TL_North.Name = "StopZone_TL_North"
        Me.StopZone_TL_North.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_TL_North.Visible = False

        Me.StopZone_TL_South.Location = New System.Drawing.Point(395, 303)
        Me.StopZone_TL_South.Name = "StopZone_TL_South"
        Me.StopZone_TL_South.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_TL_South.Visible = False

        Me.StopZone_TL_West.Location = New System.Drawing.Point(320, 229)
        Me.StopZone_TL_West.Name = "StopZone_TL_West"
        Me.StopZone_TL_West.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_TL_West.Visible = False

        Me.StopZone_TL_East.Location = New System.Drawing.Point(465, 180)
        Me.StopZone_TL_East.Name = "StopZone_TL_East"
        Me.StopZone_TL_East.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_TL_East.Visible = False

        '
        ' Stop Zones (TR)
        '
        Me.StopZone_TR_North.Location = New System.Drawing.Point(810, 150)
        Me.StopZone_TR_North.Name = "StopZone_TR_North"
        Me.StopZone_TR_North.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_TR_North.Visible = False

        Me.StopZone_TR_South.Location = New System.Drawing.Point(855, 303)
        Me.StopZone_TR_South.Name = "StopZone_TR_South"
        Me.StopZone_TR_South.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_TR_South.Visible = False

        Me.StopZone_TR_West.Location = New System.Drawing.Point(780, 229)
        Me.StopZone_TR_West.Name = "StopZone_TR_West"
        Me.StopZone_TR_West.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_TR_West.Visible = False

        Me.StopZone_TR_East.Location = New System.Drawing.Point(925, 180)
        Me.StopZone_TR_East.Name = "StopZone_TR_East"
        Me.StopZone_TR_East.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_TR_East.Visible = False

        '
        ' Stop Zones (BL)
        '
        Me.StopZone_BL_North.Location = New System.Drawing.Point(350, 470)
        Me.StopZone_BL_North.Name = "StopZone_BL_North"
        Me.StopZone_BL_North.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_BL_North.Visible = False

        Me.StopZone_BL_South.Location = New System.Drawing.Point(395, 623)
        Me.StopZone_BL_South.Name = "StopZone_BL_South"
        Me.StopZone_BL_South.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_BL_South.Visible = False

        Me.StopZone_BL_West.Location = New System.Drawing.Point(320, 549)
        Me.StopZone_BL_West.Name = "StopZone_BL_West"
        Me.StopZone_BL_West.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_BL_West.Visible = False

        Me.StopZone_BL_East.Location = New System.Drawing.Point(465, 500)
        Me.StopZone_BL_East.Name = "StopZone_BL_East"
        Me.StopZone_BL_East.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_BL_East.Visible = False

        '
        ' Stop Zones (BR)
        '
        Me.StopZone_BR_North.Location = New System.Drawing.Point(810, 470)
        Me.StopZone_BR_North.Name = "StopZone_BR_North"
        Me.StopZone_BR_North.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_BR_North.Visible = False

        Me.StopZone_BR_South.Location = New System.Drawing.Point(855, 623)
        Me.StopZone_BR_South.Name = "StopZone_BR_South"
        Me.StopZone_BR_South.Size = New System.Drawing.Size(45, 5)
        Me.StopZone_BR_South.Visible = False

        Me.StopZone_BR_West.Location = New System.Drawing.Point(780, 549)
        Me.StopZone_BR_West.Name = "StopZone_BR_West"
        Me.StopZone_BR_West.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_BR_West.Visible = False

        Me.StopZone_BR_East.Location = New System.Drawing.Point(925, 500)
        Me.StopZone_BR_East.Name = "StopZone_BR_East"
        Me.StopZone_BR_East.Size = New System.Drawing.Size(5, 49)
        Me.StopZone_BR_East.Visible = False

        '
        ' Signal Displays (TL)
        '
        Me.SignalDisplay_TL_North.Location = New System.Drawing.Point(315, 80)
        Me.SignalDisplay_TL_North.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TL_North.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_TL_South.Location = New System.Drawing.Point(445, 298)
        Me.SignalDisplay_TL_South.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TL_South.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_TL_West.Location = New System.Drawing.Point(315, 298)
        Me.SignalDisplay_TL_West.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TL_West.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_TL_East.Location = New System.Drawing.Point(445, 80)
        Me.SignalDisplay_TL_East.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TL_East.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        '
        ' Signal Displays (TR)
        '
        Me.SignalDisplay_TR_North.Location = New System.Drawing.Point(775, 80)
        Me.SignalDisplay_TR_North.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TR_North.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_TR_South.Location = New System.Drawing.Point(905, 298)
        Me.SignalDisplay_TR_South.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TR_South.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_TR_West.Location = New System.Drawing.Point(775, 298)
        Me.SignalDisplay_TR_West.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TR_West.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_TR_East.Location = New System.Drawing.Point(905, 80)
        Me.SignalDisplay_TR_East.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_TR_East.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        '
        ' Signal Displays (BL)
        '
        Me.SignalDisplay_BL_North.Location = New System.Drawing.Point(315, 400)
        Me.SignalDisplay_BL_North.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BL_North.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_BL_South.Location = New System.Drawing.Point(445, 618)
        Me.SignalDisplay_BL_South.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BL_South.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_BL_West.Location = New System.Drawing.Point(315, 618)
        Me.SignalDisplay_BL_West.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BL_West.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_BL_East.Location = New System.Drawing.Point(445, 400)
        Me.SignalDisplay_BL_East.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BL_East.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        '
        ' Signal Displays (BR)
        '
        Me.SignalDisplay_BR_North.Location = New System.Drawing.Point(775, 400)
        Me.SignalDisplay_BR_North.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BR_North.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_BR_South.Location = New System.Drawing.Point(905, 618)
        Me.SignalDisplay_BR_South.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BR_South.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_BR_West.Location = New System.Drawing.Point(775, 618)
        Me.SignalDisplay_BR_West.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BR_West.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        Me.SignalDisplay_BR_East.Location = New System.Drawing.Point(905, 400)
        Me.SignalDisplay_BR_East.Size = New System.Drawing.Size(30, 80)
        Me.SignalDisplay_BR_East.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage

        '
        ' Form1 (Main Simulation Form)
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(15, 35, 20) ' Modern deep evergreen grass
        Me.ClientSize = New System.Drawing.Size(1250, 800)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Galicia EDP Smart Grid Traffic Control Simulation"

        ' Add Stop Zones to Form
        Me.Controls.Add(Me.StopZone_TL_North)
        Me.Controls.Add(Me.StopZone_TL_South)
        Me.Controls.Add(Me.StopZone_TL_West)
        Me.Controls.Add(Me.StopZone_TL_East)

        Me.Controls.Add(Me.StopZone_TR_North)
        Me.Controls.Add(Me.StopZone_TR_South)
        Me.Controls.Add(Me.StopZone_TR_West)
        Me.Controls.Add(Me.StopZone_TR_East)

        Me.Controls.Add(Me.StopZone_BL_North)
        Me.Controls.Add(Me.StopZone_BL_South)
        Me.Controls.Add(Me.StopZone_BL_West)
        Me.Controls.Add(Me.StopZone_BL_East)

        Me.Controls.Add(Me.StopZone_BR_North)
        Me.Controls.Add(Me.StopZone_BR_South)
        Me.Controls.Add(Me.StopZone_BR_West)
        Me.Controls.Add(Me.StopZone_BR_East)

        ' Add Traffic Signal PictureBoxes to Form
        Me.Controls.Add(Me.SignalDisplay_TL_North)
        Me.Controls.Add(Me.SignalDisplay_TL_South)
        Me.Controls.Add(Me.SignalDisplay_TL_West)
        Me.Controls.Add(Me.SignalDisplay_TL_East)

        Me.Controls.Add(Me.SignalDisplay_TR_North)
        Me.Controls.Add(Me.SignalDisplay_TR_South)
        Me.Controls.Add(Me.SignalDisplay_TR_West)
        Me.Controls.Add(Me.SignalDisplay_TR_East)

        Me.Controls.Add(Me.SignalDisplay_BL_North)
        Me.Controls.Add(Me.SignalDisplay_BL_South)
        Me.Controls.Add(Me.SignalDisplay_BL_West)
        Me.Controls.Add(Me.SignalDisplay_BL_East)

        Me.Controls.Add(Me.SignalDisplay_BR_North)
        Me.Controls.Add(Me.SignalDisplay_BR_South)
        Me.Controls.Add(Me.SignalDisplay_BR_West)
        Me.Controls.Add(Me.SignalDisplay_BR_East)

        ' Add Road Panels to Form (Roads are in the background)
        Me.Controls.Add(Me.pnlRoadVertLeft)
        Me.Controls.Add(Me.pnlRoadVertRight)
        Me.Controls.Add(Me.pnlRoadHorizTop)
        Me.Controls.Add(Me.pnlRoadHorizBottom)

        CType(Me.SignalDisplay_TL_North, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_TL_South, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_TL_West, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_TL_East, System.ComponentModel.ISupportInitialize).EndInit()

        CType(Me.SignalDisplay_TR_North, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_TR_South, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_TR_West, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_TR_East, System.ComponentModel.ISupportInitialize).EndInit()

        CType(Me.SignalDisplay_BL_North, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_BL_South, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_BL_West, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_BL_East, System.ComponentModel.ISupportInitialize).EndInit()

        CType(Me.SignalDisplay_BR_North, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_BR_South, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_BR_West, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SignalDisplay_BR_East, System.ComponentModel.ISupportInitialize).EndInit()

        Me.ResumeLayout(False)
    End Sub

End Class
