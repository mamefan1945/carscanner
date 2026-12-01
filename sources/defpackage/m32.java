package defpackage;

import android.view.MenuItem;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.widget.Toolbar;
import androidx.core.view.MenuProvider;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m32 implements MenuBuilder.Callback {
    public final /* synthetic */ Toolbar a;

    public m32(Toolbar toolbar) {
        this.a = toolbar;
    }

    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final boolean onMenuItemSelected(MenuBuilder menuBuilder, MenuItem menuItem) {
        MenuBuilder.Callback callback = this.a.O;
        return callback != null && callback.onMenuItemSelected(menuBuilder, menuItem);
    }

    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final void onMenuModeChange(MenuBuilder menuBuilder) {
        Toolbar toolbar = this.a;
        if (!toolbar.a.isOverflowMenuShowing()) {
            Iterator it = toolbar.G.b.iterator();
            while (it.hasNext()) {
                ((MenuProvider) it.next()).onPrepareMenu(menuBuilder);
            }
        }
        MenuBuilder.Callback callback = toolbar.O;
        if (callback != null) {
            callback.onMenuModeChange(menuBuilder);
        }
    }
}
