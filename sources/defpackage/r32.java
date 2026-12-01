package defpackage;

import android.view.MenuItem;
import android.view.Window;
import androidx.appcompat.app.g;
import androidx.appcompat.view.menu.MenuBuilder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r32 implements MenuBuilder.Callback {
    public final /* synthetic */ g a;

    public r32(g gVar) {
        this.a = gVar;
    }

    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final boolean onMenuItemSelected(MenuBuilder menuBuilder, MenuItem menuItem) {
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final void onMenuModeChange(MenuBuilder menuBuilder) {
        g gVar = this.a;
        boolean zIsOverflowMenuShowing = gVar.a.a.isOverflowMenuShowing();
        Window.Callback callback = gVar.b;
        if (zIsOverflowMenuShowing) {
            callback.onPanelClosed(108, menuBuilder);
        } else if (callback.onPreparePanel(0, null, menuBuilder)) {
            callback.onMenuOpened(108, menuBuilder);
        }
    }
}
