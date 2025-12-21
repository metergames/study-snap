/* Ryan Morov & Felipe Mesa Paredes
 * [student ID removed] & [student ID removed]
 * Project - Flashcard Study App
 */
using System.Configuration;
using System.Data;
using System.Windows;

namespace StudySnap
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        /// <summary>
        /// List of available icons to choose from for decks.
        /// </summary>
        public static List<string> AvailableIcons { get; } = new List<string>
        {
            "/Images/cards-three-blue.png",
            "/Images/ambulance-blue.png",
            "/Images/archive-blue.png",
            "/Images/atom-blue.png",
            "/Images/bank-blue.png",
            "/Images/basketball-blue.png",
            "/Images/binary-blue.png",
            "/Images/bone-blue.png",
            "/Images/book-bookmark-blue.png",
            "/Images/book-open-blue.png",
            "/Images/brain-blue.png",
            "/Images/briefcase-blue.png",
            "/Images/bug-beetle-blue.png",
            "/Images/building-blue.png",
            "/Images/calculator-blue.png",
            "/Images/calendar-blue.png",
            "/Images/camera-blue.png",
            "/Images/car-blue.png",
            "/Images/certificate-blue.png",
            "/Images/chart-bar-blue.png",
            "/Images/chart-line-blue.png",
            "/Images/chats-blue.png",
            "/Images/chef-hat-blue.png",
            "/Images/circuitry-blue.png",
            "/Images/clock-blue.png",
            "/Images/cloud-blue.png",
            "/Images/code-blue.png",
            "/Images/coins-blue.png",
            "/Images/cooking-pot-blue.png",
            "/Images/cpu-blue.png",
            "/Images/database-blue.png",
            "/Images/desktop-blue.png",
            "/Images/dna-blue.png",
            "/Images/feather-blue.png",
            "/Images/file-text-blue.png",
            "/Images/film-strip-blue.png",
            "/Images/fire-blue.png",
            "/Images/first-aid-blue.png",
            "/Images/flag-blue.png",
            "/Images/flask-blue.png",
            "/Images/football-blue.png",
            "/Images/function-blue.png",
            "/Images/game-controller-blue.png",
            "/Images/gavel-blue.png",
            "/Images/git-branch-blue.png",
            "/Images/github-logo-blue.png",
            "/Images/globe-blue.png",
            "/Images/graduation-cap-blue.png",
            "/Images/graph-blue.png",
            "/Images/guitar-blue.png",
            "/Images/handshake-blue.png",
            "/Images/hash-blue.png",
            "/Images/headphones-blue.png",
            "/Images/heartbeat-blue.png",
            "/Images/highlighter-blue.png",
            "/Images/hospital-blue.png",
            "/Images/hourglass-blue.png",
            "/Images/image-blue.png",
            "/Images/keyboard-blue.png",
            "/Images/laptop-blue.png",
            "/Images/lightbulb-blue.png",
            "/Images/map-pin-blue.png",
            "/Images/microphone-blue.png",
            "/Images/money-blue.png",
            "/Images/music-note-blue.png",
            "/Images/notebook-blue.png",
            "/Images/paint-brush-blue.png",
            "/Images/palette-blue.png",
            "/Images/paragraph-blue.png",
            "/Images/pen-nib-blue.png",
            "/Images/pencil-blue.png",
            "/Images/piano-keys-blue.png",
            "/Images/pill-blue.png",
            "/Images/planet-blue.png",
            "/Images/plant-blue.png",
            "/Images/presentation-chart-blue.png",
            "/Images/puzzle-piece-blue.png",
            "/Images/robot-blue.png",
            "/Images/rocket-launch-blue.png",
            "/Images/ruler-blue.png",
            "/Images/scales-blue.png",
            "/Images/scroll-blue.png",
            "/Images/signature-blue.png",
            "/Images/soccer-ball-blue.png",
            "/Images/stethoscope-blue.png",
            "/Images/strategy-blue.png",
            "/Images/syringe-blue.png",
            "/Images/target-blue.png",
            "/Images/terminal-window-blue.png",
            "/Images/test-tube-blue.png",
            "/Images/thermometer-blue.png",
            "/Images/tooth-blue.png",
            "/Images/translate-blue.png",
            "/Images/trophy-blue.png",
            "/Images/video-camera-blue.png",
            "/Images/virus-blue.png",
            "/Images/wave-sine-blue.png",
            "/Images/wifi-high-blue.png",
            "/Images/wrench-blue.png"
        };
    }
}
