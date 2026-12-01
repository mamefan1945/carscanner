package defpackage;

import android.view.View;
import androidx.appcompat.app.i;
import androidx.appcompat.view.ActionMode;
import androidx.appcompat.widget.ActionBarOverlayLayout;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bf2 extends aj2 {
    public final /* synthetic */ byte c;
    public final /* synthetic */ i d;

    public /* synthetic */ bf2(i iVar, byte b) {
        this.c = b;
        this.d = iVar;
    }

    @Override // androidx.core.view.ViewPropertyAnimatorListener
    public final void onAnimationEnd(View view) {
        View view2;
        byte b = this.c;
        i iVar = this.d;
        switch (b) {
            case 0:
                if (iVar.u && (view2 = iVar.h) != null) {
                    view2.setTranslationY(qf.HUE_RED);
                    iVar.e.setTranslationY(qf.HUE_RED);
                }
                iVar.e.setVisibility(8);
                iVar.e.setTransitioning(false);
                iVar.z = null;
                ActionMode.Callback callback = iVar.p;
                if (callback != null) {
                    callback.onDestroyActionMode(iVar.o);
                    iVar.o = null;
                    iVar.p = null;
                }
                ActionBarOverlayLayout actionBarOverlayLayout = iVar.d;
                if (actionBarOverlayLayout != null) {
                    ViewCompat.requestApplyInsets(actionBarOverlayLayout);
                }
                break;
            default:
                iVar.z = null;
                iVar.e.requestLayout();
                break;
        }
    }
}
