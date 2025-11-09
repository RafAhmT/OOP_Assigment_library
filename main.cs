namespace OOP_Assigment_classlib
{
    public class textdraw
    {
        nullcheck nullcheck = new nullcheck();
        public void drawmultoption(List<string> text)
        {

            if (nullcheck.nullchecklist(text) == true)
            {
                nullcheck.listreplacer(text);
            }
            for (int i = 0; i < text.Count; i++)
            {
                drawtext($"[{text[i].ToString()}]");
            }
        }
        public void drawmultext(List<string> text)
        {

            if (nullcheck.nullchecklist(text) == true)
            {
                nullcheck.listreplacer(text);
            }
            for (int i = 0; i < text.Count; i++)
            {
                drawtext($"{text[i].ToString()}");
            }
        }

        public void drawtitle(string titletext, string descrtext, bool ismaintitle)
        {

            if (ismaintitle == true)
            {
                titletext = "yourappname Vx.x";
            }
            if (nullcheck.nullcheckstr(descrtext))
            {
                descrtext = @"no null is allowed use """" to represent null ";
            }
            if (nullcheck.nullcheckstr(titletext))
            {
                titletext = @"no null is allowed use """" to represent null ";
            }
            if (titletext == "") { }
            else
            {
                drawtext(titletext);
            }
            if (descrtext != "")
            {
                drawtext(descrtext);
            }
            else if (descrtext == "") { }
            else
            {
                drawtext(descrtext);
            }

            if (descrtext.Length > titletext.Length)
            {
                for (int i = 0; i < descrtext.Length; i++)
                {
                    drawtextnole("-");
                }
            }
            else
            {
                for (int i = 0; i < titletext.Length; i++)
                {
                    drawtextnole("-");
                }
            }
            drawtextnole("\n");
        }
        public void drawtext(string txt)
        {
            if (nullcheck.nullcheckstr(txt))
            {
                txt = "no null allowed";
            }
            if (txt == "") { }
            else
            {
                Console.WriteLine(txt); //change this to your preffered write with line ending
            }
        }
        public void drawtextnole(string txt)
        {
            if (nullcheck.nullcheckstr(txt))
            {
                txt = "no null allowed";
            }
            if (txt == "") { }
            else
            {
                Console.Write(txt); //change this to your preffered write without line ending
            }
        }
        public void drawoption(string text)
        {
            string drawedtext = $"[{text}]";
            if (nullcheck.nullcheckstr(text) == true || text == "") { }
            else
            {
                drawtext(drawedtext);
            }
        }
        public void drawtextlist(List<string> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                try
                {
                    drawtext(list[i].ToString());
                }
                catch (Exception e)
                {
                    milderror(e.ToString());
                }
            }
        }
        public void milderror(string exc)
        {
            drawtext($"an error has occured: {exc}");
            drawtext("press any key to reboot the application");
            Console.ReadLine(); //replace this with the approriate read any key
            //kernel_Main.entry1(); //insert your own app loop here
        }

        public void drawline(int am, bool includele) //add a null check here since c# auto prevent that but in other languages please add a null check 
        {
            for (int i = 0; i < am; i++)
            {
                drawtextnole("-");
            }
            if (includele == true)
            {
                drawtextnole("\n");
            }
        }
        public void drawtextnew(string txt, bool write, bool drawlines)
        {
            if (txt == null)
            {
                txt = @"no null is allowed use """" to represent null ";
            }
            if (write == true)
            {
                drawtextnole(txt);
            }
            else if (write == false)
            {
                drawtext(txt);
            }
            if (drawlines == true)
            {
                drawline(txt.Length, true);
            }
        }
        public string optionint(string txt)
        {
            string drawedtext = $"[{txt}]";
            if (nullcheck.nullcheckstr(txt) == true)
            {
                return string.Empty;
            }
            else if (txt == "")
            {
                return string.Empty;
            }
            else
            {
                return drawedtext;
            }
        }

    }
    class nullcheck
    {
        public bool nullcheckstr(string input)
        {
            if (input == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool nullchecklist(List<string> input)
        {
            if (input.Contains(null))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public List<string> listreplacer(List<string> input)
        {
            if (input.Contains(null))
            {
                int nullind = input.IndexOf(null);
                input[nullind] = "no null allowed";
                listreplacer(input);
            }
            return input;
        }
    }
}
