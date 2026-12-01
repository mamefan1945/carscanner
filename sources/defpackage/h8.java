package defpackage;

import androidx.appcompat.app.e;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.widget.ActionBarOverlayLayout;
import androidx.appcompat.widget.ContentFrameLayout;
import androidx.core.view.ViewPropertyAnimatorCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h8 implements ContentFrameLayout.OnAttachListener {
    public final /* synthetic */ e a;

    public h8(e eVar) {
        this.a = eVar;
    }

    @Override // androidx.appcompat.widget.ContentFrameLayout.OnAttachListener
    public final void onDetachedFromWindow() {
        e eVar = this.a;
        pw pwVar = eVar.r;
        if (pwVar != null) {
            ActionBarOverlayLayout actionBarOverlayLayout = (ActionBarOverlayLayout) pwVar;
            actionBarOverlayLayout.e();
            actionBarOverlayLayout.e.dismissPopupMenus();
        }
        if (eVar.w != null) {
            eVar.l.getDecorView().removeCallbacks(eVar.x);
            if (eVar.w.isShowing()) {
                try {
                    eVar.w.dismiss();
                } catch (IllegalArgumentException unused) {
                }
            }
            eVar.w = null;
        }
        ViewPropertyAnimatorCompat viewPropertyAnimatorCompat = eVar.y;
        if (viewPropertyAnimatorCompat != null) {
            viewPropertyAnimatorCompat.cancel();
        }
        MenuBuilder menuBuilder = eVar.t(0).h;
        if (menuBuilder != null) {
            menuBuilder.close();
        }
    }

    @Override // androidx.appcompat.widget.ContentFrameLayout.OnAttachListener
    public final void onAttachedFromWindow() {
    }
}
