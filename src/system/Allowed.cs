// THE SWITCHES. Everything that could be private is asked here first, in the last moment before Windows is asked.
// While a switch is off, the part of the program behind it does nothing, whatever the rest of the program wants.
// You find them in the menu of the little Clawd next to the clock, under Settings.
//
//   switch         when a fresh copy starts     what it opens
//   readTyping     OFF                          Typing.cs           THAT a key was pressed, never which one
//   chatBar        OFF                          ScreenPictures.cs   pixels of the Claude app's window
//   movies         OFF                          Browser.cs, ScreenPictures.cs   is the front tab a YouTube video, and where is it
//   videoTitles    OFF                          Browser.cs          the title of that video
//   flashPicture   OFF                          ScreenPictures.cs   one still picture for the big green toy
//   callCheck      OFF                          InCall.cs           is a microphone or camera in use
//   grabCursor     OFF                          Desktop.cs          they may move your mouse
//   dance          ON                           Sound.cs            how loud the PC plays, for the beat
static class Allowed {
  public static bool Typing { get { return Settings.readTyping; } }
  public static bool ClaudeWindow { get { return Settings.chatBar; } }
  public static bool Movies { get { return Settings.movies; } }
  public static bool VideoTitles { get { return Settings.movies && Settings.videoTitles; } }
  public static bool FlashPicture { get { return Settings.flashPicture; } }
  public static bool CallCheck { get { return Settings.callCheck; } }
  public static bool MoveMouse { get { return Settings.grabCursor; } }
  public static bool Beat { get { return Settings.dance; } }

  // settings.json, looked at again every few seconds
  static PetCfg Settings { get { return Place.Settings; } }
}
