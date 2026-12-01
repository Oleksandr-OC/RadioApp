using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkProgCS_DZ_09_EXA.RadioPlaybackLibrary;

public class RadioPlaybackFactory
{
    public IRadioPlayback GetInstance() => new RadioPlayback();
}
