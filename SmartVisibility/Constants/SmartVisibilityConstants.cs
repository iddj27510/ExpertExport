namespace SmartVisibility.Constants;

public static class SmartVisibilityConstants
{
    public static class Ids
    {
        public const string AddInClientId = "{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}";
        public const string RibbonTabId = "{B1C2D3E4-F5A6-7890-ABCD-EF1234567891}";
        public const string RibbonPanelId = "{C2D3E4F5-A6B7-8901-BCDE-F12345678902}";
        public const string CmdHideRefGeo = "{D3E4F5A6-B7C8-9012-CDEF-123456789013}";
        public const string CmdShowRefGeo = "{E4F5A6B7-C8D9-0123-DEF1-234567890124}";
        public const string CmdHideAllExceptSelected = "{F5A6B7C8-D9E0-1234-EF12-345678901235}";
        public const string CmdShowAllComp = "{A6B7C8D9-E0F1-2345-F123-456789012346}";
        public const string CmdKeepOrigin = "{B7C8D9E0-F1A2-3456-1234-567890123457}";
        public const string CmdRestore = "{C8D9E0F1-A2B3-4567-2345-678901234568}";
    }

    public static class Texts
    {
        public const string RibbonTabName = "Smart Visibility";
        public const string RibbonPanelName = "Visibility Tools";
        public const string BtnHideRefGeo = "Hide Reference Geometry";
        public const string BtnShowRefGeo = "Show Reference Geometry";
        public const string BtnHideAllExceptSelected = "Hide All Except Selected";
        public const string BtnShowAllComp = "Show All Components";
        public const string BtnKeepOriginToggle = "Keep Origin Visible (toggle)";
        public const string BtnRestore = "Restore Previous Visibility";
        public const string StatusKeepOriginOn = "Smart Visibility: Keep Origin Visible = ON";
        public const string StatusKeepOriginOff = "Smart Visibility: Keep Origin Visible = OFF";
    }

    public static class Operations
    {
        public const string OpHideRefGeo = "HideReferenceGeometry";
        public const string OpShowRefGeo = "ShowReferenceGeometry";
        public const string OpHideAllExceptSelected = "HideAllExceptSelected";
        public const string OpShowAllComp = "ShowAllComponents";
        public const string OpRestore = "RestorePreviousVisibility";
    }
}
