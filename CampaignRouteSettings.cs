// <copyright file="CampaignRouteSettings.cs" company="None">
// Copyright (c) None. All rights reserved.
// </copyright>

namespace CampaignRoute
{
    using System.Numerics;
    using GameHelper.Plugin;

    /// <summary>Plugin settings: the visible button plus the whole vendor regex configuration.</summary>
    public sealed class CampaignRouteSettings : IPSettings
    {
        /// <summary>Gets or sets a value indicating whether the button is drawn in game.</summary>
        public bool ShowButton = true;

        /// <summary>Gets or sets a value indicating whether Ctrl+F and typing are sent automatically.</summary>
        public bool AutoPaste = true;

        /// <summary>Gets or sets the button label scale.</summary>
        public float ButtonScale = 1f;

        /// <summary>Gets or sets the button background opacity.</summary>
        public float ButtonAlpha = 0.88f;

        /// <summary>Gets or sets the button position on screen.</summary>
        public Vector2 ButtonPosition = new(700f, 800f);

        /// <summary>Gets or sets a value indicating whether the button was placed once already.</summary>
        public bool PositionsInitialized = false;

        /// <summary>Gets or sets the placement schema version, so new defaults can reposition old installs.</summary>
        public int PlacementVersion = 0;

        /// <summary>Gets or sets the vendor regex configuration.</summary>
        public VendorSettings? Vendor = new();
    }
}
