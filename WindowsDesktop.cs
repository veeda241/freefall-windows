using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
class Desktop : Form {
    Color ink = Color.FromArgb(25,43,66);
    Control Put(Control c,string text,int x,int y,int w,int h) {
        c.Text=text; c.SetBounds(x,y,w,h); Controls.Add(c); return c;
    }
    Desktop() {
        Text="Freefall | Windows Preview"; Font=new Font("Segoe UI",11);
        AutoScaleMode=AutoScaleMode.Dpi; BackColor=Color.FromArgb(244,248,251);
        ForeColor=ink; FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false; StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(600,505);
        Put(new Label(),"Freefall",30,20,280,50).Font=new Font("Segoe UI",24,FontStyle.Bold);
        Put(new Label(),"WINDOWS   /   PREVIEW",394,37,190,25).ForeColor=Color.Teal;
        Put(new Label(),"Session",32,86,200,25);
        Put(new Label(),"Gemini model",300,86,250,25);
        var mode=(ComboBox)Put(new ComboBox(),"",32,113,250,32);
        mode.DropDownStyle=ComboBoxStyle.DropDownList;
        mode.Items.AddRange(new string[]{"Offline demo","Gemini - plan only","Gemini - live control"});
        var model=(TextBox)Put(new TextBox(),"gemini-3.1-flash-lite",300,113,266,32);
        Put(new Label(),"Gemini API key   /   optional if set in environment",32,159,530,25);
        var key=(TextBox)Put(new TextBox(),"",32,185,534,32);
        key.UseSystemPasswordChar=true;
        Put(new Label(),"Task",32,232,530,25);
        var task=(TextBox)Put(new TextBox(),"",32,259,534,32);
        var notice=Put(new Label(),"",32,306,534,86);
        var run=(Button)Put(new Button(),"",32,400,534,48);
        run.BackColor=Color.Teal; run.ForeColor=Color.White; run.FlatStyle=FlatStyle.Flat;
        var status=Put(new Label(),"Results appear in a separate console.",32,462,540,30);
        mode.SelectedIndexChanged+=delegate {
            bool cloud=mode.SelectedIndex>0;
            key.Enabled=model.Enabled=task.Enabled=cloud;
            notice.Text=cloud ? "Gemini receives screenshots and task text. Charges may apply. Hide sensitive content first. Local logs may contain private data." :
                "The scripted demo captures your screen locally and previews actions. It sends nothing to Gemini and never clicks or types.";
            run.Text=new string[]{"Run offline demo","Preview plan","Review live control in console"}[mode.SelectedIndex];
        };
        mode.SelectedIndex=0;
        run.Click+=delegate {
            int i=mode.SelectedIndex;
            string prompt=task.Text.Trim(), name=model.Text.Trim();
            if(i>0 && (prompt=="" || !System.Text.RegularExpressions.Regex.IsMatch(name,@"^[\w.-]+$") ||
                (key.Text.Trim()=="" && String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY"))))) {
                MessageBox.Show("Enter a task, a Gemini model ID and an API key."); return;
            }
            if(i>0 && MessageBox.Show("Send your screen and task to Gemini for this session?"+(i==2?" Live control can click and type. Press Esc twice to stop.":""),"Confirm sharing",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            try {
                var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FreefallPreview");
                Directory.CreateDirectory(dir);
                var p=new ProcessStartInfo(Path.Combine(Application.StartupPath,"Engine.exe"),
                    "run --decider local "+(i==2?"--live":"--dry-run")+" --provider "+(i==0?"fake:demo":"gemini:"+name)+" --text="+Quote(i==0?"hi":prompt));
                p.UseShellExecute=false; p.WorkingDirectory=dir;
                if(i>0 && key.Text.Trim()!="") p.EnvironmentVariables["GEMINI_API_KEY"]=key.Text.Trim();
                key.Clear();
                if(i==0){p.RedirectStandardOutput=true;p.CreateNoWindow=true;} var child=Process.Start(p); var report=i==0?child.StandardOutput.ReadToEndAsync():null;
                run.Enabled=false; WindowState=FormWindowState.Minimized;
                var timer=new Timer{Interval=400};
                timer.Tick+=delegate {
                    if(!child.HasExited) return;
                    timer.Stop(); timer.Dispose();
                    status.Text="Exit code "+child.ExitCode+"  |  Logs in %LOCALAPPDATA%\\FreefallPreview\\runs";
                    if(report!=null) MessageBox.Show(this,report.Result,Text); child.Dispose(); run.Enabled=true; WindowState=FormWindowState.Normal;
                };
                timer.Start();
            } catch(Exception ex) { MessageBox.Show(ex.Message); }
        };
    }
    static string Quote(string s) {
        string result="\""; int n=0;
        foreach(char ch in s) {
            if(ch=='\\'){n++;continue;}
            result+=new string('\\',ch=='"'?2*n+1:n)+ch; n=0;
        }
        return result+new string('\\',2*n)+"\"";
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.Run(new Desktop()); }
}

