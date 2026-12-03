# Generador de Modelos Humanoides 3D Profesionales para MUUKIA (Estilo Retro PS2 Horror)
# Genera mallas poligonales completas: cabeza anatomica, cuello, torso, extremidades, manos con dedos, ropa y calzado.

Add-Type -AssemblyName System.Drawing

class HumanoidMeshBuilder {
    [System.Text.StringBuilder]$sb = [System.Text.StringBuilder]::new()
    [int]$vc = 0; [int]$vtc = 0; [int]$vnc = 0
    [System.Globalization.CultureInfo]$inv = [System.Globalization.CultureInfo]::InvariantCulture

    [int] V([float]$x, [float]$y, [float]$z) {
        $this.sb.AppendLine([string]::Format($this.inv, "v {0:F4} {1:F4} {2:F4}", $x, $y, $z)) | Out-Null
        return ++$this.vc
    }
    [int] VT([float]$u, [float]$v) {
        $this.sb.AppendLine([string]::Format($this.inv, "vt {0:F4} {1:F4}", $u, $v)) | Out-Null
        return ++$this.vtc
    }
    [int] VN([float]$x, [float]$y, [float]$z) {
        $len = [Math]::Sqrt($x*$x + $y*$y + $z*$z)
        if ($len -gt 0.0001) { $x /= $len; $y /= $len; $z /= $len }
        $this.sb.AppendLine([string]::Format($this.inv, "vn {0:F4} {1:F4}", $x, $y, $z)) | Out-Null
        return ++$this.vnc
    }
    AddTri([int]$v1, [int]$v2, [int]$v3, [int]$vt1, [int]$vt2, [int]$vt3, [int]$n1, [int]$n2, [int]$n3) {
        $this.sb.AppendLine([string]::Format($this.inv, "f {0}/{1}/{2} {3}/{4}/{5} {6}/{7}/{8}", $v1, $vt1, $n1, $v2, $vt2, $n2, $v3, $vt3, $n3)) | Out-Null
    }
    AddQuad([int]$v1, [int]$v2, [int]$v3, [int]$v4, [int]$vt1, [int]$vt2, [int]$vt3, [int]$vt4, [int]$n1, [int]$n2, [int]$n3, [int]$n4) {
        $this.AddTri($v1, $v2, $v3, $vt1, $vt2, $vt3, $n1, $n2, $n3)
        $this.AddTri($v1, $v3, $v4, $vt1, $vt3, $vt4, $n1, $n3, $n4)
    }

    # Anillo a anillo para formar superficies organicas (brazos, piernas, torso, cabeza)
    AddLoft([System.Collections.Generic.List[int[]]]$ringVerts, [float[]]$ringU, [float[]]$ringV) {
        $rings = $ringVerts.Count
        if ($rings -lt 2) { return }
        $segs = $ringVerts[0].Length

        # Pre-calcular normales aproximadas
        for ($r = 0; $r -lt $rings - 1; $r++) {
            $vA = $ringVerts[$r]
            $vB = $ringVerts[$r+1]
            $vU = $ringV[$r]
            $vU2 = $ringV[$r+1]

            for ($s = 0; $s -lt $segs; $s++) {
                $next = ($s + 1) % $segs
                $u1 = [float]$s / $segs
                $u2 = [float]($s + 1) / $segs

                $vt1 = $this.VT($u1, $vU)
                $vt2 = $this.VT($u2, $vU)
                $vt3 = $this.VT($u2, $vU2)
                $vt4 = $this.VT($u1, $vU2)

                $n1 = $this.VN(0, 0, 1) # simple normal fallback
                $this.AddQuad($vA[$s], $vA[$next], $vB[$next], $vB[$s], $vt1, $vt2, $vt3, $vt4, $n1, $n1, $n1, $n1)
            }
        }
    }

    # Cilindro con tapas
    AddCylinder([float]$cx, [float]$cy, [float]$cz, [float]$rTop, [float]$rBot, [float]$h, [int]$segs) {
        $topVerts = [int[]]::new($segs)
        $botVerts = [int[]]::new($segs)
        $topUvs = [int[]]::new($segs + 1)
        $botUvs = [int[]]::new($segs + 1)

        for ($i = 0; $i -le $segs; $i++) {
            $u = [float]$i / $segs
            $topUvs[$i] = $this.VT($u, 1.0)
            $botUvs[$i] = $this.VT($u, 0.0)
        }

        $nUp = $this.VN(0, 1, 0)
        $nDown = $this.VN(0, -1, 0)

        for ($i = 0; $i -lt $segs; $i++) {
            $angle = [float]$i / $segs * [Math]::PI * 2.0
            $x = [Math]::Cos($angle)
            $z = [Math]::Sin($angle)

            $topVerts[$i] = $this.V($cx + $x * $rTop, $cy + $h * 0.5, $cz + $z * $rTop)
            $botVerts[$i] = $this.V($cx + $x * $rBot, $cy - $h * 0.5, $cz + $z * $rBot)
        }

        # Caras laterales
        for ($i = 0; $i -lt $segs; $i++) {
            $next = ($i + 1) % $segs
            $nSide = $this.VN([Math]::Cos(($i+0.5)/$segs*[Math]::PI*2), 0, [Math]::Sin(($i+0.5)/$segs*[Math]::PI*2))
            $this.AddQuad($botVerts[$i], $botVerts[$next], $topVerts[$next], $topVerts[$i],
                          $botUvs[$i], $botUvs[$i+1], $topUvs[$i+1], $topUvs[$i],
                          $nSide, $nSide, $nSide, $nSide)
        }

        # Tapa superior
        $centerTop = $this.V($cx, $cy + $h * 0.5, $cz)
        $vtCenter = $this.VT(0.5, 0.5)
        for ($i = 0; $i -lt $segs; $i++) {
            $next = ($i + 1) % $segs
            $this.AddTri($centerTop, $topVerts[$i], $topVerts[$next], $vtCenter, $topUvs[$i], $topUvs[$next], $nUp, $nUp, $nUp)
        }

        # Tapa inferior
        $centerBot = $this.V($cx, $cy - $h * 0.5, $cz)
        for ($i = 0; $i -lt $segs; $i++) {
            $next = ($i + 1) % $segs
            $this.AddTri($centerBot, $botVerts[$next], $botVerts[$i], $vtCenter, $botUvs[$next], $botUvs[$i], $nDown, $nDown, $nDown)
        }
    }

    # Bloque anatomico biselado / prismatico
    AddBlock([float]$cx, [float]$cy, [float]$cz, [float]$sx, [float]$sy, [float]$sz) {
        $hx = $sx * 0.5; $hy = $sy * 0.5; $hz = $sz * 0.5
        $nF = $this.VN(0, 0, 1); $nB = $this.VN(0, 0, -1)
        $nU = $this.VN(0, 1, 0); $nD = $this.VN(0, -1, 0)
        $nR = $this.VN(1, 0, 0); $nL = $this.VN(-1, 0, 0)

        $vt1 = $this.VT(0, 0); $vt2 = $this.VT(1, 0); $vt3 = $this.VT(1, 1); $vt4 = $this.VT(0, 1)

        $v1 = $this.V($cx-$hx, $cy-$hy, $cz+$hz); $v2 = $this.V($cx+$hx, $cy-$hy, $cz+$hz)
        $v3 = $this.V($cx+$hx, $cy+$hy, $cz+$hz); $v4 = $this.V($cx-$hx, $cy+$hy, $cz+$hz)
        $v5 = $this.V($cx+$hx, $cy-$hy, $cz-$hz); $v6 = $this.V($cx-$hx, $cy-$hy, $cz-$hz)
        $v7 = $this.V($cx-$hx, $cy+$hy, $cz-$hz); $v8 = $this.V($cx+$hx, $cy+$hy, $cz-$hz)

        $this.AddQuad($v1, $v2, $v3, $v4, $vt1, $vt2, $vt3, $vt4, $nF, $nF, $nF, $nF) # Front
        $this.AddQuad($v5, $v6, $v7, $v8, $vt1, $vt2, $vt3, $vt4, $nB, $nB, $nB, $nB) # Back
        $this.AddQuad($v4, $v3, $v8, $v7, $vt1, $vt2, $vt3, $vt4, $nU, $nU, $nU, $nU) # Top
        $this.AddQuad($v6, $v5, $v2, $v1, $vt1, $vt2, $vt3, $vt4, $nD, $nD, $nD, $nD) # Bottom
        $this.AddQuad($v2, $v5, $v8, $v3, $vt1, $vt2, $vt3, $vt4, $nR, $nR, $nR, $nR) # Right
        $this.AddQuad($v6, $v1, $v4, $v7, $vt1, $vt2, $vt3, $vt4, $nL, $nL, $nL, $nL) # Left
    }

    # Mano articulada con palma, pulgar y 4 dedos separados
    AddHand([float]$cx, [float]$cy, [float]$cz, [bool]$isRight) {
        $side = if ($isRight) { 1.0 } else { -1.0 }
        # Palma de la mano
        $this.AddBlock($cx, $cy, $cz, 0.08, 0.08, 0.03)
        # Pulgar
        $this.AddBlock($cx + $side * 0.05, $cy + 0.01, $cz + 0.015, 0.025, 0.045, 0.025)
        # 4 Dedos individuales
        for ($d = 0; $d -lt 4; $d++) {
            $dx = ($d - 1.5) * 0.018
            $this.AddBlock($cx + $dx, $cy - 0.055, $cz, 0.015, 0.045, 0.020)
        }
    }

    # Cabeza anatomica detallada con rostro, nariz esculpida, cuencas oculares y menton
    AddAnatomicalHead([float]$cx, [float]$cy, [float]$cz, [float]$scale, [string]$hairStyle) {
        # Cranio esferico/ovoide (8 segmentos x 4 anillos)
        $segs = 8
        $rings = 4
        $ringV = [System.Collections.Generic.List[int[]]]::new()
        $y0 = $cy - 0.12 * $scale; $y1 = $cy - 0.04 * $scale; $y2 = $cy + 0.05 * $scale; $y3 = $cy + 0.12 * $scale
        $ringYs = [float[]]@($y0, $y1, $y2, $y3)
        $r0 = 0.08 * $scale; $r1 = 0.12 * $scale; $r2 = 0.125 * $scale; $r3 = 0.08 * $scale
        $ringRs = [float[]]@($r0, $r1, $r2, $r3)
        $z0 = $cz + 0.02 * $scale; $z1 = $cz; $z2 = $cz; $z3 = $cz - 0.01 * $scale
        $ringZs = [float[]]@($z0, $z1, $z2, $z3)

        for ($r = 0; $r -lt $rings; $r++) {
            $rv = [int[]]::new($segs)
            for ($s = 0; $s -lt $segs; $s++) {
                $a = [float]$s / $segs * [Math]::PI * 2.0
                $rx = [Math]::Cos($a) * $ringRs[$r]
                $rz = [Math]::Sin($a) * $ringRs[$r]
                $rv[$s] = $this.V($cx + $rx, $ringYs[$r], $ringZs[$r] + $rz)
            }
            $ringV.Add($rv)
        }
        $rU = @(0.0, 0.33, 0.66, 1.0)
        $rV = @(0.0, 0.33, 0.66, 1.0)
        $this.AddLoft($ringV, $rU, $rV)

        # Nariz esculpida sobresaliente
        $this.AddBlock($cx, $cy - 0.01 * $scale, $cz + 0.14 * $scale, 0.03 * $scale, 0.05 * $scale, 0.04 * $scale)
        # Relieve de cejas / frente
        $this.AddBlock($cx, $cy + 0.03 * $scale, $cz + 0.125 * $scale, 0.10 * $scale, 0.025 * $scale, 0.03 * $scale)
        # Mandibula y menton
        $this.AddBlock($cx, $cy - 0.08 * $scale, $cz + 0.08 * $scale, 0.07 * $scale, 0.04 * $scale, 0.05 * $scale)
        # Orejas a ambos lados
        $this.AddBlock($cx - 0.125 * $scale, $cy, $cz, 0.02 * $scale, 0.05 * $scale, 0.03 * $scale)
        $this.AddBlock($cx + 0.125 * $scale, $cy, $cz, 0.02 * $scale, 0.05 * $scale, 0.03 * $scale)

        # Cabello o tocado segun personaje
        if ($hairStyle -eq "reporter") {
            # Cabello anos 90 hacia atras con flequillo y patillas
            $this.AddBlock($cx, $cy + 0.12 * $scale, $cz - 0.02 * $scale, 0.18 * $scale, 0.05 * $scale, 0.20 * $scale)
            $this.AddBlock($cx, $cy + 0.06 * $scale, $cz - 0.12 * $scale, 0.16 * $scale, 0.10 * $scale, 0.05 * $scale)
            $this.AddBlock($cx, $cy - 0.02 * $scale, $cz - 0.12 * $scale, 0.08 * $scale, 0.10 * $scale, 0.06 * $scale) # Coleta baja
        }
        elseif ($hairStyle -eq "mother") {
            # Mono recogido y cabello partido al centro
            $this.AddBlock($cx, $cy + 0.11 * $scale, $cz - 0.01 * $scale, 0.17 * $scale, 0.05 * $scale, 0.19 * $scale)
            $this.AddBlock($cx, $cy + 0.02 * $scale, $cz - 0.13 * $scale, 0.09 * $scale, 0.09 * $scale, 0.08 * $scale) # Rodete tradicional
        }
        elseif ($hairStyle -eq "neighbor") {
            # Sombrero vaquero sonorense (ala ancha con copa doblada)
            $this.AddCylinder($cx, $cy + 0.08 * $scale, $cz, 0.32 * $scale, 0.32 * $scale, 0.02 * $scale, 12) # Ala ancha
            $this.AddCylinder($cx, $cy + 0.15 * $scale, $cz, 0.13 * $scale, 0.14 * $scale, 0.12 * $scale, 8)  # Copa
            $this.AddBlock($cx, $cy + 0.21 * $scale, $cz, 0.08 * $scale, 0.02 * $scale, 0.18 * $scale)       # Pliegue central
        }
        elseif ($hairStyle -eq "police") {
            # Gorra policial de plato con visera curva oscura
            $this.AddCylinder($cx, $cy + 0.10 * $scale, $cz - 0.01 * $scale, 0.18 * $scale, 0.16 * $scale, 0.07 * $scale, 10) # Corona
            $this.AddBlock($cx, $cy + 0.08 * $scale, $cz + 0.13 * $scale, 0.18 * $scale, 0.015 * $scale, 0.08 * $scale)        # Visera
            $this.AddBlock($cx, $cy + 0.13 * $scale, $cz + 0.14 * $scale, 0.04 * $scale, 0.04 * $scale, 0.015 * $scale)       # Insignia
        }
    }

    # Bota con suela gruesa, empeine y talon
    AddBoot([float]$cx, [float]$cy, [float]$cz, [float]$scale, [bool]$isPointed) {
        $baseLen = if ($isPointed) { 0.28 } else { 0.26 }
        $len = $baseLen * $scale
        # Cania de la bota
        $this.AddCylinder($cx, $cy + 0.10 * $scale, $cz, 0.08 * $scale, 0.075 * $scale, 0.18 * $scale, 8)
        # Suela y tacon
        $this.AddBlock($cx, $cy + 0.015 * $scale, $cz + 0.04 * $scale, 0.12 * $scale, 0.03 * $scale, $len)
        $this.AddBlock($cx, $cy + 0.02 * $scale, $cz - 0.06 * $scale, 0.12 * $scale, 0.04 * $scale, 0.08 * $scale) # Tacon
        # Empeine
        $this.AddBlock($cx, $cy + 0.06 * $scale, $cz + 0.05 * $scale, 0.11 * $scale, 0.06 * $scale, $len * 0.8)
    }

    Save([string]$p) {
        [System.IO.File]::WriteAllText($p, $this.sb.ToString())
    }
}

# 1. GUSTAVO - REPORTERO (Low-poly PS2 completo con chaqueta, detalles y manos)
$b = [HumanoidMeshBuilder]::new()
# Cabeza y rostro
$b.AddAnatomicalHead(0, 1.66, 0, 1.0, "reporter")
# Cuello
$b.AddCylinder(0, 1.50, 0, 0.065, 0.075, 0.09, 8)
# Torso con chaqueta de reportero, solapas y bolsillos
$b.AddBlock(0, 1.28, 0, 0.44, 0.36, 0.26) # Pecho
$b.AddBlock(0, 1.34, 0.135, 0.20, 0.16, 0.03) # Cuello y solapas de chaqueta
$b.AddBlock(-0.12, 1.25, 0.135, 0.10, 0.09, 0.02) # Bolsillo izquierdo
$b.AddBlock(0.12, 1.25, 0.135, 0.10, 0.09, 0.02)  # Bolsillo derecho
$b.AddBlock(0, 1.04, 0, 0.38, 0.22, 0.23) # Abdomen y cintura
$b.AddBlock(0, 0.93, 0, 0.39, 0.06, 0.24) # Cinturon
$b.AddBlock(0, 0.93, 0.125, 0.08, 0.06, 0.03) # Hebilla metalica
# Extremidad Superior Izquierda (Hombro, brazo, codo, antebrazo, mano)
$b.AddCylinder(-0.28, 1.32, 0, 0.07, 0.065, 0.18, 8) # Brazo sup
$b.AddCylinder(-0.28, 1.14, 0.04, 0.06, 0.055, 0.20, 8) # Antebrazo
$b.AddHand(-0.28, 0.98, 0.08, $false) # Mano con dedos
# Extremidad Superior Derecha (Brazo levantado sosteniendo camara)
$b.AddCylinder(0.28, 1.32, 0.05, 0.07, 0.065, 0.18, 8)
$b.AddCylinder(0.28, 1.15, 0.18, 0.06, 0.055, 0.20, 8)
$b.AddHand(0.28, 1.05, 0.28, $true)
# Videocamara en mano derecha
$b.AddBlock(0.28, 1.12, 0.34, 0.12, 0.10, 0.18)
$b.AddCylinder(0.28, 1.12, 0.44, 0.04, 0.04, 0.05, 8) # Lente
# Pelvis y Caderas
$b.AddBlock(0, 0.85, 0, 0.36, 0.12, 0.22)
# Piernas (Muslo, rodilla, pantorrilla)
$b.AddCylinder(-0.12, 0.68, 0, 0.09, 0.075, 0.26, 8) # Muslo Izq
$b.AddCylinder(-0.12, 0.42, 0, 0.075, 0.07, 0.28, 8) # Pantorrilla Izq
$b.AddCylinder(0.12, 0.68, 0, 0.09, 0.075, 0.26, 8)  # Muslo Der
$b.AddCylinder(0.12, 0.42, 0, 0.075, 0.07, 0.28, 8)  # Pantorrilla Der
# Botas con suela y tacon
$b.AddBoot(-0.12, 0.15, 0, 1.0, $false)
$b.AddBoot(0.12, 0.15, 0, 1.0, $false)
$b.Save("Assets/Models/Characters/Gustavo.obj")
Write-Output "Gustavo.obj human mesh OK"

# 2. MOTHER (Figura femenina con rebozo tradicional mexicano, falda acampanada y calzado)
$b = [HumanoidMeshBuilder]::new()
$b.AddAnatomicalHead(0, 1.54, 0, 0.92, "mother")
$b.AddCylinder(0, 1.40, 0, 0.055, 0.065, 0.08, 8)
# Hombros cubiertos con Rebozo sonorense caido
$b.AddBlock(0, 1.24, 0, 0.42, 0.28, 0.26)
$b.AddBlock(0, 1.26, 0.13, 0.38, 0.22, 0.06) # Doblez frontal del rebozo
$b.AddBlock(0, 1.26, -0.13, 0.40, 0.24, 0.05) # Caida trasera del rebozo
# Brazos cruzados al frente bajo el rebozo
$b.AddCylinder(-0.22, 1.18, 0.06, 0.06, 0.055, 0.22, 8)
$b.AddCylinder(0.22, 1.18, 0.06, 0.06, 0.055, 0.22, 8)
$b.AddHand(0, 1.02, 0.15, $true)
# Falda tradicional larga (cilindro conico amplio de tela)
$b.AddCylinder(0, 0.62, 0, 0.22, 0.36, 0.82, 10)
# Zapatos discretos
$b.AddBlock(-0.10, 0.04, 0.04, 0.09, 0.06, 0.18)
$b.AddBlock(0.10, 0.04, 0.04, 0.09, 0.06, 0.18)
$b.Save("Assets/Models/Characters/Mother.obj")
Write-Output "Mother.obj human mesh OK"

# 3. NEIGHBOR - VECINO CAMPESINO (Anciano con sombrero vaquero sonorense, camisa de trabajo y botas de campo)
$b = [HumanoidMeshBuilder]::new()
$b.AddAnatomicalHead(0, 1.64, 0, 1.0, "neighbor")
$b.AddCylinder(0, 1.47, 0, 0.065, 0.075, 0.08, 8)
# Camisa vaquera de trabajo
$b.AddBlock(0, 1.25, 0, 0.46, 0.36, 0.27)
$b.AddBlock(0, 1.25, 0.14, 0.06, 0.32, 0.02) # Plaqueta con botones
$b.AddBlock(0, 1.01, 0, 0.40, 0.20, 0.24)
$b.AddBlock(0, 0.90, 0, 0.41, 0.07, 0.25) # Cinto vaquero
$b.AddBlock(0, 0.90, 0.13, 0.10, 0.07, 0.03) # Hebilla grande rodeo
# Brazos relajados
$b.AddCylinder(-0.29, 1.22, 0, 0.075, 0.065, 0.24, 8)
$b.AddCylinder(-0.29, 0.98, 0.02, 0.065, 0.055, 0.24, 8)
$b.AddHand(-0.29, 0.82, 0.04, $false)
$b.AddCylinder(0.29, 1.22, 0, 0.075, 0.065, 0.24, 8)
$b.AddCylinder(0.29, 0.98, 0.02, 0.065, 0.055, 0.24, 8)
$b.AddHand(0.29, 0.82, 0.04, $true)
# Pantalones vaqueros
$b.AddCylinder(-0.13, 0.65, 0, 0.095, 0.08, 0.28, 8)
$b.AddCylinder(-0.13, 0.38, 0, 0.08, 0.075, 0.28, 8)
$b.AddCylinder(0.13, 0.65, 0, 0.095, 0.08, 0.28, 8)
$b.AddCylinder(0.13, 0.38, 0, 0.08, 0.075, 0.28, 8)
# Botas vaqueras puntiagudas
$b.AddBoot(-0.13, 0.12, 0, 1.05, $true)
$b.AddBoot(0.13, 0.12, 0, 1.05, $true)
$b.Save("Assets/Models/Characters/Neighbor.obj")
Write-Output "Neighbor.obj human mesh OK"

# 4. POLICE OFFICER - OFICIAL DE POLICIA (Uniforme formal, gorra de plato, fornitura con funda y botas de servicio)
$b = [HumanoidMeshBuilder]::new()
$b.AddAnatomicalHead(0, 1.72, 0, 1.0, "police")
$b.AddCylinder(0, 1.55, 0, 0.07, 0.08, 0.09, 8)
# Uniforme con hombreras e insignia
$b.AddBlock(0, 1.34, 0, 0.48, 0.34, 0.26)
$b.AddBlock(-0.22, 1.48, 0, 0.08, 0.02, 0.12) # Charretera izq
$b.AddBlock(0.22, 1.48, 0, 0.08, 0.02, 0.12)  # Charretera der
$b.AddBlock(-0.12, 1.35, 0.135, 0.06, 0.07, 0.02) # Placa de oficial
# Corbata y cuello
$b.AddBlock(0, 1.36, 0.135, 0.05, 0.22, 0.02)
# Fornitura / Cinturon de servicio con pistolera y cartuchera
$b.AddBlock(0, 1.02, 0, 0.42, 0.08, 0.26) # Cinturon grueso
$b.AddBlock(0.24, 0.96, 0.02, 0.08, 0.18, 0.09) # Funda con pistola reglamentaria
$b.AddBlock(-0.22, 1.02, 0.06, 0.06, 0.09, 0.06) # Funda de esposas / cargador
# Brazos en postura firme de autoridad
$b.AddCylinder(-0.29, 1.30, 0, 0.075, 0.065, 0.24, 8)
$b.AddCylinder(-0.29, 1.06, 0.04, 0.065, 0.06, 0.24, 8)
$b.AddHand(-0.29, 0.90, 0.06, $false)
$b.AddCylinder(0.29, 1.30, 0, 0.075, 0.065, 0.24, 8)
$b.AddCylinder(0.29, 1.06, 0.04, 0.065, 0.06, 0.24, 8)
$b.AddHand(0.29, 0.90, 0.06, $true)
# Pantalon reglamentario recto
$b.AddCylinder(-0.13, 0.70, 0, 0.09, 0.08, 0.28, 8)
$b.AddCylinder(-0.13, 0.42, 0, 0.08, 0.075, 0.28, 8)
$b.AddCylinder(0.13, 0.70, 0, 0.09, 0.08, 0.28, 8)
$b.AddCylinder(0.13, 0.42, 0, 0.08, 0.075, 0.28, 8)
# Botas militares / servicio
$b.AddBoot(-0.13, 0.15, 0, 1.02, $false)
$b.AddBoot(0.13, 0.15, 0, 1.02, $false)
$b.Save("Assets/Models/Characters/PoliceOfficer.obj")
Write-Output "PoliceOfficer.obj human mesh OK"

# 5. MUUKIA ENTITY - ENTIDAD SOBRENATURAL (Figura ritual yaqui: craneo de venado con astas ramificadas, tenabaris en piernas, manto ceremonial y garras)
$b = [HumanoidMeshBuilder]::new()
# Altura imponente 2.30m
$yBase = 2.05
# Craneo oseo de venado (hocico alargado, pomulos angulares, cuencas oscuras)
$b.AddBlock(0, $yBase + 0.06, 0, 0.16, 0.18, 0.22) # Boveda craneal
$b.AddBlock(0, $yBase - 0.02, 0.18, 0.11, 0.10, 0.26) # Hocico oseo alargado
$b.AddBlock(-0.06, $yBase + 0.04, 0.09, 0.04, 0.05, 0.04) # Cuenca ocular izq
$b.AddBlock(0.06, $yBase + 0.04, 0.09, 0.04, 0.05, 0.04)  # Cuenca ocular der
# Mandibula inferior con colmillos
$b.AddBlock(0, $yBase - 0.09, 0.14, 0.08, 0.04, 0.22)
# Cornamenta ramificada de Venado (Antlers)
for ($side = -1; $side -le 1; $side += 2) {
    # Asta principal curvada
    $b.AddCylinder($side * 0.10, $yBase + 0.24, -0.02, 0.025, 0.035, 0.26, 6)
    $b.AddCylinder($side * 0.18, $yBase + 0.44, 0.05, 0.018, 0.025, 0.22, 6)
    $b.AddCylinder($side * 0.26, $yBase + 0.60, 0.12, 0.012, 0.018, 0.18, 6)
    # Puntas secundarias ramificadas
    $b.AddCylinder($side * 0.14, $yBase + 0.32, 0.10, 0.014, 0.020, 0.15, 6)
    $b.AddCylinder($side * 0.24, $yBase + 0.50, -0.02, 0.012, 0.018, 0.16, 6)
    # Cintas rojas rituales colgadas de las astas
    $b.AddBlock($side * 0.20, $yBase + 0.35, 0.08, 0.02, 0.25, 0.01)
}
# Cuello descarnado y largo
$b.AddCylinder(0, $yBase - 0.18, 0, 0.06, 0.07, 0.16, 8)
# Torso esqueletico / demacrado cubierto por manta ritual rasgada en tiras
$b.AddBlock(0, 1.55, 0, 0.44, 0.52, 0.24)
# Manta ceremonial andrajosa (shroud)
$b.AddCylinder(0, 1.15, 0, 0.26, 0.38, 0.65, 8)
# Tiras deshilachadas colgando
for ($i = -3; $i -le 3; $i++) {
    $b.AddBlock($i * 0.08, 0.68, 0.18, 0.04, 0.32, 0.02)
}
# Brazos sobrenaturalmente largos con garras
$b.AddCylinder(-0.32, 1.50, 0, 0.065, 0.055, 0.36, 8)
$b.AddCylinder(-0.36, 1.14, 0.05, 0.055, 0.045, 0.40, 8)
# Garras afiladas
for ($g = 0; $g -lt 5; $g++) {
    $b.AddBlock(-0.36 + ($g - 2) * 0.02, 0.90, 0.08 + $g * 0.01, 0.012, 0.10, 0.012)
}
$b.AddCylinder(0.32, 1.50, 0, 0.065, 0.055, 0.36, 8)
$b.AddCylinder(0.36, 1.14, 0.05, 0.055, 0.045, 0.40, 8)
for ($g = 0; $g -lt 5; $g++) {
    $b.AddBlock(0.36 + ($g - 2) * 0.02, 0.90, 0.08 + $g * 0.01, 0.012, 0.10, 0.012)
}
# Extremidades inferiores con Tenabaris Yaquis (capullos secos enrollados en las pantorrillas)
$b.AddCylinder(-0.14, 0.82, 0, 0.075, 0.065, 0.35, 8)
# Zona de Tenabaris: bobinas de capullos
for ($t = 0; $t -lt 5; $t++) {
    $b.AddCylinder(-0.14, 0.30 + $t * 0.07, 0, 0.095, 0.095, 0.05, 10)
}
$b.AddCylinder(0.14, 0.82, 0, 0.075, 0.065, 0.35, 8)
for ($t = 0; $t -lt 5; $t++) {
    $b.AddCylinder(0.14, 0.30 + $t * 0.07, 0, 0.095, 0.095, 0.05, 10)
}
# Pezunas de venado / pies sobrenaturales
$b.AddBlock(-0.14, 0.05, 0.04, 0.11, 0.08, 0.18)
$b.AddBlock(0.14, 0.05, 0.04, 0.11, 0.08, 0.18)
$b.Save("Assets/Models/Characters/MuukiaEntity.obj")
Write-Output "MuukiaEntity.obj supernatural mesh OK"

# 6. PACIENTE VENDADO RECOSTADO EN LA CAMA (GUSTAVO)
$b = [HumanoidMeshBuilder]::new()
# Cabeza con vendaje anatomico completo reposando en la almohada
$b.AddAnatomicalHead(0, 0.74, 0.70, 0.96, "bandage")
# Vendajes circulares envolviendo la frente y el craneo
$b.AddCylinder(0, 0.76, 0.70, 0.13, 0.135, 0.10, 10)
# Abertura facial para respirar y boca
$b.AddBlock(0, 0.71, 0.84, 0.08, 0.03, 0.02)
# Torso recostado con bata hospitalaria y vendajes toracicos
$b.AddBlock(0, 0.67, 0.32, 0.62, 0.22, 0.50)
$b.AddBlock(0, 0.63, -0.15, 0.56, 0.18, 0.46) # Pelvis
# Brazos vendados descansando
# Brazo derecho extendido con canula intravenosa (IV) visible en el dorso de la mano
$b.AddCylinder(0.36, 0.66, 0.30, 0.07, 0.065, 0.34, 8)
$b.AddCylinder(0.35, 0.64, 0.02, 0.06, 0.055, 0.32, 8)
$b.AddHand(0.33, 0.63, -0.18, $true)
# Parche de esparadrapo y canula IV en dorso de mano derecha
$b.AddBlock(0.33, 0.68, -0.17, 0.04, 0.015, 0.05)
$b.AddCylinder(0.33, 0.70, -0.17, 0.008, 0.008, 0.04, 6) # Mariposa/tubito
# Brazo izquierdo sobre el pecho
$b.AddCylinder(-0.36, 0.66, 0.30, 0.07, 0.065, 0.34, 8)
$b.AddCylinder(-0.25, 0.68, 0.12, 0.06, 0.055, 0.32, 8)
$b.AddHand(-0.10, 0.70, 0.15, $false)
# Piernas bajo las sabanas con pies vendados sobresaliendo al final
$b.AddCylinder(-0.15, 0.58, -0.60, 0.10, 0.085, 0.52, 8)
$b.AddCylinder(0.15, 0.58, -0.60, 0.10, 0.085, 0.52, 8)
# Pies vendados apuntando hacia arriba
$b.AddBlock(-0.15, 0.66, -0.92, 0.12, 0.18, 0.12)
$b.AddBlock(0.15, 0.66, -0.92, 0.12, 0.18, 0.12)
$b.Save("Assets/Models/Props/Patient_GustavoBandaged.obj")
Write-Output "Patient_GustavoBandaged.obj bed patient mesh OK"

