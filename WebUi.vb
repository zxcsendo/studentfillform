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
        css.Append("*{box-sizing:border-box;margin:0;padding:0;}")
        css.Append("html,body{height:100%;}")
        css.Append("body{font-family:'Segoe UI','Trebuchet MS',sans-serif;background:#f4eef1;color:#1c1c1e;overflow:hidden;}")
        css.Append("button,input,select,textarea{font-family:inherit;}")
        css.Append("input::-ms-clear,input::-ms-reveal{display:none;width:0;height:0;}")
        css.Append(".bg{position:fixed;inset:0;z-index:0;")
        css.Append("background:radial-gradient(ellipse at 18% 0%,rgba(128,0,32,0.15),transparent 46%),")
        css.Append("radial-gradient(ellipse at 92% 8%,rgba(128,0,32,0.09),transparent 42%),")
        css.Append("linear-gradient(180deg,#ffffff 0%,#f7f1f3 52%,#f0e6ea 100%);}")
        css.Append(".stage{position:relative;z-index:1;height:100%;overflow:auto;}")
        css.Append(".topbar{position:sticky;top:0;z-index:20;padding:16px 22px 12px;")
        css.Append("background:linear-gradient(180deg,rgba(255,255,255,0.96),rgba(255,255,255,0.88));")
        css.Append("border-bottom:1px solid rgba(234,223,227,0.9);backdrop-filter:blur(6px);}")
        css.Append(".topbar-inner{max-width:880px;margin:0 auto;display:table;width:100%;}")
        css.Append(".brand{display:table-cell;vertical-align:middle;}")
        css.Append(".brand .name{font-family:Georgia,'Times New Roman',serif;font-size:16px;color:#800020;line-height:1.2;}")
        css.Append(".brand .tag{font-size:11px;color:#6e6e76;margin-top:3px;}")
        css.Append(".chip{display:table-cell;vertical-align:middle;text-align:right;}")
        css.Append(".chip span{display:inline-block;font-size:11px;padding:7px 12px;border-radius:999px;")
        css.Append("border:1px solid #eadfe3;background:rgba(255,255,255,0.92);color:#6e6e76;}")
        css.Append(".chip span.ok{color:#167846;border-color:#cfe8d8;background:#f3faf6;}")
        css.Append(".chip span.err{color:#800020;border-color:#f0d0d8;background:#fff5f7;}")
        css.Append(".wrap{max-width:880px;margin:0 auto;padding:18px 22px 36px;}")
        css.Append(".hero{margin:6px 0 18px;}")
        css.Append(".hero .kicker{font-size:11px;font-weight:bold;letter-spacing:1.2px;text-transform:uppercase;color:#800020;margin-bottom:6px;}")
        css.Append(".hero h1{font-family:Georgia,'Times New Roman',serif;font-size:32px;font-weight:normal;color:#800020;line-height:1.15;}")
        css.Append(".hero p{margin-top:8px;font-size:13px;color:#6e6e76;max-width:520px;line-height:1.45;}")
        css.Append(".card{background:rgba(255,255,255,0.95);border:1px solid #eadfe3;border-radius:18px;padding:24px 24px 20px;")
        css.Append("box-shadow:0 18px 40px rgba(70,10,25,0.08);}")
        css.Append(".section{display:table;width:100%;margin:4px 0 14px;}")
        css.Append(".section .t{display:table-cell;vertical-align:middle;font-size:12px;font-weight:bold;color:#800020;")
        css.Append("text-transform:uppercase;letter-spacing:1px;white-space:nowrap;padding-right:12px;}")
        css.Append(".section .line{display:table-cell;vertical-align:middle;width:100%;")
        css.Append("border-top:1px solid #f0e6ea;}")
        css.Append(".grid{width:100%;border-collapse:separate;border-spacing:14px 0;margin-left:-14px;}")
        css.Append(".grid td{vertical-align:top;width:50%;padding-bottom:14px;}")
        css.Append("label.f{display:block;font-size:11px;color:#6e6e76;margin-bottom:5px;}")
        css.Append("input.f,select.f,textarea.f{width:100%;height:42px;border:1px solid #e3d6db;border-radius:999px;")
        css.Append("padding:0 14px;font-size:13px;background:#fff;outline:none;color:#1c1c1e;}")
        css.Append("textarea.f{height:84px;padding-top:10px;resize:none;border-radius:16px;}")
        css.Append("input.f:focus,select.f:focus,textarea.f:focus{border-color:#800020;box-shadow:0 0 0 3px rgba(128,0,32,0.12);}")
        css.Append(".field-err{border-color:#800020 !important;box-shadow:0 0 0 3px rgba(128,0,32,0.12) !important;}")
        css.Append(".hint-err{min-height:15px;font-size:11px;color:#800020;margin-top:4px;line-height:1.3;}")
        css.Append(".actions{margin-top:6px;padding-top:16px;border-top:1px solid #f0e6ea;}")
        css.Append(".btn{border:none;cursor:pointer;border-radius:999px;font-weight:bold;}")
        css.Append(".btn-primary{background:#800020;color:#fff;height:46px;padding:0 24px;font-size:13px;")
        css.Append("box-shadow:0 10px 22px rgba(128,0,32,0.28);}")
        css.Append(".btn-primary:hover{background:#5c0017;}")
        css.Append(".btn-ghost{background:rgba(255,255,255,0.9);color:#800020;border:1px solid rgba(128,0,32,0.22);")
        css.Append("height:46px;padding:0 18px;margin-left:8px;}")
        css.Append(".btn-ghost:hover{background:#fff5f7;}")
        css.Append(".msg{display:inline-block;margin-left:14px;font-size:12px;color:#6e6e76;vertical-align:middle;}")
        css.Append(".msg.ok{color:#167846;}.msg.err{color:#800020;}")
        css.Append(".foot{margin-top:14px;font-size:11px;color:#8a8488;text-align:center;}")
        Return css.ToString()
    End Function

    Public Function FillUpPageHtml(probeResult As String) As String
        Dim chipClass As String = ""
        Dim chipText As String = Connection.GetDisplayTarget()
        If Not String.IsNullOrEmpty(probeResult) Then
            Dim bits As String() = probeResult.Split("|"c)
            If bits.Length >= 1 AndAlso bits(0) = "OK" Then
                chipClass = " ok"
                Dim n As String = If(bits.Length > 1, bits(1), "?")
                chipText = "Connected · " & n & " students · " & Connection.GetDisplayTarget()
            Else
                chipClass = " err"
                Dim errMsg As String = If(bits.Length > 1, bits(1), "Cannot reach SQL")
                If errMsg.Length > 60 Then errMsg = errMsg.Substring(0, 57) & "..."
                chipText = "Offline · " & errMsg
            End If
        End If

        Dim sb As New StringBuilder()
        sb.Append("<!DOCTYPE html><html><head><meta http-equiv='X-UA-Compatible' content='IE=edge'/>")
        sb.Append("<meta charset='utf-8'/><style>").Append(ThemeCss()).Append("</style></head><body>")
        sb.Append("<div class='bg'></div><div class='stage'>")

        sb.Append("<div class='topbar'><div class='topbar-inner'>")
        sb.Append("<div class='brand'><div class='name'>").Append(Esc(SCHOOL_NAME)).Append("</div>")
        sb.Append("<div class='tag'>").Append(Esc(SCHOOL_TAG)).Append("</div></div>")
        sb.Append("<div class='chip'><span class='").Append(chipClass.Trim()).Append("'>").Append(Esc(chipText)).Append("</span></div>")
        sb.Append("</div></div>")

        sb.Append("<div class='wrap'>")
        sb.Append("<div class='hero'><div class='kicker'>Student services</div>")
        sb.Append("<h1>Registration fill-up</h1>")
        sb.Append("<p>Complete the form below. Submitted records sync to the shared campus database for the registrar.</p></div>")

        sb.Append("<div class='card'><form onsubmit='return saveStudent();' novalidate='novalidate'>")

        sb.Append("<div class='section'><div class='t'>Student identity</div><div class='line'></div></div>")
        sb.Append("<table class='grid'><tr>")
        sb.Append("<td><label class='f'>Student Number *</label><input class='f' id='num' maxlength='30' placeholder='e.g. 2026-0001'/>")
        sb.Append("<div class='hint-err' id='err-num'></div></td>")
        sb.Append("<td><label class='f'>First Name *</label><input class='f' id='fn' maxlength='50' placeholder='Enter first name'/>")
        sb.Append("<div class='hint-err' id='err-fn'></div></td></tr><tr>")
        sb.Append("<td><label class='f'>Last Name *</label><input class='f' id='ln' maxlength='50' placeholder='Enter last name'/>")
        sb.Append("<div class='hint-err' id='err-ln'></div></td>")
        sb.Append("<td><label class='f'>Middle Name</label><input class='f' id='mn' maxlength='50' placeholder='Optional'/>")
        sb.Append("<div class='hint-err' id='err-mn'></div></td></tr></table>")

        sb.Append("<div class='section'><div class='t'>Academic details</div><div class='line'></div></div>")
        sb.Append("<table class='grid'><tr>")
        sb.Append("<td><label class='f'>Course *</label><select class='f' id='course'>")
        sb.Append("<option value=''>Select course</option><option>BSIT</option><option>BSCS</option><option>BSIS</option><option>BSBA</option>")
        sb.Append("<option>BSED</option><option>BEED</option><option>BSCrim</option><option>BSHM</option></select>")
        sb.Append("<div class='hint-err' id='err-course'></div></td>")
        sb.Append("<td><label class='f'>Year Level *</label><select class='f' id='year'>")
        sb.Append("<option value=''>Select year</option><option>1st Year</option><option>2nd Year</option><option>3rd Year</option><option>4th Year</option></select>")
        sb.Append("<div class='hint-err' id='err-year'></div></td></tr><tr>")
        sb.Append("<td><label class='f'>Section *</label><input class='f' id='sec' maxlength='20' placeholder='e.g. A'/>")
        sb.Append("<div class='hint-err' id='err-sec'></div></td>")
        sb.Append("<td><label class='f'>Gender *</label><select class='f' id='gender'><option value=''>Select gender</option><option>Male</option><option>Female</option>")
        sb.Append("<option>Prefer not to say</option></select>")
        sb.Append("<div class='hint-err' id='err-gender'></div></td></tr></table>")

        sb.Append("<div class='section'><div class='t'>Contact</div><div class='line'></div></div>")
        sb.Append("<table class='grid'><tr>")
        sb.Append("<td><label class='f'>Contact Number *</label><input class='f' id='contact' maxlength='11' placeholder='09XXXXXXXXX'/>")
        sb.Append("<div class='hint-err' id='err-contact'></div></td>")
        sb.Append("<td><label class='f'>Email *</label><input class='f' id='email' maxlength='100' placeholder='name@email.com'/>")
        sb.Append("<div class='hint-err' id='err-email'></div></td></tr><tr>")
        sb.Append("<td colspan='2'><label class='f'>Address *</label><textarea class='f' id='addr' maxlength='255' placeholder='House no., street, barangay, city'></textarea>")
        sb.Append("<div class='hint-err' id='err-addr'></div></td></tr></table>")

        sb.Append("<div class='actions'>")
        sb.Append("<button type='submit' class='btn btn-primary'>Submit registration</button>")
        sb.Append("<button type='button' class='btn btn-ghost' onclick='clearForm()'>Clear form</button>")
        sb.Append("<span id='status' class='msg'></span></div></form></div>")
        sb.Append("<div class='foot'>Records are saved to the shared SQL database used by the campus registrar.</div>")
        sb.Append("</div></div>")

        sb.Append("<script>")
        sb.Append("function val(id){return document.getElementById(id).value.replace(/^\s+|\s+$/g,'');}")
        sb.Append("function setErr(id,msg){var el=document.getElementById(id);var er=document.getElementById('err-'+id);")
        sb.Append("el.className=el.className.replace(' field-err','');if(msg){el.className+=' field-err';er.innerText=msg;}else{er.innerText='';}}")
        sb.Append("function setStatus(m,ok){var s=document.getElementById('status');s.className='msg '+(ok?'ok':'err');s.innerText=m;}")
        sb.Append("function clearForm(){['num','fn','ln','mn','sec','contact','email','addr'].forEach(function(i){document.getElementById(i).value='';setErr(i,'');});")
        sb.Append("['course','year','gender'].forEach(function(i){document.getElementById(i).selectedIndex=0;setErr(i,'');});setStatus('',true);}")
        sb.Append("document.getElementById('contact').onkeypress=function(e){var k=e.keyCode||e.which;if(k<48||k>57){e.returnValue=false;return false;}};")
        sb.Append("document.getElementById('contact').onkeyup=function(){this.value=this.value.replace(/[^0-9]/g,'').substring(0,11);};")
        sb.Append("function validate(){var ok=true;")
        sb.Append("function req(id,label){if(!val(id)){setErr(id,label+' is required.');ok=false;}else{setErr(id,'');}}")
        sb.Append("req('num','Student number');req('fn','First name');req('ln','Last name');")
        sb.Append("req('course','Course');req('year','Year level');req('sec','Section');req('gender','Gender');")
        sb.Append("req('contact','Contact number');req('email','Email');req('addr','Address');")
        sb.Append("var nm=val('num');if(nm && nm.length<3){setErr('num','Student number must be at least 3 characters.');ok=false;}")
        sb.Append("var ct=val('contact');if(ct){if(!/^[0-9]+$/.test(ct)){setErr('contact','Digits only (0-9).');ok=false;}")
        sb.Append("else if(ct.length!==11){setErr('contact','Contact must be exactly 11 digits.');ok=false;}")
        sb.Append("else if(ct.charAt(0)!=='0'){setErr('contact','Contact must start with 0.');ok=false;}}")
        sb.Append("var em=val('email');if(em && (em.indexOf('@')<1 || em.indexOf('.')<3)){setErr('email','Enter a valid email address.');ok=false;}")
        sb.Append("if(!ok)setStatus('Please fix the highlighted fields.',false);else setStatus('',true);return ok;}")
        sb.Append("function saveStudent(){if(!validate())return false;try{var r=window.external.SaveStudent(val('num'),val('fn'),val('ln'),val('mn'),val('course'),val('year'),val('sec'),val('gender'),val('contact'),val('email'),val('addr'));")
        sb.Append("if(r==='OK'){clearForm();setStatus('Registration saved.',true);}else{setStatus(r,false);}}catch(e){setStatus(e.message,false);}return false;}")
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
