using System;
using System.Runtime.Serialization;
using TheBusProject.Helpers;
using TheBusProject.Infrastructure.Enums;
using TheBusProject.Models;

namespace TheBusProject.Infrastructure
{
    //the class for some game settings
    [Serializable]
    public class Settings : BaseModel
    {
        #region Static Fields

        private static Settings _instance;

        #endregion

        #region Constructors and Destructors

        private Settings()
        {
            StationCodeDisplay = StationCode.Iata;
            //DifficultyDisplay = Difficulty.Normal;
            GameSpeed = GeneralHelpers.GameSpeedValue.Normal;
            MailsOnLandings = false;
            MailsOnCarrierRoutes = false;
            MailsOnBadWeather = true;
            MinutesPerTurn = 60;
            CurrencyShorten = true;
            Mode = ScreenMode.Windowed;

            // A route's passengers and seats are wiped when this fires, and it fired on the 1st of every month.
            // That is why an established route would read "0 passengers carried, load factor no trips yet" on
            // its own screen: not once, but twelve times a year. Over eight years of "vm play" the player's 24
            // routes held 1,881 passengers between them against the 1,036,043 journeys they had sold that year.
            // Nothing in the game needs the wipe - the AI judges a route by ConnectionService's monthly load,
            // which is counted separately - so the figures are kept and the player can still clear them.
            ClearStats = Intervals.Never;
            AutoSave = Intervals.Never;
        }

        private Settings(SerializationInfo info, StreamingContext ctxt) : base(info, ctxt)
        {
        }

        #endregion

        #region Public Properties

        [Versioning("stationcode")]
        public StationCode StationCodeDisplay { get; set; }

        [Versioning("autosave")]
        public Intervals AutoSave { get; set; }

        [Versioning("clearstats")]
        public Intervals ClearStats { get; set; }

        [Versioning("currencyshorten")]
        public bool CurrencyShorten { get; set; }

        //[Versioning("difficulty")]
        //public Difficulty DifficultyDisplay { get; set; }

        [Versioning("gamespeed")]
        public GeneralHelpers.GameSpeedValue GameSpeed { get; private set; }

        //the setting for receiving mails on landings

        [Versioning("mailsonroutes")]
        public bool MailsOnCarrierRoutes { get; set; }

        [Versioning("mailsonweather")]
        public bool MailsOnBadWeather { get; set; }

        [Versioning("mailsonlandings")]
        public bool MailsOnLandings { get; set; }

        /// <summary>No news when a rival opens, undercuts or gives up one of the player's routes (off: the news comes).</summary>
        [Versioning("norivalalerts")]
        public bool NoRivalAlerts { get; set; }

        /// <summary>No news with the carrier report at each new month (off: the news comes).</summary>
        [Versioning("nomonthlyreport")]
        public bool NoMonthlyReport { get; set; }

        [Versioning("minutes")]
        public int MinutesPerTurn { get; set; }

        [Versioning("mode")]
        public ScreenMode Mode { get; set; }

        #endregion

        #region Public Methods and Operators

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            AddVersion(info, 1);

            base.GetObjectData(info, context);
        }

        public static Settings GetInstance()
        {
            return _instance ?? (_instance = new Settings());
        }

        public static void SetInstance(Settings instance)
        {
            _instance = instance;
        }

        //sets the speed of the game

        public void SetGameSpeed(GeneralHelpers.GameSpeedValue gameSpeed)
        {
            GameSpeed = gameSpeed;
        }

        #endregion

        //the setting for which kind of station code to show

        //returns the settings instance
    }
}