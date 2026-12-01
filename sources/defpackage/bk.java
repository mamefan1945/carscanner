package defpackage;

import androidx.cardview.widget.CardView;
import androidx.cardview.widget.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bk implements dk {
    public final void a(ck ckVar, float f) {
        a aVar = (a) ckVar;
        vm1 vm1Var = aVar.a;
        boolean useCompatPadding = aVar.b.getUseCompatPadding();
        boolean preventCornerOverlap = ((a) ckVar).b.getPreventCornerOverlap();
        if (f != vm1Var.e || vm1Var.f != useCompatPadding || vm1Var.g != preventCornerOverlap) {
            vm1Var.e = f;
            vm1Var.f = useCompatPadding;
            vm1Var.g = preventCornerOverlap;
            vm1Var.b(null);
            vm1Var.invalidateSelf();
        }
        b(ckVar);
    }

    public final void b(ck ckVar) {
        float f;
        float f2;
        if (!((a) ckVar).b.getUseCompatPadding()) {
            ((a) ckVar).a(0, 0, 0, 0);
            return;
        }
        a aVar = (a) ckVar;
        vm1 vm1Var = aVar.a;
        float f3 = vm1Var.e;
        float f4 = vm1Var.a;
        CardView cardView = aVar.b;
        if (cardView.getPreventCornerOverlap()) {
            f = (float) (((1.0d - wm1.a) * ((double) f4)) + ((double) f3));
        } else {
            int i = wm1.b;
            f = f3;
        }
        int iCeil = (int) Math.ceil(f);
        if (cardView.getPreventCornerOverlap()) {
            f2 = (float) (((1.0d - wm1.a) * ((double) f4)) + ((double) (f3 * 1.5f)));
        } else {
            f2 = f3 * 1.5f;
        }
        int iCeil2 = (int) Math.ceil(f2);
        aVar.a(iCeil, iCeil2, iCeil, iCeil2);
    }
}
