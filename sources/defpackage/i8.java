package defpackage;

import android.view.View;
import android.widget.PopupWindow;
import androidx.appcompat.app.e;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i8 extends aj2 {
    public final /* synthetic */ byte c;
    public final /* synthetic */ Object d;

    public /* synthetic */ i8(Object obj, byte b) {
        this.c = b;
        this.d = obj;
    }

    @Override // androidx.core.view.ViewPropertyAnimatorListener
    public final void onAnimationEnd(View view) {
        byte b = this.c;
        Object obj = this.d;
        switch (b) {
            case 0:
                e eVar = ((j8) obj).a;
                eVar.v.setAlpha(1.0f);
                eVar.y.setListener(null);
                eVar.y = null;
                break;
            default:
                e eVar2 = ((m8) obj).b;
                eVar2.v.setVisibility(8);
                PopupWindow popupWindow = eVar2.w;
                if (popupWindow != null) {
                    popupWindow.dismiss();
                } else if (eVar2.v.getParent() instanceof View) {
                    ViewCompat.requestApplyInsets((View) eVar2.v.getParent());
                }
                eVar2.v.g();
                eVar2.y.setListener(null);
                eVar2.y = null;
                ViewCompat.requestApplyInsets(eVar2.B);
                break;
        }
    }

    @Override // defpackage.aj2, androidx.core.view.ViewPropertyAnimatorListener
    public void onAnimationStart(View view) {
        switch (this.c) {
            case 0:
                ((j8) this.d).a.v.setVisibility(0);
                break;
        }
    }
}
