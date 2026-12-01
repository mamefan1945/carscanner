package defpackage;

import android.widget.PopupWindow;
import androidx.appcompat.view.menu.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a01 implements PopupWindow.OnDismissListener {
    public final /* synthetic */ e a;

    public a01(e eVar) {
        this.a = eVar;
    }

    @Override // android.widget.PopupWindow.OnDismissListener
    public final void onDismiss() {
        this.a.c();
    }
}
