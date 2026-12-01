package defpackage;

import android.view.ViewGroup;
import androidx.appcompat.app.e;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewPropertyAnimatorCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j8 implements Runnable {
    public final /* synthetic */ e a;

    public j8(e eVar) {
        this.a = eVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        ViewGroup viewGroup;
        e eVar = this.a;
        byte b = 0;
        eVar.w.showAtLocation(eVar.v, 55, 0, 0);
        ViewPropertyAnimatorCompat viewPropertyAnimatorCompat = eVar.y;
        if (viewPropertyAnimatorCompat != null) {
            viewPropertyAnimatorCompat.cancel();
        }
        if (!eVar.A || (viewGroup = eVar.B) == null || !viewGroup.isLaidOut()) {
            eVar.v.setAlpha(1.0f);
            eVar.v.setVisibility(0);
        } else {
            eVar.v.setAlpha(qf.HUE_RED);
            ViewPropertyAnimatorCompat viewPropertyAnimatorCompatAlpha = ViewCompat.animate(eVar.v).alpha(1.0f);
            eVar.y = viewPropertyAnimatorCompatAlpha;
            viewPropertyAnimatorCompatAlpha.setListener(new i8(this, b));
        }
    }
}
