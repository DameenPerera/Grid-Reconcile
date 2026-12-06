using System.ComponentModel;

namespace Grid_Reconcile.GRUI
{
    public class FEMenu : ContextMenuStrip
    {
        private int menuItemHeight = 25;
        //private Color menuItemTextColor = Color.DimGray;
        private Color menuItemTextColor = Color.Gainsboro;
        private Color primaryColor = Color.MediumSlateBlue;

        private Bitmap menuItemHeaderSize;

        public FEMenu(IContainer container)
            : base(container)
        {

        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool IsThemeDark { get; set; }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int MenuItemHeight { get => menuItemHeight; set => menuItemHeight = value; }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color MenuItemTextColor { get => menuItemTextColor; set => menuItemTextColor = value; }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PrimaryColor { get => primaryColor; set => primaryColor = value; }

        private void LoadMenuItemAppearance()
        {
            menuItemHeaderSize = new Bitmap(15, menuItemHeight);
            //if (isThemeDark)
            //{
            //    menuItemTextColor = Color.Gainsboro;
            //}

            for (int a = 0; a < this.Items.Count; a++)
            {
                ToolStripMenuItem menuItemL1m = null;
                ToolStripSeparator menuItemL1s = null;
                if (this.Items[a] == menuItemL1m)
                {
                    menuItemL1m.ForeColor = MenuItemTextColor;
                    menuItemL1m.ImageScaling = ToolStripItemImageScaling.None;
                    if (menuItemL1m.Image == null) menuItemL1m.Image = menuItemHeaderSize;
                }
                else if (this.Items[a] == menuItemL1s)
                {
                    menuItemL1s.ForeColor = MenuItemTextColor;
                    if (IsThemeDark)
                        menuItemL1s.BackColor = Color.DarkGray;
                    menuItemL1s.ImageScaling = ToolStripItemImageScaling.None;
                }

                if (menuItemL1m == null) continue;

                for (int b = 0; b < menuItemL1m.DropDownItems.Count; b++)
                {
                    ToolStripMenuItem menuItemL2m = null;
                    ToolStripSeparator menuItemL2s = null;
                    if (menuItemL1m.DropDownItems[b] == menuItemL2m)
                    {
                        menuItemL2m.ForeColor = MenuItemTextColor;
                        menuItemL2m.ImageScaling = ToolStripItemImageScaling.None;
                        if (menuItemL2m.Image == null) menuItemL2m.Image = menuItemHeaderSize;
                    }
                    else if (menuItemL1m.DropDownItems[b] == menuItemL2s)
                    {
                        menuItemL2s.ForeColor = MenuItemTextColor;
                        menuItemL2s.ImageScaling = ToolStripItemImageScaling.None;
                    }

                    if (menuItemL2m == null) continue;

                    for (int c = 0; c < menuItemL2m.DropDownItems.Count; c++)
                    {
                        ToolStripMenuItem menuItemL3m = null;
                        ToolStripSeparator menuItemL3s = null;
                        if (menuItemL2m.DropDownItems[c] == menuItemL3m)
                        {
                            menuItemL3m.ForeColor = MenuItemTextColor;
                            menuItemL3m.ImageScaling = ToolStripItemImageScaling.None;
                            if (menuItemL3m.Image == null) menuItemL3m.Image = menuItemHeaderSize;
                        }
                        else if (menuItemL2m.DropDownItems[c] == menuItemL3s)
                        {
                            menuItemL3s.ForeColor = MenuItemTextColor;
                            menuItemL3s.ImageScaling = ToolStripItemImageScaling.None;
                        }

                        if (menuItemL3m == null) continue;

                        for (int d = 0; d < menuItemL3m.DropDownItems.Count; d++)
                        {
                            ToolStripMenuItem menuItemL4m = null;
                            ToolStripSeparator menuItemL4s = null;
                            if (menuItemL3m.DropDownItems[d] == menuItemL4m)
                            {
                                menuItemL4m.ForeColor = MenuItemTextColor;
                                menuItemL4m.ImageScaling = ToolStripItemImageScaling.None;
                                if (menuItemL4m.Image == null) menuItemL4m.Image = menuItemHeaderSize;
                            }
                            else if (menuItemL3m.DropDownItems[d] == menuItemL4s)
                            {
                                menuItemL4s.ForeColor = MenuItemTextColor;
                                menuItemL4s.ImageScaling = ToolStripItemImageScaling.None;
                            }

                            if (menuItemL4m == null) continue;

                            for (int e = 0; e < menuItemL4m.DropDownItems.Count; e++)
                            {
                                ToolStripMenuItem menuItemL5m = null;
                                ToolStripSeparator menuItemL5s = null;
                                if (menuItemL4m.DropDownItems[e] == menuItemL5m)
                                {
                                    menuItemL5m.ForeColor = MenuItemTextColor;
                                    menuItemL5m.ImageScaling = ToolStripItemImageScaling.None;
                                    if (menuItemL5m.Image == null) menuItemL5m.Image = menuItemHeaderSize;
                                }
                                else if (menuItemL4m.DropDownItems[e] == menuItemL5s)
                                {
                                    menuItemL5s.ForeColor = MenuItemTextColor;
                                    menuItemL5s.ImageScaling = ToolStripItemImageScaling.None;
                                }
                            }
                        }
                    }
                }
            }

            //foreach (ToolStripMenuItem menuItemL1 in this.Items)
            //{
            //    menuItemL1.ForeColor = MenuItemTextColor;
            //    menuItemL1.ImageScaling = ToolStripItemImageScaling.None;
            //    if (menuItemL1.Image == null) menuItemL1.Image = menuItemHeaderSize;

            //    foreach (ToolStripMenuItem menuItemL2 in menuItemL1.DropDownItems)
            //    {
            //        menuItemL1.ForeColor = MenuItemTextColor;
            //        menuItemL1.ImageScaling = ToolStripItemImageScaling.None;
            //        if (menuItemL1.Image == null) menuItemL1.Image = menuItemHeaderSize;

            //        foreach (ToolStripMenuItem menuItemL3 in menuItemL2.DropDownItems)
            //        {
            //            menuItemL1.ForeColor = MenuItemTextColor;
            //            menuItemL1.ImageScaling = ToolStripItemImageScaling.None;
            //            if (menuItemL1.Image == null) menuItemL1.Image = menuItemHeaderSize;

            //            foreach (ToolStripMenuItem menuItemL4 in menuItemL3.DropDownItems)
            //            {
            //                menuItemL1.ForeColor = MenuItemTextColor;
            //                menuItemL1.ImageScaling = ToolStripItemImageScaling.None;
            //                if (menuItemL1.Image == null) menuItemL1.Image = menuItemHeaderSize;

            //                foreach (ToolStripMenuItem menuItemL5 in menuItemL4.DropDownItems)
            //                {
            //                    menuItemL1.ForeColor = MenuItemTextColor;
            //                    menuItemL1.ImageScaling = ToolStripItemImageScaling.None;
            //                    if (menuItemL1.Image == null) menuItemL1.Image = menuItemHeaderSize;
            //                }
            //            }
            //        }
            //    }
            //}    
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (this.DesignMode == false)
            {
                LoadMenuItemAppearance();
                this.Renderer = new MenuRenderer(IsThemeDark, primaryColor, menuItemTextColor);
            }
        }
    }
}
