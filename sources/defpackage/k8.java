package defpackage;

import android.view.View;
import androidx.appcompat.app.e;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k8 extends aj2 {
    public final /* synthetic */ e c;

    public k8(e eVar) {
        this.c = eVar;
    }

    @Override // androidx.core.view.ViewPropertyAnimatorListener
    public final void onAnimationEnd(View view) {
        e eVar = this.c;
        eVar.v.setAlpha(1.0f);
        eVar.y.setListener(null);
        eVar.y = null;
    }

    @Override // defpackage.aj2, androidx.core.view.ViewPropertyAnimatorListener
    public final void onAnimationStart(View view) {
        e eVar = this.c;
        eVar.v.setVisibility(0);
        if (eVar.v.getParent() instanceof View) {
            ViewCompat.requestApplyInsets((View) eVar.v.getParent());
        }
    }
}
