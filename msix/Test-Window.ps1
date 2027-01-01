#requires -Version 5.1
# powershell.exe -NoProfile -STA -File .\msix\Test-Window.ps1 -BuildFolder .\dist\preview
# Never show the form. Shown would start a scan using the real game and Windows settings.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$BuildFolder)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
if ($PSVersionTable.PSEdition -ne 'Desktop' -or ![Environment]::Is64BitProcess -or
    [Threading.Thread]::CurrentThread.GetApartmentState() -ne 'STA') {
    throw 'Use 64-bit Windows PowerShell 5.1 with -STA.'
}
$exe=@(Get-ChildItem -Path "$BuildFolder\build-*\unpacked\HoverTransparencyHelper.exe" -File)
if ($exe.Count -ne 1) {throw 'Use the output directory of a single MSIX build.'}
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
[Windows.Forms.Application]::SetUnhandledExceptionMode([Windows.Forms.UnhandledExceptionMode]::ThrowException)
[Windows.Forms.Application]::EnableVisualStyles()
[Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)
$type=[Reflection.Assembly]::LoadFile($exe[0].FullName).GetType('StoreWindow',$true)
$flags=[Reflection.BindingFlags]'Instance,NonPublic'
$ctor=$type.GetConstructor($flags,$null,[type[]]@([bool]),$null)
$startup=$type.GetField('signInState',$flags)
$stateType=[Nullable]::GetUnderlyingType($startup.FieldType)

function Invoke-Navigation([ValidateSet('home','steam','login','language')][string]$Name) {
    # PerformClick requires a visible window. Raise only navigation events.
    $nav=$window.Controls[$Name]
    if ($nav -isnot [Windows.Forms.Button] -or !$nav.Enabled -or !$nav.TabStop) {
        throw "Missing keyboard navigation button '$Name' at scale $scale"
    }
    [Windows.Forms.Button].GetMethod('OnClick',$flags).Invoke($nav,@([EventArgs]::Empty))
}

function Test-WindowPage([string]$Expected) {
    $window.PerformLayout()
    foreach ($item in $window.Controls) {
        if (!$window.ClientRectangle.Contains($item.Bounds) -or $item.Width -le 0 -or $item.Height -le 0) {
            throw "Out of bounds at scale $scale on $Expected - $($item.Text) $($item.Bounds)"
        }
    }
    $buttons=@($window.Controls | Where-Object {$_ -is [Windows.Forms.Button]})
    $names=foreach ($button in $buttons) {
        if (!$button.AccessibleName -and !$button.Text) {throw "Unnamed button on $Expected"}
        foreach ($other in $buttons) {
            if ($other -ne $button -and $button.Bounds.IntersectsWith($other.Bounds)) {
                throw "Overlapping buttons at scale $scale on $Expected - $($button.Text), $($other.Text)"
            }
        }
        if ($button.Enabled -and $button.TabStop) { $button.AccessibleName; $button.Text }
    }
    if ($names -notcontains $Expected) {throw "Missing keyboard action '$Expected' at scale $scale"}

    # Hidden forms skip child painting, so draw each child explicitly.
    $rgb=[Drawing.Imaging.PixelFormat]::Format24bppRgb
    # Windows can limit the frame size to the display at 200% scaling.
    $size=[Drawing.Size]::new([Math]::Max($window.Width,$window.ClientSize.Width),
                             [Math]::Max($window.Height,$window.ClientSize.Height))
    $image=[Drawing.Bitmap]::new($size.Width,$size.Height,$rgb)
    $surface=[Drawing.Bitmap]::new($window.ClientSize.Width,$window.ClientSize.Height,$rgb)
    try {
        $window.DrawToBitmap($image,[Drawing.Rectangle]::new([Drawing.Point]::Empty,$window.Size))
        # Paint the client background without child controls or the window frame.
        $g=[Drawing.Graphics]::FromImage($surface)
        $paint=[Windows.Forms.PaintEventArgs]::new($g,$window.ClientRectangle)
        try { $type.GetMethod('OnPaintBackground',$flags).Invoke($window,@($paint)) }
        finally { $paint.Dispose(); $g.Dispose() }
        foreach ($item in $window.Controls) {
            $item.DrawToBitmap($image,$item.Bounds)
            if ($item -isnot [Windows.Forms.Button]) { continue }
            # Unpainted corners can retain pixels from another button's buffer.
            foreach ($x in $item.Left,($item.Right-1)) {
                foreach ($y in $item.Top,($item.Bottom-1)) {
                    $actual=$image.GetPixel($x,$y)
                    $wanted=$surface.GetPixel($x,$y)
                    if ($actual -ne $wanted) {
                        throw "Button '$($item.Name)' corner ($x,$y) at scale $scale on $Expected - got $actual, expected $wanted"
                    }
                }
            }
        }
    } finally { $surface.Dispose(); $image.Dispose() }
}

function Test-Hint([string]$Name) {
    $title=$window.Controls[$Name+'Heading']
    $button=$window.Controls[$Name]
    $bounds=$button.Bounds
    $heading=$title.GetType()
    $target=$heading.GetField('target',$flags)
    $hit=$heading.GetField('hit',$flags).GetValue($title)
    if ($Name -ne 'hero') {
        $overview=!$type.GetField('steamPage',$flags).GetValue($window) -and !$type.GetField('signInPage',$flags).GetValue($window)
        if ($overview -and ($bounds.Height -lt 48*$scale -or $bounds.Width -lt 160*$scale)) {
            throw "Overview action too small at scale $scale on $Name."
        }
        if ($hit.Right -gt $title.Width -or $bounds.Left-$title.Right -lt (16*$scale-1)) {
            throw "Insufficient space for heading at scale $scale on $Name."
        }
    }
    if (!$title.AccessibleDescription -or $hit.IsEmpty -or $target.GetValue($title) -ne 0) {
        throw "Missing description or initially expanded heading on $Name."
    }
    $move=$heading.GetMethod('OnMouseMove',$flags)
    $move.Invoke($title,@([Windows.Forms.MouseEventArgs]::new('None',0,2,1,0)))
    if ($target.GetValue($title) -ne 0) {throw "Empty space triggered $Name."}
    $point=[Windows.Forms.MouseEventArgs]::new('None',0,5,($hit.Top+$hit.Height/2),0)
    $move.Invoke($title,@($point))
    if ($target.GetValue($title) -ne 1) {throw "Hover did not show $Name."}
    $heading.GetMethod('OnMouseLeave',$flags).Invoke($title,@([EventArgs]::Empty))
    if ($target.GetValue($title) -ne 0 -or $button.Bounds -ne $bounds) {throw "Unexpected layout change on $Name."}
}

foreach ($zh in $false,$true) {
    $play,$copy,$enable,$disable=if ($zh) {
        '检查并启动','复制启动选项','启用登录启动','停用登录启动'
    } else {
        'Check and play','Copy launch option','Enable at sign-in','Disable at sign-in'
    }
    foreach ($scale in 1,1.25,1.5,2) {
        $window=$ctor.Invoke([object[]]@($zh))
        try {
            $type.GetField('scale',$flags).SetValue($window,[single]$scale)
            $window.ClientSize=[Drawing.Size]::new(944*$scale,600*$scale)
            foreach ($field in 'scanned','compatible','enabled','accountKnown') {
                $type.GetField($field,$flags).SetValue($window,$true)
            }
            $type.GetField('build',$flags).SetValue($window,'27626659')
            $type.GetMethod('Redraw',$flags).Invoke($window,$null)
            Test-WindowPage $play
            foreach ($n in 'hero','row1','row2') {Test-Hint $n}
            if ($window.BackColor.GetBrightness() -gt 0.2) {throw 'Expected the dark canvas.'}
            $art=@($window.Controls | Where-Object {$_.GetType().Name -eq 'StoreArt'})
            if ($art.Count -ne 1) {throw 'Missing hover preview.'}
            foreach ($eventName in 'OnMouseEnter','OnMouseLeave') {
                $art[0].GetType().GetMethod($eventName,$flags).Invoke($art[0],@([EventArgs]::Empty))
                $target=$art[0].GetType().GetField('target',$flags).GetValue($art[0])
                if ($target -ne [int]($eventName -eq 'OnMouseEnter')) {throw "Unexpected fade target on $eventName"}
            }
            Invoke-Navigation steam
            Test-WindowPage $copy
            foreach ($n in 'hero','row1','row2') {Test-Hint $n}
            $startup.SetValue($window,[Enum]::Parse($stateType,'Disabled'))
            Invoke-Navigation login
            Test-WindowPage $enable
            foreach ($n in 'hero','row1','row2') {Test-Hint $n}
            $startup.SetValue($window,[Enum]::Parse($stateType,'Enabled'))
            $type.GetMethod('Redraw',$flags).Invoke($window,$null)
            Test-WindowPage $disable
            Invoke-Navigation language
            Test-WindowPage $(if ($zh) {'Disable at sign-in'} else {'停用登录启动'})
            Invoke-Navigation language
            foreach ($policy in 'EnabledByPolicy','DisabledByPolicy') {
                $startup.SetValue($window,[Enum]::Parse($stateType,$policy))
                $type.GetMethod('Redraw',$flags).Invoke($window,$null)
                $expected=if ($policy -eq 'EnabledByPolicy') {
                    if ($zh) {'已开启 · 由组织管理'} else {'On · Managed'}
                } else {
                    if ($zh) {'已关闭 · 由组织管理'} else {'Off · Managed'}
                }
                if (!$window.Controls['heroHeading'].AccessibleName.EndsWith($expected)) {throw "Missing policy label $expected"}
                Test-WindowPage $(if ($zh) {'刷新'} else {'Refresh'})
                $heading=$window.Controls['heroHeading']
                if ($heading.GetType().GetField('target',$flags).GetValue($heading) -ne 1) {
                    throw 'Managed startup information must stay visible.'
                }
            }
            Invoke-Navigation home
            Test-WindowPage $play
        } finally { $window.Dispose() }
    }
}
Write-Output 'PASS offline window navigation and rendering in two languages at 100%, 125%, 150% and 200%.'
