
namespace MyMGPixelEngine;
internal static class GameState
{
    private static bool _isPlaying = false;
    private static bool _isWritingTextBox = false;
    public static bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            _isPlaying = value;
            if (value)
            {
                _isWritingTextBox = false;
            }
        }
    }

    public static bool IsWritingTextBox
    {
        get => _isWritingTextBox;
        set
        {
            _isWritingTextBox = value;
            if (value)
            {
                _isPlaying = false;
            }
        }
    }

}