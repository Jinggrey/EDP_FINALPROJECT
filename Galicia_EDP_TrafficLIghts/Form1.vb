Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO

Public Class Form1

    ' Active vehicle representation
    Private Class CarSim
        Public Property Box As PictureBox
        Public Property Direction As String ' "EB" (Eastbound), "WB" (Westbound), "NB" (Northbound), "SB" (Southbound)
        Public Property Speed As Integer = 5
        Public Property TargetStopLines As New List(Of Panel)
    End Class

    ' Traffic Light State definitions
    Private Enum SignalState
        Red
        Yellow
        Green
    End Enum

    ' Global state variables
    Private cycleTickCount As Integer = 0
    Private tlStateNS As SignalState = SignalState.Green
    Private tlStateEW As SignalState = SignalState.Red

    ' Static signal images
    Private imgRed As Image
    Private imgYellow As Image
    Private imgGreen As Image
    Private imgOff As Image

    ' Active car list
    Private activeCars As New List(Of CarSim)()

    ' --- Form Load Event Handlers ---
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Check/generate modern GDI+ PNG sprites
        GenerateAssets()

        ' 2. Load generated sprites into memory
        Dim resDir As String = Path.Combine(Application.StartupPath, "Resources")
        imgRed = Image.FromFile(Path.Combine(resDir, "red.png"))
        imgYellow = Image.FromFile(Path.Combine(resDir, "yellow.png"))
        imgGreen = Image.FromFile(Path.Combine(resDir, "green.png"))
        imgOff = Image.FromFile(Path.Combine(resDir, "off.png"))

        ' 3. Initialize current traffic light states
        UpdateSignalStates()

        ' 4. Generate 3D-raised zebra crossings programmatically
        InitializeCrosswalks()

        ' 5. Programmatically create and position simulation vehicles
        InitializeCars()

        ' 6. Launch Timers
        SignalEngineTimer.Start()
        PhysicsEngineTimer.Start()
    End Sub

    ' Clean up loaded assets upon exiting form to prevent GDI resource leaks
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        MyBase.OnFormClosed(e)
        
        If imgRed IsNot Nothing Then imgRed.Dispose()
        If imgYellow IsNot Nothing Then imgYellow.Dispose()
        If imgGreen IsNot Nothing Then imgGreen.Dispose()
        If imgOff IsNot Nothing Then imgOff.Dispose()

        For Each car In activeCars
            If car.Box IsNot Nothing AndAlso car.Box.Image IsNot Nothing Then
                car.Box.Image.Dispose()
            End If
        Next
    End Sub

    ' --- Automatic GDI+ Asset Generator ---
    Private Sub GenerateAssets()
        Dim resDir As String = Path.Combine(Application.StartupPath, "Resources")
        If Not Directory.Exists(resDir) Then
            Directory.CreateDirectory(resDir)
        End If

        ' Traffic light frames (Size 30x80)
        DrawTrafficLight(Path.Combine(resDir, "off.png"), -1)
        DrawTrafficLight(Path.Combine(resDir, "red.png"), 0)
        DrawTrafficLight(Path.Combine(resDir, "yellow.png"), 1)
        DrawTrafficLight(Path.Combine(resDir, "green.png"), 2)

        ' Horizontal Car Sprites (Size 45x22)
        DrawCarHorizontal(Path.Combine(resDir, "car_eb_red.png"), Color.FromArgb(220, 30, 30), "EB")
        DrawCarHorizontal(Path.Combine(resDir, "car_eb_orange.png"), Color.FromArgb(240, 110, 20), "EB")
        DrawCarHorizontal(Path.Combine(resDir, "car_wb_blue.png"), Color.FromArgb(30, 100, 220), "WB")
        DrawCarHorizontal(Path.Combine(resDir, "car_wb_teal.png"), Color.FromArgb(20, 180, 180), "WB")

        ' Vertical Car Sprites (Size 22x45)
        DrawCarVertical(Path.Combine(resDir, "car_sb_yellow.png"), Color.FromArgb(220, 200, 20), "SB")
        DrawCarVertical(Path.Combine(resDir, "car_sb_green.png"), Color.FromArgb(30, 160, 60), "SB")
        DrawCarVertical(Path.Combine(resDir, "car_nb_purple.png"), Color.FromArgb(140, 40, 200), "NB")
        DrawCarVertical(Path.Combine(resDir, "car_nb_white.png"), Color.FromArgb(240, 240, 240), "NB")
    End Sub

    ' GDI+ Traffic light drawing subroutine
    Private Sub DrawTrafficLight(filePath As String, activeLightIndex As Integer)
        Using bmp As New Bitmap(30, 80)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.Clear(Color.Transparent)

                ' Draw sleek rounded dark housing
                Using housingBrush As New SolidBrush(Color.FromArgb(32, 35, 42))
                    g.FillPath(housingBrush, GetRoundedRectPath(New Rectangle(0, 0, 30, 80), 6))
                End Using

                ' Sleek light-grey border frame
                Using borderPen As New Pen(Color.FromArgb(90, 95, 105), 2)
                    g.DrawPath(borderPen, GetRoundedRectPath(New Rectangle(1, 1, 28, 78), 5))
                End Using

                Dim lensDiam As Integer = 18
                Dim lensX As Integer = (30 - lensDiam) \ 2
                Dim redY As Integer = 8
                Dim yellowY As Integer = 31
                Dim greenY As Integer = 54

                ' Draw Red Lens
                Dim rColor As Color = If(activeLightIndex = 0, Color.FromArgb(255, 30, 30), Color.FromArgb(70, 10, 10))
                Using b As New SolidBrush(rColor)
                    g.FillEllipse(b, lensX, redY, lensDiam, lensDiam)
                End Using
                If activeLightIndex = 0 Then
                    Using glowPen As New Pen(Color.FromArgb(120, 255, 30, 30), 2)
                        g.DrawEllipse(glowPen, lensX - 1, redY - 1, lensDiam + 2, lensDiam + 2)
                    End Using
                End If
                ' Lens reflection flare
                Using flareBrush As New SolidBrush(Color.FromArgb(80, 255, 255, 255))
                    g.FillEllipse(flareBrush, lensX + 3, redY + 3, 5, 3)
                End Using

                ' Draw Yellow Lens
                Dim yColor As Color = If(activeLightIndex = 1, Color.FromArgb(255, 200, 0), Color.FromArgb(70, 50, 0))
                Using b As New SolidBrush(yColor)
                    g.FillEllipse(b, lensX, yellowY, lensDiam, lensDiam)
                End Using
                If activeLightIndex = 1 Then
                    Using glowPen As New Pen(Color.FromArgb(120, 255, 200, 0), 2)
                        g.DrawEllipse(glowPen, lensX - 1, yellowY - 1, lensDiam + 2, lensDiam + 2)
                    End Using
                End If
                Using flareBrush As New SolidBrush(Color.FromArgb(80, 255, 255, 255))
                    g.FillEllipse(flareBrush, lensX + 3, yellowY + 3, 5, 3)
                End Using

                ' Draw Green Lens
                Dim gColor As Color = If(activeLightIndex = 2, Color.FromArgb(0, 225, 100), Color.FromArgb(0, 60, 20))
                Using b As New SolidBrush(gColor)
                    g.FillEllipse(b, lensX, greenY, lensDiam, lensDiam)
                End Using
                If activeLightIndex = 2 Then
                    Using glowPen As New Pen(Color.FromArgb(120, 0, 225, 100), 2)
                        g.DrawEllipse(glowPen, lensX - 1, greenY - 1, lensDiam + 2, lensDiam + 2)
                    End Using
                End If
                Using flareBrush As New SolidBrush(Color.FromArgb(80, 255, 255, 255))
                    g.FillEllipse(flareBrush, lensX + 3, greenY + 3, 5, 3)
                End Using
            End Using
            bmp.Save(filePath, ImageFormat.Png)
        End Using
    End Sub

    ' GDI+ Horizontal Car Drawing (Red, Orange, Blue, Teal)
    Private Sub DrawCarHorizontal(filePath As String, bodyColor As Color, direction As String)
        Using bmp As New Bitmap(45, 22)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.Clear(Color.FromArgb(38, 41, 48)) ' Blend with road charcoal

                ' Draw 4 black tires on top/bottom sides
                Using tireBrush As New SolidBrush(Color.FromArgb(20, 20, 20))
                    g.FillRectangle(tireBrush, 7, 0, 8, 3)
                    g.FillRectangle(tireBrush, 30, 0, 8, 3)
                    g.FillRectangle(tireBrush, 7, 19, 8, 3)
                    g.FillRectangle(tireBrush, 30, 19, 8, 3)
                End Using

                ' Draw main sleek body shell
                Using bodyBrush As New SolidBrush(bodyColor)
                    g.FillPath(bodyBrush, GetRoundedRectPath(New Rectangle(3, 2, 39, 18), 4))
                End Using

                ' Windshield & Cabin Side Windows
                Using glassBrush As New SolidBrush(Color.FromArgb(170, 220, 240))
                    If direction = "EB" Then
                        ' Windshield (front right)
                        g.FillRectangle(glassBrush, 28, 5, 5, 12)
                        ' Side glass
                        g.FillRectangle(glassBrush, 16, 4, 10, 2)
                        g.FillRectangle(glassBrush, 16, 16, 10, 2)
                        ' Rear glass
                        g.FillRectangle(glassBrush, 12, 6, 3, 10)
                    Else
                        ' Windshield (front left)
                        g.FillRectangle(glassBrush, 12, 5, 5, 12)
                        ' Side glass
                        g.FillRectangle(glassBrush, 19, 4, 10, 2)
                        g.FillRectangle(glassBrush, 19, 16, 10, 2)
                        ' Rear glass
                        g.FillRectangle(glassBrush, 30, 6, 3, 10)
                    End If
                End Using

                ' Front Headlights (Yellow glow)
                Using lightBrush As New SolidBrush(Color.FromArgb(255, 230, 100))
                    If direction = "EB" Then
                        g.FillRectangle(lightBrush, 41, 3, 2, 3)
                        g.FillRectangle(lightBrush, 41, 16, 2, 3)
                    Else
                        g.FillRectangle(lightBrush, 2, 3, 2, 3)
                        g.FillRectangle(lightBrush, 2, 16, 2, 3)
                    End If
                End Using

                ' Rear Taillights (Red taillights)
                Using tailBrush As New SolidBrush(Color.FromArgb(230, 20, 20))
                    If direction = "EB" Then
                        g.FillRectangle(tailBrush, 2, 4, 1, 3)
                        g.FillRectangle(tailBrush, 2, 15, 1, 3)
                    Else
                        g.FillRectangle(tailBrush, 42, 4, 1, 3)
                        g.FillRectangle(tailBrush, 42, 15, 1, 3)
                    End If
                End Using
            End Using
            bmp.Save(filePath, ImageFormat.Png)
        End Using
    End Sub

    ' GDI+ Vertical Car Drawing (Yellow, Green, Purple, White)
    Private Sub DrawCarVertical(filePath As String, bodyColor As Color, direction As String)
        Using bmp As New Bitmap(22, 45)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.Clear(Color.FromArgb(38, 41, 48))

                ' Draw 4 black tires on left/right sides
                Using tireBrush As New SolidBrush(Color.FromArgb(20, 20, 20))
                    g.FillRectangle(tireBrush, 0, 7, 3, 8)
                    g.FillRectangle(tireBrush, 0, 30, 3, 8)
                    g.FillRectangle(tireBrush, 19, 7, 3, 8)
                    g.FillRectangle(tireBrush, 19, 30, 3, 8)
                End Using

                ' Draw body shell
                Using bodyBrush As New SolidBrush(bodyColor)
                    g.FillPath(bodyBrush, GetRoundedRectPath(New Rectangle(2, 3, 18, 39), 4))
                End Using

                ' Cabin Windows
                Using glassBrush As New SolidBrush(Color.FromArgb(170, 220, 240))
                    If direction = "SB" Then
                        ' Windshield (front bottom)
                        g.FillRectangle(glassBrush, 5, 28, 12, 5)
                        ' Side glass
                        g.FillRectangle(glassBrush, 4, 16, 2, 10)
                        g.FillRectangle(glassBrush, 16, 16, 2, 10)
                        ' Rear glass
                        g.FillRectangle(glassBrush, 6, 12, 10, 3)
                    Else
                        ' Windshield (front top)
                        g.FillRectangle(glassBrush, 5, 12, 12, 5)
                        ' Side glass
                        g.FillRectangle(glassBrush, 4, 19, 2, 10)
                        g.FillRectangle(glassBrush, 16, 19, 2, 10)
                        ' Rear glass
                        g.FillRectangle(glassBrush, 6, 30, 10, 3)
                    End If
                End Using

                ' Front Headlights (Yellow)
                Using lightBrush As New SolidBrush(Color.FromArgb(255, 230, 100))
                    If direction = "SB" Then
                        g.FillRectangle(lightBrush, 3, 41, 3, 2)
                        g.FillRectangle(lightBrush, 16, 41, 3, 2)
                    Else
                        g.FillRectangle(lightBrush, 3, 2, 3, 2)
                        g.FillRectangle(lightBrush, 16, 2, 3, 2)
                    End If
                End Using

                ' Rear Taillights (Red)
                Using tailBrush As New SolidBrush(Color.FromArgb(230, 20, 20))
                    If direction = "SB" Then
                        g.FillRectangle(tailBrush, 4, 2, 3, 1)
                        g.FillRectangle(tailBrush, 15, 2, 3, 1)
                    Else
                        g.FillRectangle(tailBrush, 4, 42, 3, 1)
                        g.FillRectangle(tailBrush, 15, 42, 3, 1)
                    End If
                End Using
            End Using
            bmp.Save(filePath, ImageFormat.Png)
        End Using
    End Sub

    ' Helper to build path with rounded corners
    Private Function GetRoundedRectPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim diam As Integer = radius * 2
        path.AddArc(rect.X, rect.Y, diam, diam, 180, 90)
        path.AddArc(rect.Right - diam, rect.Y, diam, diam, 270, 90)
        path.AddArc(rect.Right - diam, rect.Bottom - diam, diam, diam, 0, 90)
        path.AddArc(rect.X, rect.Bottom - diam, diam, diam, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    ' --- Custom Painting of Roads (Handles breaks at intersections) ---
    Private Sub PaintVerticalRoad(sender As Object, e As PaintEventArgs) Handles pnlRoadVertLeft.Paint, pnlRoadVertRight.Paint
        Dim pnl As Panel = CType(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim curbColor As Color = Color.FromArgb(180, 185, 190)
        Dim centerColor As Color = Color.FromArgb(235, 172, 38)

        ' Paint only on segments that do NOT intersect with horizontal roads
        Dim segments As New List(Of (YStart As Integer, YEnd As Integer)) From {
            (0, 180),
            (278, 500),
            (598, 800)
        }

        Using curbPen As New Pen(curbColor, 4)
            Using yellowPen As New Pen(centerColor, 3)
                yellowPen.DashPattern = New Single() {8, 12}
                
                For Each seg In segments
                    ' Left Curb
                    g.DrawLine(curbPen, 2, seg.YStart, 2, seg.YEnd)
                    ' Right Curb
                    g.DrawLine(curbPen, pnl.Width - 2, seg.YStart, pnl.Width - 2, seg.YEnd)
                    ' Yellow center line
                    g.DrawLine(yellowPen, pnl.Width \ 2, seg.YStart, pnl.Width \ 2, seg.YEnd)
                Next
            End Using
        End Using
    End Sub

    Private Sub PaintHorizontalRoad(sender As Object, e As PaintEventArgs) Handles pnlRoadHorizTop.Paint, pnlRoadHorizBottom.Paint
        Dim pnl As Panel = CType(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim curbColor As Color = Color.FromArgb(180, 185, 190)
        Dim centerColor As Color = Color.FromArgb(235, 172, 38)

        ' Paint only on segments that do NOT intersect with vertical roads
        Dim segments As New List(Of (XStart As Integer, XEnd As Integer)) From {
            (0, 350),
            (440, 810),
            (900, 1250)
        }

        Using curbPen As New Pen(curbColor, 4)
            Using yellowPen As New Pen(centerColor, 3)
                yellowPen.DashPattern = New Single() {8, 12}
                
                For Each seg In segments
                    ' Top Curb
                    g.DrawLine(curbPen, seg.XStart, 2, seg.XEnd, 2)
                    ' Bottom Curb
                    g.DrawLine(curbPen, seg.XStart, pnl.Height - 2, seg.XEnd, pnl.Height - 2)
                    ' Yellow center line
                    g.DrawLine(yellowPen, seg.XStart, pnl.Height \ 2, seg.XEnd, pnl.Height \ 2)
                Next
            End Using
        End Using
    End Sub

    ' --- Programmatic Crosswalk Generator ---
    Private Sub InitializeCrosswalks()
        Dim crosswalkList As New List(Of (Loc As Point, Sz As Size, IsVert As Boolean))()

        ' Top-Left Intersections
        crosswalkList.Add((New Point(350, 160), New Size(90, 15), True))
        crosswalkList.Add((New Point(350, 283), New Size(90, 15), True))
        crosswalkList.Add((New Point(330, 180), New Size(15, 98), False))
        crosswalkList.Add((New Point(445, 180), New Size(15, 98), False))

        ' Top-Right Intersections
        crosswalkList.Add((New Point(810, 160), New Size(90, 15), True))
        crosswalkList.Add((New Point(810, 283), New Size(90, 15), True))
        crosswalkList.Add((New Point(790, 180), New Size(15, 98), False))
        crosswalkList.Add((New Point(905, 180), New Size(15, 98), False))

        ' Bottom-Left Intersections
        crosswalkList.Add((New Point(350, 480), New Size(90, 15), True))
        crosswalkList.Add((New Point(350, 603), New Size(90, 15), True))
        crosswalkList.Add((New Point(330, 500), New Size(15, 98), False))
        crosswalkList.Add((New Point(445, 500), New Size(15, 98), False))

        ' Bottom-Right Intersections
        crosswalkList.Add((New Point(810, 480), New Size(90, 15), True))
        crosswalkList.Add((New Point(810, 603), New Size(90, 15), True))
        crosswalkList.Add((New Point(790, 500), New Size(15, 98), False))
        crosswalkList.Add((New Point(905, 500), New Size(15, 98), False))

        For Each cw In crosswalkList
            Dim pnl As New Panel()
            pnl.Location = cw.Loc
            pnl.Size = cw.Sz
            pnl.BackColor = Color.FromArgb(38, 41, 48)
            pnl.Tag = cw.IsVert
            
            AddHandler pnl.Paint, AddressOf PaintCrosswalk
            Me.Controls.Add(pnl)
            pnl.BringToFront()
        Next
    End Sub

    ' Render Zebra stripe textures with a 3D overlay shadow
    Private Sub PaintCrosswalk(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = CType(sender, Panel)
        Dim isVert As Boolean = CType(pnl.Tag, Boolean)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim stripeColor As Color = Color.FromArgb(230, 235, 240)
        Dim shadowColor As Color = Color.FromArgb(80, 0, 0, 0)

        If isVert Then
            For i As Integer = 0 To 5
                Dim x As Integer = 5 + i * 14
                ' Shadow
                Using shadowBrush As New SolidBrush(shadowColor)
                    g.FillRectangle(shadowBrush, x + 1, 2, 10, 12)
                End Using
                ' White Zebra Stripe
                Using stripeBrush As New SolidBrush(stripeColor)
                    g.FillRectangle(stripeBrush, x, 1, 10, 12)
                End Using
            Next
        Else
            For i As Integer = 0 To 6
                Dim y As Integer = 4 + i * 14
                ' Shadow
                Using shadowBrush As New SolidBrush(shadowColor)
                    g.FillRectangle(shadowBrush, 2, y + 1, 12, 10)
                End Using
                ' White Zebra Stripe
                Using stripeBrush As New SolidBrush(stripeColor)
                    g.FillRectangle(stripeBrush, 1, y, 12, 10)
                End Using
            Next
        End If
    End Sub

    ' --- Simulation Cars Setup ---
    Private Sub InitializeCars()
        Dim resDir As String = Path.Combine(Application.StartupPath, "Resources")

        ' Create 8 distinct cars with custom colors, lanes and stop lines to watch
        ' Eastbound Cars
        Dim stopLinesEB_Top As New List(Of Panel) From {StopZone_TL_West, StopZone_TR_West}
        CreateCar("EB", -100, 242, 5, Path.Combine(resDir, "car_eb_red.png"), stopLinesEB_Top)

        Dim stopLinesEB_Bottom As New List(Of Panel) From {StopZone_BL_West, StopZone_BR_West}
        CreateCar("EB", 500, 562, 5, Path.Combine(resDir, "car_eb_orange.png"), stopLinesEB_Bottom)

        ' Westbound Cars
        Dim stopLinesWB_Top As New List(Of Panel) From {StopZone_TR_East, StopZone_TL_East}
        CreateCar("WB", 1350, 193, 5, Path.Combine(resDir, "car_wb_blue.png"), stopLinesWB_Top)

        Dim stopLinesWB_Bottom As New List(Of Panel) From {StopZone_BR_East, StopZone_BL_East}
        CreateCar("WB", 700, 513, 5, Path.Combine(resDir, "car_wb_teal.png"), stopLinesWB_Bottom)

        ' Southbound Cars
        Dim stopLinesSB_Left As New List(Of Panel) From {StopZone_TL_North, StopZone_BL_North}
        CreateCar("SB", 361, -100, 5, Path.Combine(resDir, "car_sb_yellow.png"), stopLinesSB_Left)

        Dim stopLinesSB_Right As New List(Of Panel) From {StopZone_TR_North, StopZone_BR_North}
        CreateCar("SB", 821, 350, 5, Path.Combine(resDir, "car_sb_green.png"), stopLinesSB_Right)

        ' Northbound Cars
        Dim stopLinesNB_Left As New List(Of Panel) From {StopZone_BL_South, StopZone_TL_South}
        CreateCar("NB", 406, 900, 5, Path.Combine(resDir, "car_nb_purple.png"), stopLinesNB_Left)

        Dim stopLinesNB_Right As New List(Of Panel) From {StopZone_BR_South, StopZone_TR_South}
        CreateCar("NB", 866, 450, 5, Path.Combine(resDir, "car_nb_white.png"), stopLinesNB_Right)
    End Sub

    Private Sub CreateCar(dir As String, x As Integer, y As Integer, speed As Integer, imgPath As String, stopLines As List(Of Panel))
        Dim pb As New PictureBox()
        If dir = "EB" Or dir = "WB" Then
            pb.Size = New Size(45, 22)
        Else
            pb.Size = New Size(22, 45)
        End If
        pb.Location = New Point(x, y)
        pb.Image = Image.FromFile(imgPath)
        pb.SizeMode = PictureBoxSizeMode.Normal
        pb.BackColor = Color.FromArgb(38, 41, 48) ' Blends seamlessly onto charcoal asphalt

        Dim car As New CarSim()
        car.Box = pb
        car.Direction = dir
        car.Speed = speed
        car.TargetStopLines = stopLines

        activeCars.Add(car)
        Me.Controls.Add(pb)
        pb.BringToFront()
    End Sub

    ' --- Traffic Light State Machine ---
    Private Sub SignalEngineTimer_Tick(sender As Object, e As EventArgs) Handles SignalEngineTimer.Tick
        cycleTickCount = (cycleTickCount + 1) Mod 14
        UpdateSignalStates()
    End Sub

    Private Sub UpdateSignalStates()
        ' TL and BR use the base cycleTickCount
        Dim stateNS_TL_BR As SignalState
        Dim stateEW_TL_BR As SignalState
        GetStatesForTick(cycleTickCount, stateNS_TL_BR, stateEW_TL_BR)

        ' TR and BL use the cycleTickCount offset by 7 seconds (half cycle)
        Dim offsetTick As Integer = (cycleTickCount + 7) Mod 14
        Dim stateNS_TR_BL As SignalState
        Dim stateEW_TR_BL As SignalState
        GetStatesForTick(offsetTick, stateNS_TR_BL, stateEW_TR_BL)

        ' Apply States to PictureBoxes
        ' TL Signal Displays
        SetSignalImage(SignalDisplay_TL_North, stateNS_TL_BR)
        SetSignalImage(SignalDisplay_TL_South, stateNS_TL_BR)
        SetSignalImage(SignalDisplay_TL_West, stateEW_TL_BR)
        SetSignalImage(SignalDisplay_TL_East, stateEW_TL_BR)

        ' BR Signal Displays
        SetSignalImage(SignalDisplay_BR_North, stateNS_TL_BR)
        SetSignalImage(SignalDisplay_BR_South, stateNS_TL_BR)
        SetSignalImage(SignalDisplay_BR_West, stateEW_TL_BR)
        SetSignalImage(SignalDisplay_BR_East, stateEW_TL_BR)

        ' TR Signal Displays
        SetSignalImage(SignalDisplay_TR_North, stateNS_TR_BL)
        SetSignalImage(SignalDisplay_TR_South, stateNS_TR_BL)
        SetSignalImage(SignalDisplay_TR_West, stateEW_TR_BL)
        SetSignalImage(SignalDisplay_TR_East, stateEW_TR_BL)

        ' BL Signal Displays
        SetSignalImage(SignalDisplay_BL_North, stateNS_TR_BL)
        SetSignalImage(SignalDisplay_BL_South, stateNS_TR_BL)
        SetSignalImage(SignalDisplay_BL_West, stateEW_TR_BL)
        SetSignalImage(SignalDisplay_BL_East, stateEW_TR_BL)
    End Sub

    Private Sub GetStatesForTick(tick As Integer, ByRef stateNS As SignalState, ByRef stateEW As SignalState)
        Select Case tick
            Case 0 To 4
                stateNS = SignalState.Green
                stateEW = SignalState.Red
            Case 5 To 6
                stateNS = SignalState.Yellow
                stateEW = SignalState.Red
            Case 7 To 11
                stateNS = SignalState.Red
                stateEW = SignalState.Green
            Case 12 To 13
                stateNS = SignalState.Red
                stateEW = SignalState.Yellow
        End Select
    End Sub

    Private Sub SetSignalImage(pb As PictureBox, state As SignalState)
        Select Case state
            Case SignalState.Red
                pb.Image = imgRed
            Case SignalState.Yellow
                pb.Image = imgYellow
            Case SignalState.Green
                pb.Image = imgGreen
        End Select
    End Sub

    ' Check signal based on approach direction of the Stop Line panel
    Private Function IsSignalRedOrYellow(stopZone As Panel) As Boolean
        Dim isNS As Boolean = stopZone.Name.Contains("_North") OrElse stopZone.Name.Contains("_South")
        
        Dim tick As Integer = cycleTickCount
        If stopZone.Name.Contains("_TR_") OrElse stopZone.Name.Contains("_BL_") Then
            tick = (cycleTickCount + 7) Mod 14
        End If
        
        Dim stateNS As SignalState
        Dim stateEW As SignalState
        GetStatesForTick(tick, stateNS, stateEW)
        
        If isNS Then
            Return stateNS = SignalState.Red OrElse stateNS = SignalState.Yellow
        Else
            Return stateEW = SignalState.Red OrElse stateEW = SignalState.Yellow
        End If
    End Function

    ' --- Car Simulation & Look-Ahead stopping physics ---
    Private Sub PhysicsEngineTimer_Tick(sender As Object, e As EventArgs) Handles PhysicsEngineTimer.Tick
        For Each car In activeCars
            ' 1. Collision Queue Check (Check if there is a car directly in front)
            If IsCarInFront(car) Then
                ' Stand still to maintain safety space
                Continue For
            End If

            ' 2. Traffic Light Collision stop line checks
            Dim shouldStop As Boolean = False
            Dim closestLine As Panel = Nothing

            For Each stopLine In car.TargetStopLines
                If IsStopLineInFront(car, stopLine) Then
                    closestLine = stopLine
                    Exit For
                End If
            Next

            If closestLine IsNot Nothing Then
                If IsSignalRedOrYellow(closestLine) Then
                    If IsCarAtOrApproachingStopLine(car, closestLine) Then
                        SnapToStopLine(car, closestLine)
                        shouldStop = True
                    End If
                End If
            End If

            ' 3. Apply motion if no obstacles/red signals
            If Not shouldStop Then
                MoveCar(car)
            End If
        Next
    End Sub

    Private Function IsCarInFront(currCar As CarSim) As Boolean
        Dim currBox As Rectangle = currCar.Box.Bounds
        Dim sensorArea As Rectangle

        ' Create a 15px sensor extension ahead of the vehicle
        Select Case currCar.Direction
            Case "EB"
                sensorArea = New Rectangle(currBox.Right, currBox.Top, 15, currBox.Height)
            Case "WB"
                sensorArea = New Rectangle(currBox.Left - 15, currBox.Top, 15, currBox.Height)
            Case "SB"
                sensorArea = New Rectangle(currBox.Left, currBox.Bottom, currBox.Width, 15)
            Case "NB"
                sensorArea = New Rectangle(currBox.Left, currBox.Top - 15, currBox.Width, 15)
        End Select

        ' Inspect intersections with all other cars
        For Each other In activeCars
            If other IsNot currCar Then
                If sensorArea.IntersectsWith(other.Box.Bounds) Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function

    ' Checks if the stop line is visually in front of the car along its trajectory
    Private Function IsStopLineInFront(car As CarSim, stopLine As Panel) As Boolean
        Select Case car.Direction
            Case "EB"
                Return stopLine.Left > car.Box.Left
            Case "WB"
                Return stopLine.Right < car.Box.Right
            Case "SB"
                Return stopLine.Top > car.Box.Top
            Case "NB"
                Return stopLine.Bottom < car.Box.Bottom
        End Select
        Return False
    End Function

    ' Checks if the car is at or approaching the stop line and would cross it
    Private Function IsCarAtOrApproachingStopLine(car As CarSim, stopLine As Panel) As Boolean
        Select Case car.Direction
            Case "EB"
                Return car.Box.Right <= stopLine.Left AndAlso car.Box.Right + car.Speed >= stopLine.Left
            Case "WB"
                Return car.Box.Left >= stopLine.Right AndAlso car.Box.Left - car.Speed <= stopLine.Right
            Case "SB"
                Return car.Box.Bottom <= stopLine.Top AndAlso car.Box.Bottom + car.Speed >= stopLine.Top
            Case "NB"
                Return car.Box.Top >= stopLine.Bottom AndAlso car.Box.Top - car.Speed <= stopLine.Bottom
        End Select
        Return False
    End Function

    ' Align the front bumpers precisely with the stop zone boundaries
    Private Sub SnapToStopLine(car As CarSim, stopLine As Panel)
        Select Case car.Direction
            Case "EB"
                car.Box.Left = stopLine.Left - car.Box.Width
            Case "WB"
                car.Box.Left = stopLine.Right
            Case "SB"
                car.Box.Top = stopLine.Top - car.Box.Height
            Case "NB"
                car.Box.Top = stopLine.Bottom
        End Select
    End Sub

    ' Drive vehicle, and handle wraparounds at border limits
    Private Sub MoveCar(car As CarSim)
        Select Case car.Direction
            Case "EB"
                car.Box.Left += car.Speed
                If car.Box.Left > 1250 Then
                    car.Box.Left = -100
                End If
            Case "WB"
                car.Box.Left -= car.Speed
                If car.Box.Right < 0 Then
                    car.Box.Left = 1250
                End If
            Case "SB"
                car.Box.Top += car.Speed
                If car.Box.Top > 800 Then
                    car.Box.Top = -100
                End If
            Case "NB"
                car.Box.Top -= car.Speed
                If car.Box.Bottom < 0 Then
                    car.Box.Top = 800
                End If
        End Select
    End Sub

End Class
