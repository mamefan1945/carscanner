package defpackage;

import android.view.MenuItem;
import androidx.appcompat.app.g;
import androidx.appcompat.widget.Toolbar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p32 implements Toolbar.OnMenuItemClickListener {
    public final /* synthetic */ g a;

    public p32(g gVar) {
        this.a = gVar;
    }

    @Override // androidx.appcompat.widget.Toolbar.OnMenuItemClickListener
    public final boolean onMenuItemClick(MenuItem menuItem) {
        return this.a.b.onMenuItemSelected(0, menuItem);
    }
}
