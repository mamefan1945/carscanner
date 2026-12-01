package defpackage;

import android.view.View;
import android.view.ViewGroup;
import com.google.android.material.sidesheet.SideSheetBehavior;
import java.lang.ref.WeakReference;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ru1 extends d72 {
    public final /* synthetic */ SideSheetBehavior h;

    public ru1(SideSheetBehavior sideSheetBehavior) {
        this.h = sideSheetBehavior;
    }

    @Override // defpackage.d72
    public final boolean A(int i, View view) {
        WeakReference weakReference;
        SideSheetBehavior sideSheetBehavior = this.h;
        return (sideSheetBehavior.h == 1 || (weakReference = sideSheetBehavior.p) == null || weakReference.get() != view) ? false : true;
    }

    @Override // defpackage.d72
    public final int f(int i, View view) {
        SideSheetBehavior sideSheetBehavior = this.h;
        return y23.i(i, sideSheetBehavior.a.q(), sideSheetBehavior.a.p());
    }

    @Override // defpackage.d72
    public final int n(View view) {
        SideSheetBehavior sideSheetBehavior = this.h;
        return sideSheetBehavior.l + sideSheetBehavior.o;
    }

    @Override // defpackage.d72
    public final void u(int i) {
        if (i == 1) {
            SideSheetBehavior sideSheetBehavior = this.h;
            if (sideSheetBehavior.g) {
                sideSheetBehavior.a(1);
            }
        }
    }

    @Override // defpackage.d72
    public final void v(View view, int i, int i2) {
        ViewGroup.MarginLayoutParams marginLayoutParams;
        SideSheetBehavior sideSheetBehavior = this.h;
        WeakReference weakReference = sideSheetBehavior.q;
        View view2 = weakReference != null ? (View) weakReference.get() : null;
        if (view2 != null && (marginLayoutParams = (ViewGroup.MarginLayoutParams) view2.getLayoutParams()) != null) {
            sideSheetBehavior.a.K(marginLayoutParams, view.getLeft(), view.getRight());
            view2.setLayoutParams(marginLayoutParams);
        }
        LinkedHashSet linkedHashSet = sideSheetBehavior.v;
        if (linkedHashSet.isEmpty()) {
            return;
        }
        sideSheetBehavior.a.b(i);
        Iterator it = linkedHashSet.iterator();
        if (it.hasNext()) {
            it.next().getClass();
            ui2.a();
        }
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0027  */
    @Override // defpackage.d72
    public final void w(View view, float f, float f2) {
        int i = SideSheetBehavior.x;
        SideSheetBehavior sideSheetBehavior = this.h;
        int i2 = 3;
        if (!sideSheetBehavior.a.w(f)) {
            if (sideSheetBehavior.a.G(view, f)) {
                if (sideSheetBehavior.a.z(f, f2) || sideSheetBehavior.a.y(view)) {
                    i2 = 5;
                }
            } else if (f == qf.HUE_RED || Math.abs(f) <= Math.abs(f2)) {
                int left = view.getLeft();
                if (Math.abs(left - sideSheetBehavior.a.n()) >= Math.abs(left - sideSheetBehavior.a.o())) {
                    i2 = 5;
                }
            } else {
                i2 = 5;
            }
        }
        sideSheetBehavior.c(view, i2, true);
    }
}
