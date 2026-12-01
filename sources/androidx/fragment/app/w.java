package androidx.fragment.app;

import android.util.Log;
import androidx.activity.BackEventCompat;
import androidx.activity.OnBackPressedCallback;
import defpackage.ap;
import defpackage.k2;
import defpackage.sw1;
import defpackage.uo;
import defpackage.vd0;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w extends OnBackPressedCallback {
    public final /* synthetic */ FragmentManager a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public w(FragmentManager fragmentManager) {
        super(false);
        this.a = fragmentManager;
    }

    @Override // androidx.activity.OnBackPressedCallback
    public final void handleOnBackCancelled() {
        boolean zIsLoggingEnabled = FragmentManager.isLoggingEnabled(3);
        FragmentManager fragmentManager = this.a;
        if (zIsLoggingEnabled) {
            Log.d(FragmentManager.TAG, "handleOnBackCancelled. PREDICTIVE_BACK = " + FragmentManager.U + " fragment manager " + fragmentManager);
        }
        if (FragmentManager.U) {
            if (FragmentManager.isLoggingEnabled(3)) {
                Log.d(FragmentManager.TAG, "cancelBackStackTransition for transition " + fragmentManager.h);
            }
            a aVar = fragmentManager.h;
            if (aVar != null) {
                aVar.u = false;
                aVar.f();
                a aVar2 = fragmentManager.h;
                k2 k2Var = new k2(fragmentManager, (byte) 16);
                ArrayList arrayList = aVar2.s;
                if (arrayList == null) {
                    arrayList = new ArrayList();
                    aVar2.s = arrayList;
                }
                arrayList.add(k2Var);
                fragmentManager.h.commit();
                fragmentManager.i = true;
                fragmentManager.executePendingTransactions();
                fragmentManager.i = false;
                fragmentManager.h = null;
            }
        }
    }

    @Override // androidx.activity.OnBackPressedCallback
    public final void handleOnBackPressed() {
        boolean zIsLoggingEnabled = FragmentManager.isLoggingEnabled(3);
        FragmentManager fragmentManager = this.a;
        if (zIsLoggingEnabled) {
            Log.d(FragmentManager.TAG, "handleOnBackPressed. PREDICTIVE_BACK = " + FragmentManager.U + " fragment manager " + fragmentManager);
        }
        w wVar = fragmentManager.j;
        ArrayList arrayList = fragmentManager.o;
        fragmentManager.i = true;
        fragmentManager.y(true);
        int i = 0;
        fragmentManager.i = false;
        if (!FragmentManager.U || fragmentManager.h == null) {
            if (wVar.isEnabled()) {
                if (FragmentManager.isLoggingEnabled(3)) {
                    Log.d(FragmentManager.TAG, "Calling popBackStackImmediate via onBackPressed callback");
                }
                fragmentManager.popBackStackImmediate();
                return;
            } else {
                if (FragmentManager.isLoggingEnabled(3)) {
                    Log.d(FragmentManager.TAG, "Calling onBackPressed via onBackPressed callback");
                }
                fragmentManager.g.onBackPressed();
                return;
            }
        }
        if (!arrayList.isEmpty()) {
            LinkedHashSet linkedHashSet = new LinkedHashSet(FragmentManager.E(fragmentManager.h));
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                FragmentManager.OnBackStackChangedListener onBackStackChangedListener = (FragmentManager.OnBackStackChangedListener) obj;
                Iterator it = linkedHashSet.iterator();
                while (it.hasNext()) {
                    onBackStackChangedListener.onBackStackChangeCommitted((Fragment) it.next(), true);
                }
            }
        }
        ArrayList arrayList2 = fragmentManager.h.c;
        int size2 = arrayList2.size();
        int i3 = 0;
        while (i3 < size2) {
            Object obj2 = arrayList2.get(i3);
            i3++;
            Fragment fragment = ((vd0) obj2).b;
            if (fragment != null) {
                fragment.mTransitioning = false;
            }
        }
        for (g0 g0Var : fragmentManager.f(new ArrayList(Collections.singletonList(fragmentManager.h)), 0, 1)) {
            ArrayList arrayList3 = g0Var.c;
            if (FragmentManager.isLoggingEnabled(3)) {
                Log.d(FragmentManager.TAG, "SpecialEffectsController: Completing Back ");
            }
            g0Var.l(arrayList3);
            g0Var.c(arrayList3);
        }
        ArrayList arrayList4 = fragmentManager.h.c;
        int size3 = arrayList4.size();
        while (i < size3) {
            Object obj3 = arrayList4.get(i);
            i++;
            Fragment fragment2 = ((vd0) obj3).b;
            if (fragment2 != null && fragment2.mContainer == null) {
                fragmentManager.g(fragment2).k();
            }
        }
        fragmentManager.h = null;
        fragmentManager.a0();
        if (FragmentManager.isLoggingEnabled(3)) {
            Log.d(FragmentManager.TAG, "Op is being set to null");
            Log.d(FragmentManager.TAG, "OnBackPressedCallback enabled=" + wVar.isEnabled() + " for  FragmentManager " + fragmentManager);
        }
    }

    @Override // androidx.activity.OnBackPressedCallback
    public final void handleOnBackProgressed(BackEventCompat backEventCompat) {
        boolean zIsLoggingEnabled = FragmentManager.isLoggingEnabled(2);
        FragmentManager fragmentManager = this.a;
        if (zIsLoggingEnabled) {
            Log.v(FragmentManager.TAG, "handleOnBackProgressed. PREDICTIVE_BACK = " + FragmentManager.U + " fragment manager " + fragmentManager);
        }
        if (fragmentManager.h != null) {
            int i = 0;
            for (g0 g0Var : fragmentManager.f(new ArrayList(Collections.singletonList(fragmentManager.h)), 0, 1)) {
                g0Var.getClass();
                backEventCompat.getClass();
                if (FragmentManager.isLoggingEnabled(2)) {
                    Log.v(FragmentManager.TAG, "SpecialEffectsController: Processing Progress " + backEventCompat.getProgress());
                }
                ArrayList arrayList = g0Var.c;
                ArrayList arrayList2 = new ArrayList();
                int size = arrayList.size();
                int i2 = 0;
                while (i2 < size) {
                    Object obj = arrayList.get(i2);
                    i2++;
                    ap.A(((f0) obj).k, arrayList2);
                }
                List listX = uo.X(uo.a0(arrayList2));
                int size2 = listX.size();
                for (int i3 = 0; i3 < size2; i3++) {
                    ((sw1) listX.get(i3)).d(backEventCompat, g0Var.a);
                }
            }
            ArrayList arrayList3 = fragmentManager.o;
            int size3 = arrayList3.size();
            while (i < size3) {
                Object obj2 = arrayList3.get(i);
                i++;
                ((FragmentManager.OnBackStackChangedListener) obj2).onBackStackChangeProgressed(backEventCompat);
            }
        }
    }

    @Override // androidx.activity.OnBackPressedCallback
    public final void handleOnBackStarted(BackEventCompat backEventCompat) {
        boolean zIsLoggingEnabled = FragmentManager.isLoggingEnabled(3);
        FragmentManager fragmentManager = this.a;
        if (zIsLoggingEnabled) {
            Log.d(FragmentManager.TAG, "handleOnBackStarted. PREDICTIVE_BACK = " + FragmentManager.U + " fragment manager " + fragmentManager);
        }
        if (FragmentManager.U) {
            fragmentManager.v();
            fragmentManager.w(new x(fragmentManager), false);
        }
    }
}
