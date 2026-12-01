package androidx.fragment.app;

import android.util.Log;
import android.view.ViewGroup;
import defpackage.b2;
import defpackage.sw1;
import defpackage.tw1;
import defpackage.uo;
import defpackage.ww1;
import defpackage.xw1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f0 {
    public ww1 a;
    public tw1 b;
    public final Fragment c;
    public final ArrayList d;
    public boolean e;
    public boolean f;
    public boolean g;
    public boolean h;
    public boolean i;
    public final ArrayList j;
    public final ArrayList k;
    public final b0 l;

    public f0(ww1 ww1Var, tw1 tw1Var, b0 b0Var) {
        ww1Var.getClass();
        tw1Var.getClass();
        Fragment fragment = b0Var.c;
        this.a = ww1Var;
        this.b = tw1Var;
        this.c = fragment;
        this.d = new ArrayList();
        this.i = true;
        ArrayList arrayList = new ArrayList();
        this.j = arrayList;
        this.k = arrayList;
        this.l = b0Var;
    }

    public final void a(ViewGroup viewGroup) {
        viewGroup.getClass();
        this.h = false;
        if (this.e) {
            return;
        }
        this.e = true;
        if (this.j.isEmpty()) {
            b();
            return;
        }
        for (sw1 sw1Var : uo.X(this.k)) {
            sw1Var.getClass();
            if (!sw1Var.b) {
                sw1Var.b(viewGroup);
            }
            sw1Var.b = true;
        }
    }

    public final void b() {
        this.h = false;
        if (!this.f) {
            if (FragmentManager.isLoggingEnabled(2)) {
                Log.v(FragmentManager.TAG, "SpecialEffectsController: " + this + " has called complete.");
            }
            this.f = true;
            ArrayList arrayList = this.d;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                ((Runnable) obj).run();
            }
        }
        this.c.mTransitioning = false;
        this.l.k();
    }

    public final void c(sw1 sw1Var) {
        sw1Var.getClass();
        ArrayList arrayList = this.j;
        if (arrayList.remove(sw1Var) && arrayList.isEmpty()) {
            b();
        }
    }

    public final void d(ww1 ww1Var, tw1 tw1Var) {
        ww1Var.getClass();
        tw1Var.getClass();
        int i = xw1.$EnumSwitchMapping$0[tw1Var.ordinal()];
        Fragment fragment = this.c;
        if (i == 1) {
            if (this.a == ww1.REMOVED) {
                if (FragmentManager.isLoggingEnabled(2)) {
                    Log.v(FragmentManager.TAG, "SpecialEffectsController: For fragment " + fragment + " mFinalState = REMOVED -> VISIBLE. mLifecycleImpact = " + this.b + " to ADDING.");
                }
                this.a = ww1.VISIBLE;
                this.b = tw1.ADDING;
                this.i = true;
                return;
            }
            return;
        }
        if (i == 2) {
            if (FragmentManager.isLoggingEnabled(2)) {
                Log.v(FragmentManager.TAG, "SpecialEffectsController: For fragment " + fragment + " mFinalState = " + this.a + " -> REMOVED. mLifecycleImpact  = " + this.b + " to REMOVING.");
            }
            this.a = ww1.REMOVED;
            this.b = tw1.REMOVING;
            this.i = true;
            return;
        }
        if (i == 3 && this.a != ww1.REMOVED) {
            if (FragmentManager.isLoggingEnabled(2)) {
                Log.v(FragmentManager.TAG, "SpecialEffectsController: For fragment " + fragment + " mFinalState = " + this.a + " -> " + ww1Var + '.');
            }
            this.a = ww1Var;
        }
    }

    public final String toString() {
        StringBuilder sbV = b2.v("Operation {", Integer.toHexString(System.identityHashCode(this)), "} {finalState = ");
        sbV.append(this.a);
        sbV.append(" lifecycleImpact = ");
        sbV.append(this.b);
        sbV.append(" fragment = ");
        sbV.append(this.c);
        sbV.append('}');
        return sbV.toString();
    }
}
