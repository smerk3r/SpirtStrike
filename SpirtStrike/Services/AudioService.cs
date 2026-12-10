namespace SpirtStrike.Services;

public sealed class AudioService
{
    public bool Enabled { get; set; } = true;
    public void PlayUiClick()
    {
        if (Enabled) System.Media.SystemSounds.Asterisk.Play();
    }
    public void PlaySuccess()
    {
        if (Enabled) System.Media.SystemSounds.Exclamation.Play();
    }
}