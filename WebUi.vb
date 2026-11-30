Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports System.Text
Imports Microsoft.Win32

Module WebUi
    Public Const SCHOOL_NAME As String = "Datamex College of Saint Adeline"
    Public Const SCHOOL_TAG As String = "Quality Education. A Brighter Future."

    Public Sub EnableModernBrowser(exeName As String)
        Try
            Dim keyPath As String = "Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION"
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(keyPath)
                key.SetValue(exeName, 11001, RegistryValueKind.DWord)
            End Using
        Catch
        End Try
    End Sub

    Public Function Esc(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("""", "&quot;")
    End Function

    Public Function ThemeCss() As String
        Dim css As New StringBuilder()
        css.Append("@font-face{font-family:'Geist';src:url('fonts/Geist-Regular.ttf') format('truetype');font-weight:400;font-style:normal;}")
        css.Append("@font-face{font-family:'Geist';src:url('fonts/Geist-Medium.ttf') format('truetype');font-weight:500;font-style:normal;}")
        css.Append("@font-face{font-family:'Geist';src:url('fonts/Geist-SemiBold.ttf') format('truetype');font-weight:600;font-style:normal;}")
        css.Append("@font-face{font-family:'Geist';src:url('fonts/Geist-Bold.ttf') format('truetype');font-weight:700;font-style:normal;}")

        ' Sign-up wizard — maroon accent + shadcn-like radius (inputs ~6px / rounded-md)
        css.Append("*{box-sizing:border-box;margin:0;padding:0;}")
        css.Append("html,body{height:100%;}")
        css.Append("body{font-family:'Geist','Segoe UI',sans-serif;")
        css.Append("background:#800020;color:#1F2937;overflow:hidden;}")
        css.Append("button,input,select,textarea{font-family:inherit;}")
        css.Append("input::-ms-clear,input::-ms-reveal{display:none;width:0;height:0;}")
        css.Append("select::-ms-expand{display:none;}")

        css.Append("@keyframes fadeSlideUp{from{opacity:0;transform:translateY(12px);}to{opacity:1;transform:translateY(0);}}")
        css.Append("@keyframes shakeX{0%,100%{transform:translateX(0);}20%,60%{transform:translateX(-4px);}40%,80%{transform:translateX(4px);}}")
        css.Append("@keyframes popMsg{from{opacity:0;transform:translateY(6px);}to{opacity:1;transform:translateY(0);}}")
        css.Append("@keyframes stepIn{from{opacity:0;transform:translateX(10px);}to{opacity:1;transform:translateX(0);}}")
        css.Append("@keyframes floatArt{0%,100%{transform:translateY(0);}50%{transform:translateY(-6px);}}")

        css.Append(".page{height:100%;overflow:hidden;padding:12px 34px 14px;position:relative;background:#800020;}")
        ' Gold academic patterns on maroon
        css.Append(".bg-pattern{position:absolute;left:0;top:0;right:0;bottom:0;z-index:0;pointer-events:none;")
        css.Append("background-image:")
        css.Append("repeating-linear-gradient(45deg,rgba(212,175,55,0.10) 0,rgba(212,175,55,0.10) 1px,transparent 1px,transparent 18px),")
        css.Append("repeating-linear-gradient(-45deg,rgba(212,175,55,0.08) 0,rgba(212,175,55,0.08) 1px,transparent 1px,transparent 18px),")
        css.Append("radial-gradient(circle at 20% 18%,rgba(212,175,55,0.16),transparent 26%),")
        css.Append("radial-gradient(circle at 82% 78%,rgba(212,175,55,0.12),transparent 30%);}")
        css.Append(".bg-ornament{position:absolute;z-index:0;pointer-events:none;opacity:0.55;animation:floatArt 5.5s ease-in-out infinite;}")
        css.Append(".bg-ornament.tl{left:18px;top:24px;width:120px;height:120px;}")
        css.Append(".bg-ornament.tr{right:18px;top:28px;width:110px;height:110px;animation-delay:0.8s;}")
        css.Append(".bg-ornament.bl{left:26px;bottom:18px;width:130px;height:100px;animation-delay:1.2s;}")
        css.Append(".bg-ornament.br{right:22px;bottom:16px;width:140px;height:110px;animation-delay:0.4s;}")
        css.Append(".page-inner{max-width:860px;margin:0 auto;position:relative;z-index:1;animation:fadeSlideUp 0.45s ease-out;}")

        css.Append(".head{display:table;width:100%;margin-bottom:8px;}")
        css.Append(".head .left{display:table-cell;vertical-align:middle;text-align:center;}")
        css.Append(".head .right{display:table-cell;vertical-align:middle;text-align:right;}")
        css.Append(".brand-stack{display:inline-block;text-align:center;position:relative;left:54px;}")
        css.Append(".brand-logo-wrap{width:132px;height:132px;margin:0 auto 8px;border-radius:999px;background:#FFFFFF;")
        css.Append("box-shadow:0 8px 20px rgba(0,0,0,0.22);overflow:hidden;position:relative;}")
        css.Append(".brand-logo{display:block;width:118px;height:118px;margin:7px auto 0;object-fit:contain;")
        css.Append("border:0;border-radius:0;background:transparent;box-shadow:none;}")
        css.Append(".brand-line{font-family:'RM Slabb W00 Regular',Georgia,serif;font-size:22px;font-weight:400;color:#F3D27A;letter-spacing:0.2px;")
        css.Append("text-shadow:0 2px 10px rgba(0,0,0,0.25);}")
        css.Append(".brand-sub{font-size:11px;color:#E8C96A;margin-top:2px;font-weight:500;}")
        css.Append(".chip{display:inline-block;font-size:11px;padding:7px 12px;border-radius:999px;")
        css.Append("border:1px solid rgba(243,210,122,0.45);background:rgba(255,255,255,0.14);")
        css.Append("color:#F8E7B0;box-shadow:0 10px 26px rgba(0,0,0,0.16),inset 0 1px 0 rgba(255,255,255,0.18);}")
        css.Append(".chip.ok{color:#D1FAE5;border-color:rgba(167,243,208,0.55);background:rgba(16,185,129,0.18);}")
        css.Append(".chip.err{color:#FECACA;border-color:rgba(254,202,202,0.55);background:rgba(220,38,38,0.18);}")

        ' Stepper
        css.Append(".stepper{display:table;width:100%;table-layout:fixed;margin:4px 0 12px;border-collapse:separate;border-spacing:0;}")
        css.Append(".stepper .s{display:table-cell;vertical-align:middle;text-align:center;position:relative;}")
        css.Append(".stepper .s .num{display:inline-block;width:28px;height:28px;line-height:28px;border-radius:999px;")
        css.Append("font-size:12px;font-weight:700;background:rgba(255,255,255,0.14);color:#E8C96A;border:1px solid rgba(243,210,122,0.35);}")
        css.Append(".stepper .s .lbl{display:block;margin-top:8px;font-size:12px;font-weight:600;color:#E2C46A;}")
        css.Append(".stepper .s.active .num{background:#D4AF37;color:#5C0017;border-color:#F3D27A;}")
        css.Append(".stepper .s.active .lbl{color:#F8E7B0;}")
        css.Append(".stepper .s.done .num{background:#D4AF37;color:#5C0017;border-color:#F3D27A;}")
        css.Append(".stepper .s.done .lbl{color:#F3D27A;}")
        css.Append(".stepper .bar{display:table-cell;vertical-align:middle;width:18%;padding:0 6px;}")
        css.Append(".stepper .bar i{display:block;height:2px;background:rgba(243,210,122,0.28);}")
        css.Append(".stepper .bar.done i{background:#D4AF37;}")

        css.Append(".panel{background:rgba(255,255,255,0.88);")
        css.Append("border:1px solid rgba(243,210,122,0.45);border-radius:22px;padding:18px 24px 14px;")
        css.Append("box-shadow:0 18px 40px rgba(0,0,0,0.22),inset 0 1px 0 rgba(255,255,255,0.9);}")
        css.Append(".panel h2{font-size:20px;font-weight:700;color:#5C0017;margin-bottom:4px;}")
        css.Append(".panel .sub{font-size:12px;color:#6B7280;margin-bottom:10px;}")

        css.Append(".step-pane{display:none;animation:stepIn 0.3s ease-out;}")
        css.Append(".step-pane.on{display:block;}")

        css.Append(".box{border:1px solid rgba(255,255,255,0.72);border-radius:18px;padding:16px;margin-top:8px;")
        css.Append("background:rgba(255,255,255,0.46);")
        css.Append("box-shadow:0 12px 28px rgba(31,41,55,0.07),inset 0 1px 0 rgba(255,255,255,0.72);}")
        css.Append(".box-title{font-size:13px;font-weight:700;color:#5C0017;margin-bottom:12px;}")

        css.Append(".grid{width:100%;border-collapse:separate;border-spacing:14px 0;margin-left:-14px;}")
        css.Append(".grid td{vertical-align:top;width:50%;padding-bottom:8px;}")
        css.Append(".grid td.full{width:100%;}")

        css.Append("label.f{display:block;font-size:12px;color:#374151;margin-bottom:6px;font-weight:600;}")
        ' shadcn-like: rounded-md ≈ 6px
        css.Append("input.f,select.f,textarea.f{width:100%;height:40px;border:1px solid rgba(255,255,255,0.75);border-radius:10px;")
        css.Append("padding:0 12px;font-size:13px;background:rgba(255,255,255,0.62);outline:none;color:#111827;")
        css.Append("box-shadow:0 6px 16px rgba(31,41,55,0.05),inset 0 1px 0 rgba(255,255,255,0.72);")
        css.Append("transition:border-color 0.15s ease,box-shadow 0.15s ease,background 0.15s ease;}")
        css.Append(".sel{position:relative;}")
        css.Append(".sel select.f{padding-right:42px;-webkit-appearance:none;appearance:none;background:transparent;}")
        css.Append(".sel .car{position:absolute;right:1px;top:1px;width:36px;height:38px;border-left:1px solid rgba(255,255,255,0.45);")
        css.Append("border-top-right-radius:10px;border-bottom-right-radius:10px;background:rgba(255,255,255,0.42);pointer-events:none;}")
        css.Append(".sel .car:after{content:'';position:absolute;left:50%;top:46%;width:8px;height:8px;margin:0;")
        css.Append("border-right:2px solid #5C0017;border-bottom:2px solid #5C0017;")
        css.Append("transform:translate(-50%,-60%) rotate(45deg);-ms-transform:translate(-50%,-60%) rotate(45deg);}")
        css.Append("textarea.f{height:88px;padding-top:10px;resize:none;border-radius:10px;}")
        css.Append("input.f:focus,select.f:focus,textarea.f:focus{border-color:#800020;")
        css.Append("background:rgba(255,255,255,0.82);box-shadow:0 0 0 3px rgba(128,0,32,0.08),0 10px 24px rgba(31,41,55,0.07);}")
        css.Append(".field-err{border-color:#DC2626 !important;box-shadow:0 0 0 3px rgba(220,38,38,0.12) !important;")
        css.Append("animation:shakeX 0.35s ease;}")
        css.Append(".hint-err{min-height:14px;font-size:11px;color:#DC2626;margin-top:4px;line-height:1.3;}")

        css.Append(".gender{padding-top:2px;}")
        css.Append(".gender .r{display:inline-block;position:relative;margin-right:16px;padding-left:24px;")
        css.Append("font-size:13px;color:#374151;cursor:pointer;line-height:18px;vertical-align:middle;}")
        css.Append(".gender .r input{position:absolute;left:0;top:0;width:16px;height:16px;margin:0;opacity:0;cursor:pointer;}")
        css.Append(".gender .r .dot{position:absolute;left:0;top:50%;width:16px;height:16px;margin-top:-8px;")
        css.Append("border:2px solid #800020;border-radius:50%;background:#FFFFFF;box-sizing:border-box;}")
        css.Append(".gender .r .dot i{position:absolute;left:50%;top:50%;width:8px;height:8px;margin-left:-4px;margin-top:-4px;")
        css.Append("border-radius:50%;background:#800020;display:none;}")
        css.Append(".gender .r input:checked + .dot i{display:block;}")

        css.Append(".review{font-size:13px;line-height:1.55;color:#374151;}")
        css.Append(".review .row{display:table;width:100%;margin-bottom:8px;}")
        css.Append(".review .k{display:table-cell;width:140px;color:#6B7280;font-weight:600;}")
        css.Append(".review .v{display:table-cell;color:#111827;}")

        css.Append(".actions{margin-top:4px;padding-top:10px;border-top:1px solid #F3F4F6;text-align:right;}")
        css.Append(".btn{border:none;cursor:pointer;border-radius:12px;font-weight:600;font-size:13px;")
        css.Append("height:40px;padding:0 18px;transition:background 0.15s ease,transform 0.12s ease,box-shadow 0.15s ease;}")
        css.Append(".btn:active{transform:scale(0.98);}")
        css.Append(".btn-primary{background:rgba(128,0,32,0.92);color:#FFFFFF;")
        css.Append("box-shadow:0 12px 26px rgba(31,41,55,0.14),inset 0 1px 0 rgba(255,255,255,0.18);}")
        css.Append(".btn-primary:hover{background:rgba(92,0,23,0.94);box-shadow:0 14px 28px rgba(31,41,55,0.16),inset 0 1px 0 rgba(255,255,255,0.2);}")
        css.Append(".btn-outline{background:rgba(255,255,255,0.54);color:#800020;border:1px solid rgba(255,255,255,0.76);margin-right:8px;")
        css.Append("box-shadow:0 10px 24px rgba(31,41,55,0.08),inset 0 1px 0 rgba(255,255,255,0.78);}")
        css.Append(".btn-outline:hover{background:rgba(255,255,255,0.66);}")
        css.Append(".btn-ghost{background:rgba(255,255,255,0.54);color:#6B7280;border:1px solid rgba(255,255,255,0.76);margin-right:8px;")
        css.Append("box-shadow:0 10px 24px rgba(31,41,55,0.08),inset 0 1px 0 rgba(255,255,255,0.78);}")
        css.Append(".btn-ghost:hover{background:rgba(255,255,255,0.66);}")
        css.Append(".msg{display:inline-block;margin-right:12px;font-size:12px;color:#6B7280;vertical-align:middle;}")
        css.Append(".msg.ok{color:#059669;animation:popMsg 0.35s ease-out;}")
        css.Append(".msg.err{color:#DC2626;animation:popMsg 0.35s ease-out;}")
        css.Append(".foot{margin-top:8px;text-align:center;font-size:11px;color:#E8C96A;}")
        Return css.ToString()
    End Function

    Public Function FillUpPageHtml(probeResult As String) As String
        Dim chipClass As String = ""
        Dim chipText As String = "Checking…"

        If Not String.IsNullOrEmpty(probeResult) Then
            Dim bits As String() = probeResult.Split("|"c)
            If bits.Length >= 1 AndAlso bits(0) = "OK" Then
                chipClass = " ok"
                chipText = "Connected"
            Else
                chipClass = " err"
                chipText = "Offline"
            End If
        End If

        Dim sb As New StringBuilder()
        sb.Append("<!DOCTYPE html><html><head><meta http-equiv='X-UA-Compatible' content='IE=edge'/>")
        sb.Append("<meta charset='utf-8'/><style>").Append(ThemeCss()).Append("</style></head><body>")
        sb.Append("<div class='page'>")
        sb.Append("<div class='bg-pattern'></div>")
        ' Academic gold vector ornaments
        sb.Append("<div class='bg-ornament tl'><svg xmlns='http://www.w3.org/2000/svg' width='120' height='120' viewBox='0 0 120 120'>")
        sb.Append("<circle cx='60' cy='60' r='46' fill='none' stroke='#D4AF37' stroke-width='2' opacity='0.55'/>")
        sb.Append("<path d='M30 70c8-18 22-28 30-28s22 10 30 28' fill='none' stroke='#F3D27A' stroke-width='2'/>")
        sb.Append("<path d='M42 74c5-10 12-16 18-16s13 6 18 16' fill='none' stroke='#D4AF37' stroke-width='1.5'/>")
        sb.Append("<path d='M48 48l12-8 12 8v10H48z' fill='#D4AF37' opacity='0.7'/>")
        sb.Append("<rect x='55' y='58' width='10' height='14' rx='1' fill='#F3D27A' opacity='0.8'/>")
        sb.Append("</svg></div>")
        sb.Append("<div class='bg-ornament tr'><svg xmlns='http://www.w3.org/2000/svg' width='110' height='110' viewBox='0 0 110 110'>")
        sb.Append("<path d='M18 72l37-22 37 22-37 18z' fill='none' stroke='#D4AF37' stroke-width='2'/>")
        sb.Append("<path d='M55 50V78' stroke='#F3D27A' stroke-width='2'/>")
        sb.Append("<circle cx='55' cy='42' r='8' fill='#D4AF37' opacity='0.75'/>")
        sb.Append("<path d='M28 74c8 8 19 13 27 13s19-5 27-13' fill='none' stroke='#E8C96A' stroke-width='1.5'/>")
        sb.Append("</svg></div>")
        sb.Append("<div class='bg-ornament bl'><svg xmlns='http://www.w3.org/2000/svg' width='130' height='100' viewBox='0 0 130 100'>")
        sb.Append("<path d='M20 78c10-28 24-42 45-42s35 14 45 42' fill='none' stroke='#D4AF37' stroke-width='2'/>")
        sb.Append("<path d='M34 78c8-18 18-28 31-28s23 10 31 28' fill='none' stroke='#F3D27A' stroke-width='1.5'/>")
        sb.Append("<path d='M18 30h40l-6 10H24z' fill='#D4AF37' opacity='0.55'/>")
        sb.Append("<path d='M72 30h40l-6 10H78z' fill='#F3D27A' opacity='0.55'/>")
        sb.Append("<rect x='58' y='22' width='14' height='34' rx='2' fill='none' stroke='#E8C96A' stroke-width='2'/>")
        sb.Append("</svg></div>")
        sb.Append("<div class='bg-ornament br'><svg xmlns='http://www.w3.org/2000/svg' width='140' height='110' viewBox='0 0 140 110'>")
        sb.Append("<path d='M24 78c0-22 18-40 46-40s46 18 46 40' fill='none' stroke='#D4AF37' stroke-width='2'/>")
        sb.Append("<path d='M40 78c0-14 12-26 30-26s30 12 30 26' fill='none' stroke='#F3D27A' stroke-width='1.5'/>")
        sb.Append("<circle cx='70' cy='34' r='10' fill='none' stroke='#E8C96A' stroke-width='2'/>")
        sb.Append("<path d='M60 34h20M70 24v20' stroke='#D4AF37' stroke-width='2'/>")
        sb.Append("<path d='M52 88h36' stroke='#F3D27A' stroke-width='2'/>")
        sb.Append("</svg></div>")

        sb.Append("<div class='page-inner'>")

        sb.Append("<div class='head'><div class='left'><div class='brand-stack'>")
        sb.Append("<div class='brand-logo-wrap'><img class='brand-logo' src='assets/school-logo.png' alt='College of Saint Adeline'/></div>")
        sb.Append("<div class='brand-line'>Datamex College of St. Adeline</div>")
        sb.Append("<div class='brand-sub'>Student Fill-up Portal</div></div></div>")
        sb.Append("<div class='right'><span class='chip").Append(chipClass).Append("'>").Append(Esc(chipText)).Append("</span></div></div>")

        sb.Append("<table class='stepper'><tr>")
        sb.Append("<td class='s active' id='st1'><span class='num'>1</span><span class='lbl'>Basic Details</span></td>")
        sb.Append("<td class='bar' id='b1'><i></i></td>")
        sb.Append("<td class='s' id='st2'><span class='num'>2</span><span class='lbl'>Contact Details</span></td>")
        sb.Append("<td class='bar' id='b2'><i></i></td>")
        sb.Append("<td class='s' id='st3'><span class='num'>3</span><span class='lbl'>Verification</span></td>")
        sb.Append("</tr></table>")

        sb.Append("<div class='panel'><form onsubmit='return false;' novalidate='novalidate'>")

        ' Step 1 — Basic Details
        sb.Append("<div class='step-pane on' id='pane1'>")
        sb.Append("<h2>Basic Details</h2>")
        sb.Append("<div class='sub'>Enter student identity and academic information.</div>")
        sb.Append("<table class='grid'><tr>")
        sb.Append("<td><label class='f'>Student Number *</label><input class='f' id='num' maxlength='30' placeholder='e.g. 2026-0001'/>")
        sb.Append("<div class='hint-err' id='err-num'></div></td>")
        sb.Append("<td><label class='f'>First Name *</label><input class='f' id='fn' maxlength='50' placeholder='Enter first name'/>")
        sb.Append("<div class='hint-err' id='err-fn'></div></td></tr><tr>")
        sb.Append("<td><label class='f'>Last Name *</label><input class='f' id='ln' maxlength='50' placeholder='Enter last name'/>")
        sb.Append("<div class='hint-err' id='err-ln'></div></td>")
        sb.Append("<td><label class='f'>Middle Name</label><input class='f' id='mn' maxlength='50' placeholder='Optional'/>")
        sb.Append("<div class='hint-err' id='err-mn'></div></td></tr></table>")

        sb.Append("<div class='box'><div class='box-title'>Academic details</div>")
        sb.Append("<table class='grid'><tr>")
        sb.Append("<td><label class='f'>Course *</label><div class='sel'><select class='f' id='course'>")
        sb.Append("<option value=''>Select course</option><option>BSIT</option><option>BSCS</option><option>BSIS</option><option>BSBA</option>")
        sb.Append("<option>BSED</option><option>BEED</option><option>BSCrim</option><option>BSHM</option></select><span class='car'></span></div>")
        sb.Append("<div class='hint-err' id='err-course'></div></td>")
        sb.Append("<td><label class='f'>Year Level *</label><div class='sel'><select class='f' id='year'>")
        sb.Append("<option value=''>Select year</option><option>1st Year</option><option>2nd Year</option><option>3rd Year</option><option>4th Year</option></select><span class='car'></span></div>")
        sb.Append("<div class='hint-err' id='err-year'></div></td></tr><tr>")
        sb.Append("<td><label class='f'>Section *</label><input class='f' id='sec' maxlength='20' placeholder='e.g. A'/>")
        sb.Append("<div class='hint-err' id='err-sec'></div></td>")
        sb.Append("<td><label class='f'>Gender *</label><div class='gender'>")
        sb.Append("<label class='r'><input type='radio' name='gender' id='g-male' value='Male'/><span class='dot'><i></i></span>Male</label>")
        sb.Append("<label class='r'><input type='radio' name='gender' id='g-female' value='Female'/><span class='dot'><i></i></span>Female</label>")
        sb.Append("<label class='r'><input type='radio' name='gender' id='g-na' value='Prefer not to say'/><span class='dot'><i></i></span>Prefer not to say</label>")
        sb.Append("</div><div class='hint-err' id='err-gender'></div></td></tr></table></div>")

        sb.Append("<div class='actions'>")
        sb.Append("<button type='button' class='btn btn-primary' onclick='goStep(2)'>Save &amp; Next</button>")
        sb.Append("</div></div>")

        ' Step 2 — Contact
        sb.Append("<div class='step-pane' id='pane2'>")
        sb.Append("<h2>Contact Details</h2>")
        sb.Append("<div class='sub'>How can the campus reach this student?</div>")
        sb.Append("<table class='grid'><tr>")
        sb.Append("<td><label class='f'>Contact Number *</label><input class='f' id='contact' maxlength='11' placeholder='09XXXXXXXXX'/>")
        sb.Append("<div class='hint-err' id='err-contact'></div></td>")
        sb.Append("<td><label class='f'>Email *</label><input class='f' id='email' maxlength='100' placeholder='name@email.com'/>")
        sb.Append("<div class='hint-err' id='err-email'></div></td></tr><tr>")
        sb.Append("<td colspan='2' class='full'><label class='f'>Address *</label><textarea class='f' id='addr' maxlength='255' placeholder='House no., street, barangay, city'></textarea>")
        sb.Append("<div class='hint-err' id='err-addr'></div></td></tr></table>")
        sb.Append("<div class='actions'>")
        sb.Append("<button type='button' class='btn btn-outline' onclick='goStep(1)'>Back</button>")
        sb.Append("<button type='button' class='btn btn-primary' onclick='goStep(3)'>Save &amp; Next</button>")
        sb.Append("</div></div>")

        ' Step 3 — Verification
        sb.Append("<div class='step-pane' id='pane3'>")
        sb.Append("<h2>Verification</h2>")
        sb.Append("<div class='sub'>Review the details below, then submit registration.</div>")
        sb.Append("<div class='box'><div class='box-title'>Summary</div><div class='review' id='review'></div></div>")
        sb.Append("<div class='actions'>")
        sb.Append("<span id='status' class='msg'></span>")
        sb.Append("<button type='button' class='btn btn-outline' onclick='goStep(2)'>Back</button>")
        sb.Append("<button type='button' class='btn btn-primary' onclick='saveStudent()'>Submit registration</button>")
        sb.Append("</div></div>")

        sb.Append("</form></div>")
        sb.Append("</div></div>")

        sb.Append("<script>")
        sb.Append("var step=1;")
        sb.Append("function val(id){return document.getElementById(id).value.replace(/^\s+|\s+$/g,'');}")
        sb.Append("function genderVal(){var r=document.getElementsByName('gender');for(var i=0;i<r.length;i++){if(r[i].checked)return r[i].value;}return '';}")
        sb.Append("function setErr(id,msg){var el=document.getElementById(id);var er=document.getElementById('err-'+id);")
        sb.Append("if(id==='gender'){er.innerText=msg||'';return;}")
        sb.Append("el.className=el.className.replace(' field-err','');if(msg){el.className+=' field-err';er.innerText=msg;}else{er.innerText='';}}")
        sb.Append("function setStatus(m,ok){var s=document.getElementById('status');s.className='msg '+(ok?'ok':'err');s.innerText=m;}")
        sb.Append("function clearForm(){['num','fn','ln','mn','sec','contact','email','addr'].forEach(function(i){document.getElementById(i).value='';setErr(i,'');});")
        sb.Append("['course','year'].forEach(function(i){document.getElementById(i).selectedIndex=0;setErr(i,'');});")
        sb.Append("var r=document.getElementsByName('gender');for(var i=0;i<r.length;i++)r[i].checked=false;setErr('gender','');")
        sb.Append("setStatus('',true);goStep(1);}")
        sb.Append("document.getElementById('contact').onkeypress=function(e){var k=e.keyCode||e.which;if(k<48||k>57){e.returnValue=false;return false;}};")
        sb.Append("document.getElementById('contact').onkeyup=function(){this.value=this.value.replace(/[^0-9]/g,'').substring(0,11);};")

        sb.Append("function setStepper(n){step=n;")
        sb.Append("for(var i=1;i<=3;i++){var st=document.getElementById('st'+i);var pn=document.getElementById('pane'+i);")
        sb.Append("st.className='s'+(i<n?' done':(i===n?' active':''));")
        sb.Append("pn.className='step-pane'+(i===n?' on':'');}")
        sb.Append("document.getElementById('b1').className='bar'+(n>1?' done':'');")
        sb.Append("document.getElementById('b2').className='bar'+(n>2?' done':'');}")

        sb.Append("function validateStep(n){var ok=true;function req(id,label){if(!val(id)){setErr(id,label+' is required.');ok=false;}else{setErr(id,'');}}")
        sb.Append("if(n===1){req('num','Student number');req('fn','First name');req('ln','Last name');")
        sb.Append("req('course','Course');req('year','Year level');req('sec','Section');")
        sb.Append("var g=genderVal();if(!g){setErr('gender','Gender is required.');ok=false;}else{setErr('gender','');}")
        sb.Append("var nm=val('num');if(nm && nm.length<3){setErr('num','Student number must be at least 3 characters.');ok=false;}}")
        sb.Append("if(n===2){req('contact','Contact number');req('email','Email');req('addr','Address');")
        sb.Append("var ct=val('contact');if(ct){if(!/^[0-9]+$/.test(ct)){setErr('contact','Digits only (0-9).');ok=false;}")
        sb.Append("else if(ct.length!==11){setErr('contact','Contact must be exactly 11 digits.');ok=false;}")
        sb.Append("else if(ct.charAt(0)!=='0'){setErr('contact','Contact must start with 0.');ok=false;}}")
        sb.Append("var em=val('email');if(em && (em.indexOf('@')<1 || em.indexOf('.')<3)){setErr('email','Enter a valid email address.');ok=false;}}")
        sb.Append("return ok;}")

        sb.Append("function buildReview(){function row(k,v){return ""<div class='row'><div class='k'>""+k+""</div><div class='v'>""+(v||'-')+""</div></div>"";}")
        sb.Append("var html='';html+=row('Student No.',val('num'));html+=row('Name',val('fn')+' '+val('mn')+' '+val('ln'));")
        sb.Append("html+=row('Course',val('course'));html+=row('Year',val('year'));html+=row('Section',val('sec'));")
        sb.Append("html+=row('Gender',genderVal());html+=row('Contact',val('contact'));html+=row('Email',val('email'));")
        sb.Append("html+=row('Address',val('addr'));document.getElementById('review').innerHTML=html;}")

        sb.Append("function goStep(n){if(n>step){for(var i=step;i<n;i++){if(!validateStep(i))return;}}")
        sb.Append("if(n===3)buildReview();setStepper(n);setStatus('',true);}")

        sb.Append("function saveStudent(){if(!validateStep(1)||!validateStep(2)){goStep(1);return;}")
        sb.Append("try{var r=window.external.SaveStudent(val('num'),val('fn'),val('ln'),val('mn'),val('course'),val('year'),val('sec'),genderVal(),val('contact'),val('email'),val('addr'));")
        sb.Append("if(r==='OK'){clearForm();setStatus('Registration saved.',true);}else{setStatus(r,false);}}catch(e){setStatus(e.message,false);}}")
        sb.Append("</script></body></html>")
        Return sb.ToString()
    End Function
End Module

<ComVisible(True)>
Public Class FillUpPageHost
    Public Function SaveStudent(num As String, fn As String, ln As String, mn As String,
                                course As String, year As String, sec As String, gender As String,
                                contact As String, email As String, addr As String) As String
        If String.IsNullOrWhiteSpace(num) OrElse String.IsNullOrWhiteSpace(fn) OrElse
           String.IsNullOrWhiteSpace(ln) OrElse String.IsNullOrWhiteSpace(sec) OrElse
           String.IsNullOrWhiteSpace(course) OrElse String.IsNullOrWhiteSpace(year) OrElse
           String.IsNullOrWhiteSpace(gender) OrElse String.IsNullOrWhiteSpace(contact) OrElse
           String.IsNullOrWhiteSpace(email) OrElse String.IsNullOrWhiteSpace(addr) Then
            Return "Please complete all required fields."
        End If
        If num.Trim().Length < 3 Then Return "Student number is too short."
        If email.IndexOf("@"c) < 1 OrElse email.IndexOf("."c) < 3 Then Return "Enter a valid email address."
        Dim digits As String = ""
        For Each ch As Char In contact
            If Char.IsDigit(ch) Then digits &= ch
        Next
        If digits.Length <> 11 OrElse Not digits.StartsWith("0") Then
            Return "Contact must be exactly 11 digits and start with 0."
        End If
        contact = digits

        Try
            Using con As SqlConnection = Connection.OpenConnection()
                Dim sql As String =
                    "INSERT INTO Students " &
                    "(StudentNumber, FirstName, LastName, MiddleName, Course, YearLevel, Section, Gender, ContactNumber, Email, Address) " &
                    "VALUES (@num, @fn, @ln, @mn, @course, @year, @sec, @gender, @contact, @email, @addr)"
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@num", num.Trim())
                    cmd.Parameters.AddWithValue("@fn", fn.Trim())
                    cmd.Parameters.AddWithValue("@ln", ln.Trim())
                    cmd.Parameters.AddWithValue("@mn", If(String.IsNullOrWhiteSpace(mn), CType(DBNull.Value, Object), mn.Trim()))
                    cmd.Parameters.AddWithValue("@course", course)
                    cmd.Parameters.AddWithValue("@year", year)
                    cmd.Parameters.AddWithValue("@sec", sec.Trim())
                    cmd.Parameters.AddWithValue("@gender", gender)
                    cmd.Parameters.AddWithValue("@contact", If(String.IsNullOrWhiteSpace(contact), CType(DBNull.Value, Object), contact.Trim()))
                    cmd.Parameters.AddWithValue("@email", If(String.IsNullOrWhiteSpace(email), CType(DBNull.Value, Object), email.Trim()))
                    cmd.Parameters.AddWithValue("@addr", If(String.IsNullOrWhiteSpace(addr), CType(DBNull.Value, Object), addr.Trim()))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return "OK"
        Catch ex As Exception
            Return "Database error: " & ex.Message
        End Try
    End Function
End Class
