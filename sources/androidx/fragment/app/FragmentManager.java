package androidx.fragment.app;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.res.Configuration;
import android.os.Bundle;
import android.os.Looper;
import android.util.Log;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import androidx.activity.BackEventCompat;
import androidx.activity.OnBackPressedDispatcher;
import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.ActivityResultRegistry;
import androidx.core.util.Consumer;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.strictmode.FragmentStrictMode;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.savedstate.SavedStateRegistry;
import defpackage.a91;
import defpackage.ad0;
import defpackage.b2;
import defpackage.bd0;
import defpackage.cs;
import defpackage.dd0;
import defpackage.eu0;
import defpackage.f91;
import defpackage.g91;
import defpackage.h2;
import defpackage.i3;
import defpackage.i91;
import defpackage.jj1;
import defpackage.kq0;
import defpackage.my1;
import defpackage.pz0;
import defpackage.q3;
import defpackage.qc0;
import defpackage.rc;
import defpackage.rc0;
import defpackage.sc0;
import defpackage.t31;
import defpackage.tc0;
import defpackage.tq1;
import defpackage.uc0;
import defpackage.vc0;
import defpackage.vd0;
import defpackage.vp;
import defpackage.wc0;
import defpackage.wg1;
import defpackage.xc0;
import defpackage.xd;
import defpackage.z81;
import defpackage.zc0;
import java.io.FileDescriptor;
import java.io.PrintWriter;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CopyOnWriteArrayList;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class FragmentManager {
    public static final int POP_BACK_STACK_INCLUSIVE = 1;
    public static boolean T = false;
    public static final String TAG = "FragmentManager";
    public static boolean U = true;
    public Fragment A;
    public final rc D;
    public ActivityResultLauncher E;
    public ActivityResultLauncher F;
    public ActivityResultLauncher G;
    public boolean I;
    public boolean J;
    public boolean K;
    public boolean L;
    public boolean M;
    public ArrayList N;
    public ArrayList O;
    public ArrayList P;
    public z Q;
    public FragmentStrictMode.Policy R;
    public final h2 S;
    public boolean b;
    public ArrayList e;
    public OnBackPressedDispatcher g;
    public final qc0 r;
    public final qc0 s;
    public final qc0 t;
    public final qc0 u;
    public FragmentHostCallback x;
    public FragmentContainer y;
    public Fragment z;
    public final ArrayList a = new ArrayList();
    public final c0 c = new c0();
    public ArrayList d = new ArrayList();
    public final t f = new t(this);
    public a h = null;
    public boolean i = false;
    public final w j = new w(this);
    public final AtomicInteger k = new AtomicInteger();
    public final Map l = Collections.synchronizedMap(new HashMap());
    public final Map m = Collections.synchronizedMap(new HashMap());
    public final Map n = Collections.synchronizedMap(new HashMap());
    public final ArrayList o = new ArrayList();
    public final v p = new v(this);
    public final CopyOnWriteArrayList q = new CopyOnWriteArrayList();
    public final sc0 v = new sc0(this);
    public int w = -1;
    public FragmentFactory B = null;
    public final tc0 C = new tc0(this);
    public ArrayDeque H = new ArrayDeque();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface BackStackEntry {
        @Deprecated
        CharSequence getBreadCrumbShortTitle();

        @Deprecated
        int getBreadCrumbShortTitleRes();

        @Deprecated
        CharSequence getBreadCrumbTitle();

        @Deprecated
        int getBreadCrumbTitleRes();

        int getId();

        String getName();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnBackStackChangedListener {
        void onBackStackChangeCancelled();

        void onBackStackChangeCommitted(Fragment fragment, boolean z);

        void onBackStackChangeProgressed(BackEventCompat backEventCompat);

        void onBackStackChangeStarted(Fragment fragment, boolean z);

        void onBackStackChanged();
    }

    /* JADX WARN: Type inference failed for: r1v12, types: [qc0] */
    /* JADX WARN: Type inference failed for: r1v13, types: [qc0] */
    /* JADX WARN: Type inference failed for: r1v14, types: [qc0] */
    /* JADX WARN: Type inference failed for: r1v15, types: [qc0] */
    public FragmentManager() {
        final byte b = 0;
        this.r = new Consumer(this) { // from class: qc0
            public final /* synthetic */ FragmentManager b;

            {
                this.b = this;
            }

            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                byte b2 = b;
                FragmentManager fragmentManager = this.b;
                switch (b2) {
                    case 0:
                        Configuration configuration = (Configuration) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.i(false, configuration);
                        }
                        break;
                    case 1:
                        Integer num = (Integer) obj;
                        if (fragmentManager.J() && num.intValue() == 80) {
                            fragmentManager.m(false);
                            break;
                        }
                        break;
                    case 2:
                        g21 g21Var = (g21) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.n(g21Var.a, false);
                        }
                        break;
                    default:
                        ua1 ua1Var = (ua1) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.s(ua1Var.a, false);
                        }
                        break;
                }
            }
        };
        final byte b2 = 1;
        this.s = new Consumer(this) { // from class: qc0
            public final /* synthetic */ FragmentManager b;

            {
                this.b = this;
            }

            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                byte b3 = b2;
                FragmentManager fragmentManager = this.b;
                switch (b3) {
                    case 0:
                        Configuration configuration = (Configuration) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.i(false, configuration);
                        }
                        break;
                    case 1:
                        Integer num = (Integer) obj;
                        if (fragmentManager.J() && num.intValue() == 80) {
                            fragmentManager.m(false);
                            break;
                        }
                        break;
                    case 2:
                        g21 g21Var = (g21) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.n(g21Var.a, false);
                        }
                        break;
                    default:
                        ua1 ua1Var = (ua1) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.s(ua1Var.a, false);
                        }
                        break;
                }
            }
        };
        final byte b3 = 2;
        this.t = new Consumer(this) { // from class: qc0
            public final /* synthetic */ FragmentManager b;

            {
                this.b = this;
            }

            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                byte b4 = b3;
                FragmentManager fragmentManager = this.b;
                switch (b4) {
                    case 0:
                        Configuration configuration = (Configuration) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.i(false, configuration);
                        }
                        break;
                    case 1:
                        Integer num = (Integer) obj;
                        if (fragmentManager.J() && num.intValue() == 80) {
                            fragmentManager.m(false);
                            break;
                        }
                        break;
                    case 2:
                        g21 g21Var = (g21) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.n(g21Var.a, false);
                        }
                        break;
                    default:
                        ua1 ua1Var = (ua1) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.s(ua1Var.a, false);
                        }
                        break;
                }
            }
        };
        final byte b4 = 3;
        this.u = new Consumer(this) { // from class: qc0
            public final /* synthetic */ FragmentManager b;

            {
                this.b = this;
            }

            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                byte b5 = b4;
                FragmentManager fragmentManager = this.b;
                switch (b5) {
                    case 0:
                        Configuration configuration = (Configuration) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.i(false, configuration);
                        }
                        break;
                    case 1:
                        Integer num = (Integer) obj;
                        if (fragmentManager.J() && num.intValue() == 80) {
                            fragmentManager.m(false);
                            break;
                        }
                        break;
                    case 2:
                        g21 g21Var = (g21) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.n(g21Var.a, false);
                        }
                        break;
                    default:
                        ua1 ua1Var = (ua1) obj;
                        if (fragmentManager.J()) {
                            fragmentManager.s(ua1Var.a, false);
                        }
                        break;
                }
            }
        };
        byte b5 = 9;
        this.D = new rc(b5);
        this.S = new h2(this, b5);
    }

    public static Fragment C(View view) {
        while (view != null) {
            Object tag = view.getTag(wg1.fragment_container_view_tag);
            Fragment fragment = tag instanceof Fragment ? (Fragment) tag : null;
            if (fragment != null) {
                return fragment;
            }
            Object parent = view.getParent();
            view = parent instanceof View ? (View) parent : null;
        }
        return null;
    }

    public static HashSet E(a aVar) {
        HashSet hashSet = new HashSet();
        for (int i = 0; i < aVar.c.size(); i++) {
            Fragment fragment = ((vd0) aVar.c.get(i)).b;
            if (fragment != null && aVar.i) {
                hashSet.add(fragment);
            }
        }
        return hashSet;
    }

    public static boolean I(Fragment fragment) {
        if (fragment.mHasMenu && fragment.mMenuVisible) {
            return true;
        }
        ArrayList arrayListE = fragment.mChildFragmentManager.c.e();
        int size = arrayListE.size();
        boolean zI = false;
        int i = 0;
        while (i < size) {
            Object obj = arrayListE.get(i);
            i++;
            Fragment fragment2 = (Fragment) obj;
            if (fragment2 != null) {
                zI = I(fragment2);
            }
            if (zI) {
                return true;
            }
        }
        return false;
    }

    public static boolean K(Fragment fragment) {
        if (fragment == null) {
            return true;
        }
        FragmentManager fragmentManager = fragment.mFragmentManager;
        return fragment.equals(fragmentManager.getPrimaryNavigationFragment()) && K(fragmentManager.z);
    }

    public static void Y(Fragment fragment) {
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "show: " + fragment);
        }
        if (fragment.mHidden) {
            fragment.mHidden = false;
            fragment.mHiddenChanged = !fragment.mHiddenChanged;
        }
    }

    @Deprecated
    public static void enableDebugLogging(boolean z) {
        T = z;
    }

    public static void enablePredictiveBack(boolean z) {
        U = z;
    }

    public static <F extends Fragment> F findFragment(View view) {
        F f = (F) C(view);
        if (f != null) {
            return f;
        }
        t31.a(view, "View ", " does not have a Fragment set");
        return null;
    }

    public static FragmentManager findFragmentManager(View view) {
        FragmentActivity fragmentActivity;
        Fragment fragmentC = C(view);
        if (fragmentC != null) {
            if (fragmentC.isAdded()) {
                return fragmentC.getChildFragmentManager();
            }
            throw new IllegalStateException("The Fragment " + fragmentC + " that owns View " + view + " has already been destroyed. Nested fragments should always use the child FragmentManager.");
        }
        Context context = view.getContext();
        while (true) {
            if (!(context instanceof ContextWrapper)) {
                fragmentActivity = null;
                break;
            }
            if (context instanceof FragmentActivity) {
                fragmentActivity = (FragmentActivity) context;
                break;
            }
            context = ((ContextWrapper) context).getBaseContext();
        }
        if (fragmentActivity != null) {
            return fragmentActivity.getSupportFragmentManager();
        }
        t31.a(view, "View ", " is not within a subclass of FragmentActivity.");
        return null;
    }

    public static boolean isLoggingEnabled(int i) {
        return T || Log.isLoggable(TAG, i);
    }

    private boolean popBackStackImmediate(String str, int i, int i2) {
        y(false);
        x(true);
        Fragment fragment = this.A;
        if (fragment != null && i < 0 && str == null && fragment.getChildFragmentManager().popBackStackImmediate()) {
            return true;
        }
        boolean zN = N(this.N, this.O, str, i, i2);
        if (zN) {
            this.b = true;
            try {
                P(this.N, this.O);
                d();
            } catch (Throwable th) {
                d();
                throw th;
            }
        }
        a0();
        boolean z = this.M;
        c0 c0Var = this.c;
        if (z) {
            this.M = false;
            ArrayList arrayListD = c0Var.d();
            int size = arrayListD.size();
            int i3 = 0;
            while (i3 < size) {
                Object obj = arrayListD.get(i3);
                i3++;
                b0 b0Var = (b0) obj;
                Fragment fragment2 = b0Var.c;
                if (fragment2.mDeferStart) {
                    if (this.b) {
                        this.M = true;
                    } else {
                        fragment2.mDeferStart = false;
                        b0Var.k();
                    }
                }
            }
        }
        c0Var.b.values().removeAll(Collections.singleton(null));
        return zN;
    }

    /* JADX WARN: Code duplicated, block: B:108:0x021d A[PHI: r15
  0x021d: PHI (r15v14 int) = (r15v13 int), (r15v16 int) binds: [B:100:0x020a, B:104:0x0214] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:65:0x016e  */
    /* JADX WARN: Code duplicated, block: B:66:0x0174  */
    public final void A(ArrayList arrayList, ArrayList arrayList2, int i, int i2) {
        boolean z;
        int i3;
        boolean z2;
        int i4;
        int i5;
        int i6;
        int i7 = i;
        boolean z3 = ((a) arrayList.get(i7)).r;
        ArrayList arrayList3 = this.P;
        if (arrayList3 == null) {
            this.P = new ArrayList();
        } else {
            arrayList3.clear();
        }
        ArrayList arrayList4 = this.P;
        c0 c0Var = this.c;
        arrayList4.addAll(c0Var.f());
        Fragment primaryNavigationFragment = getPrimaryNavigationFragment();
        int i8 = i7;
        boolean z4 = false;
        while (true) {
            int i9 = 1;
            if (i8 >= i2) {
                boolean z5 = z3;
                boolean z6 = z4;
                this.P.clear();
                if (!z5 && this.w >= 1) {
                    for (int i10 = i7; i10 < i2; i10++) {
                        ArrayList arrayList5 = ((a) arrayList.get(i10)).c;
                        int size = arrayList5.size();
                        int i11 = 0;
                        while (i11 < size) {
                            Object obj = arrayList5.get(i11);
                            i11++;
                            Fragment fragment = ((vd0) obj).b;
                            if (fragment != null && fragment.mFragmentManager != null) {
                                c0Var.g(g(fragment));
                            }
                        }
                    }
                }
                int i12 = i7;
                while (i12 < i2) {
                    a aVar = (a) arrayList.get(i12);
                    if (!((Boolean) arrayList2.get(i12)).booleanValue()) {
                        aVar.e(1);
                        FragmentManager fragmentManager = aVar.t;
                        ArrayList arrayList6 = aVar.c;
                        int size2 = arrayList6.size();
                        int i13 = 0;
                        while (i13 < size2) {
                            vd0 vd0Var = (vd0) arrayList6.get(i13);
                            Fragment fragment2 = vd0Var.b;
                            if (fragment2 != null) {
                                fragment2.mBeingSaved = aVar.w;
                                fragment2.setPopDirection(false);
                                fragment2.setNextTransition(aVar.h);
                                fragment2.setSharedElementNames(aVar.p, aVar.q);
                            }
                            switch (vd0Var.a) {
                                case 1:
                                    i12 = i12;
                                    fragment2.setAnimations(vd0Var.d, vd0Var.e, vd0Var.f, vd0Var.g);
                                    fragmentManager.U(fragment2, false);
                                    fragmentManager.a(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 2:
                                default:
                                    kq0.h(vd0Var.a, "Unknown cmd: ");
                                    break;
                                case 3:
                                    fragment2.setAnimations(vd0Var.d, vd0Var.e, vd0Var.f, vd0Var.g);
                                    fragmentManager.O(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 4:
                                    fragment2.setAnimations(vd0Var.d, vd0Var.e, vd0Var.f, vd0Var.g);
                                    fragmentManager.H(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 5:
                                    fragment2.setAnimations(vd0Var.d, vd0Var.e, vd0Var.f, vd0Var.g);
                                    fragmentManager.U(fragment2, false);
                                    Y(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 6:
                                    fragment2.setAnimations(vd0Var.d, vd0Var.e, vd0Var.f, vd0Var.g);
                                    fragmentManager.h(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 7:
                                    fragment2.setAnimations(vd0Var.d, vd0Var.e, vd0Var.f, vd0Var.g);
                                    fragmentManager.U(fragment2, false);
                                    fragmentManager.c(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 8:
                                    fragmentManager.W(fragment2);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 9:
                                    fragmentManager.W(null);
                                    i13++;
                                    i12 = i12;
                                    break;
                                case 10:
                                    vd0Var.h = fragment2.mMaxState;
                                    fragmentManager.V(fragment2, vd0Var.i);
                                    i13++;
                                    i12 = i12;
                                    break;
                            }
                            return;
                        }
                    }
                    aVar.e(-1);
                    FragmentManager fragmentManager2 = aVar.t;
                    ArrayList arrayList7 = aVar.c;
                    boolean z7 = true;
                    for (int size3 = arrayList7.size() - 1; size3 >= 0; size3--) {
                        vd0 vd0Var2 = (vd0) arrayList7.get(size3);
                        Fragment fragment3 = vd0Var2.b;
                        if (fragment3 != null) {
                            fragment3.mBeingSaved = aVar.w;
                            fragment3.setPopDirection(z7);
                            int i14 = aVar.h;
                            int i15 = FragmentTransaction.TRANSIT_FRAGMENT_CLOSE;
                            int i16 = FragmentTransaction.TRANSIT_FRAGMENT_OPEN;
                            if (i14 != 4097) {
                                if (i14 != 8194) {
                                    i15 = FragmentTransaction.TRANSIT_FRAGMENT_MATCH_ACTIVITY_OPEN;
                                    if (i14 != 8197) {
                                        i16 = FragmentTransaction.TRANSIT_FRAGMENT_FADE;
                                        if (i14 != 4099) {
                                            i15 = i14 != 4100 ? 0 : FragmentTransaction.TRANSIT_FRAGMENT_MATCH_ACTIVITY_CLOSE;
                                        } else {
                                            i15 = i16;
                                        }
                                    }
                                } else {
                                    i15 = i16;
                                }
                            }
                            fragment3.setNextTransition(i15);
                            fragment3.setSharedElementNames(aVar.q, aVar.p);
                        }
                        switch (vd0Var2.a) {
                            case 1:
                                fragment3.setAnimations(vd0Var2.d, vd0Var2.e, vd0Var2.f, vd0Var2.g);
                                z7 = true;
                                fragmentManager2.U(fragment3, true);
                                fragmentManager2.O(fragment3);
                                break;
                            case 2:
                            default:
                                kq0.h(vd0Var2.a, "Unknown cmd: ");
                                break;
                            case 3:
                                fragment3.setAnimations(vd0Var2.d, vd0Var2.e, vd0Var2.f, vd0Var2.g);
                                fragmentManager2.a(fragment3);
                                z7 = true;
                                break;
                            case 4:
                                fragment3.setAnimations(vd0Var2.d, vd0Var2.e, vd0Var2.f, vd0Var2.g);
                                fragmentManager2.getClass();
                                Y(fragment3);
                                z7 = true;
                                break;
                            case 5:
                                fragment3.setAnimations(vd0Var2.d, vd0Var2.e, vd0Var2.f, vd0Var2.g);
                                fragmentManager2.U(fragment3, true);
                                fragmentManager2.H(fragment3);
                                z7 = true;
                                break;
                            case 6:
                                fragment3.setAnimations(vd0Var2.d, vd0Var2.e, vd0Var2.f, vd0Var2.g);
                                fragmentManager2.c(fragment3);
                                z7 = true;
                                break;
                            case 7:
                                fragment3.setAnimations(vd0Var2.d, vd0Var2.e, vd0Var2.f, vd0Var2.g);
                                fragmentManager2.U(fragment3, true);
                                fragmentManager2.h(fragment3);
                                z7 = true;
                                break;
                            case 8:
                                fragmentManager2.W(null);
                                z7 = true;
                                break;
                            case 9:
                                fragmentManager2.W(fragment3);
                                z7 = true;
                                break;
                            case 10:
                                vd0Var2.i = fragment3.mMaxState;
                                fragmentManager2.V(fragment3, vd0Var2.h);
                                z7 = true;
                                break;
                        }
                        return;
                    }
                    i12++;
                }
                boolean zBooleanValue = ((Boolean) arrayList2.get(i2 - 1)).booleanValue();
                ArrayList arrayList8 = this.o;
                if (z6 && !arrayList8.isEmpty()) {
                    LinkedHashSet linkedHashSet = new LinkedHashSet();
                    int size4 = arrayList.size();
                    int i17 = 0;
                    while (i17 < size4) {
                        Object obj2 = arrayList.get(i17);
                        i17++;
                        linkedHashSet.addAll(E((a) obj2));
                    }
                    if (this.h == null) {
                        int size5 = arrayList8.size();
                        int i18 = 0;
                        while (i18 < size5) {
                            Object obj3 = arrayList8.get(i18);
                            i18++;
                            OnBackStackChangedListener onBackStackChangedListener = (OnBackStackChangedListener) obj3;
                            Iterator it = linkedHashSet.iterator();
                            while (it.hasNext()) {
                                onBackStackChangedListener.onBackStackChangeStarted((Fragment) it.next(), zBooleanValue);
                            }
                        }
                        int size6 = arrayList8.size();
                        int i19 = 0;
                        while (i19 < size6) {
                            Object obj4 = arrayList8.get(i19);
                            i19++;
                            OnBackStackChangedListener onBackStackChangedListener2 = (OnBackStackChangedListener) obj4;
                            Iterator it2 = linkedHashSet.iterator();
                            while (it2.hasNext()) {
                                onBackStackChangedListener2.onBackStackChangeCommitted((Fragment) it2.next(), zBooleanValue);
                            }
                        }
                    }
                }
                for (int i20 = i7; i20 < i2; i20++) {
                    a aVar2 = (a) arrayList.get(i20);
                    if (zBooleanValue) {
                        for (int size7 = aVar2.c.size() - 1; size7 >= 0; size7--) {
                            Fragment fragment4 = ((vd0) aVar2.c.get(size7)).b;
                            if (fragment4 != null) {
                                g(fragment4).k();
                            }
                        }
                    } else {
                        ArrayList arrayList9 = aVar2.c;
                        int size8 = arrayList9.size();
                        int i21 = 0;
                        while (i21 < size8) {
                            Object obj5 = arrayList9.get(i21);
                            i21++;
                            Fragment fragment5 = ((vd0) obj5).b;
                            if (fragment5 != null) {
                                g(fragment5).k();
                            }
                        }
                    }
                }
                L(this.w, true);
                for (g0 g0Var : f(arrayList, i7, i2)) {
                    g0Var.e = zBooleanValue;
                    g0Var.k();
                    g0Var.e();
                }
                while (i7 < i2) {
                    a aVar3 = (a) arrayList.get(i7);
                    if (((Boolean) arrayList2.get(i7)).booleanValue() && aVar3.v >= 0) {
                        aVar3.v = -1;
                    }
                    if (aVar3.s != null) {
                        for (int i22 = 0; i22 < aVar3.s.size(); i22++) {
                            ((Runnable) aVar3.s.get(i22)).run();
                        }
                        aVar3.s = null;
                    }
                    i7++;
                }
                if (z6) {
                    for (int i23 = 0; i23 < arrayList8.size(); i23++) {
                        ((OnBackStackChangedListener) arrayList8.get(i23)).onBackStackChanged();
                    }
                    return;
                }
                return;
            }
            a aVar4 = (a) arrayList.get(i8);
            boolean zBooleanValue2 = ((Boolean) arrayList2.get(i8)).booleanValue();
            ArrayList arrayList10 = this.P;
            if (zBooleanValue2) {
                z = z3;
                i3 = i8;
                z2 = z4;
                int i24 = 1;
                ArrayList arrayList11 = aVar4.c;
                int size9 = arrayList11.size() - 1;
                while (size9 >= 0) {
                    vd0 vd0Var3 = (vd0) arrayList11.get(size9);
                    int i25 = vd0Var3.a;
                    if (i25 == i24) {
                        arrayList10.remove(vd0Var3.b);
                    } else if (i25 != 3) {
                        switch (i25) {
                            case 6:
                                arrayList10.add(vd0Var3.b);
                                break;
                            case 7:
                                arrayList10.remove(vd0Var3.b);
                                break;
                            case 8:
                                primaryNavigationFragment = null;
                                break;
                            case 9:
                                primaryNavigationFragment = vd0Var3.b;
                                break;
                            case 10:
                                vd0Var3.i = vd0Var3.h;
                                break;
                        }
                    } else {
                        arrayList10.add(vd0Var3.b);
                    }
                    size9--;
                    i24 = 1;
                }
            } else {
                ArrayList arrayList12 = aVar4.c;
                int i26 = 0;
                while (i26 < arrayList12.size()) {
                    vd0 vd0Var4 = (vd0) arrayList12.get(i26);
                    boolean z8 = z3;
                    int i27 = vd0Var4.a;
                    if (i27 != i9) {
                        i4 = i8;
                        if (i27 != 2) {
                            if (i27 == 3 || i27 == 6) {
                                arrayList10.remove(vd0Var4.b);
                                Fragment fragment6 = vd0Var4.b;
                                if (fragment6 == primaryNavigationFragment) {
                                    arrayList12.add(i26, new vd0(9, fragment6));
                                    i26++;
                                    primaryNavigationFragment = null;
                                }
                                i5 = 1;
                            } else if (i27 == 7) {
                                i5 = 1;
                            } else if (i27 == 8) {
                                arrayList12.add(i26, new vd0(primaryNavigationFragment, 9, 0));
                                vd0Var4.c = true;
                                i26++;
                                primaryNavigationFragment = vd0Var4.b;
                            }
                            i5 = 1;
                        } else {
                            Fragment fragment7 = vd0Var4.b;
                            int i28 = fragment7.mContainerId;
                            int size10 = arrayList10.size() - 1;
                            boolean z9 = false;
                            while (size10 >= 0) {
                                int i29 = size10;
                                Fragment fragment8 = (Fragment) arrayList10.get(size10);
                                boolean z10 = z4;
                                if (fragment8.mContainerId != i28) {
                                    i28 = i28;
                                } else if (fragment8 == fragment7) {
                                    i28 = i28;
                                    z9 = true;
                                } else {
                                    if (fragment8 == primaryNavigationFragment) {
                                        i6 = 0;
                                        arrayList12.add(i26, new vd0(fragment8, 9, 0));
                                        i26++;
                                        primaryNavigationFragment = null;
                                    } else {
                                        i6 = 0;
                                    }
                                    vd0 vd0Var5 = new vd0(fragment8, 3, i6);
                                    vd0Var5.d = vd0Var4.d;
                                    vd0Var5.f = vd0Var4.f;
                                    vd0Var5.e = vd0Var4.e;
                                    vd0Var5.g = vd0Var4.g;
                                    arrayList12.add(i26, vd0Var5);
                                    arrayList10.remove(fragment8);
                                    i26++;
                                    primaryNavigationFragment = primaryNavigationFragment;
                                }
                                size10 = i29 - 1;
                                i28 = i28;
                                z4 = z10;
                            }
                            z4 = z4;
                            i5 = 1;
                            if (z9) {
                                arrayList12.remove(i26);
                                i26--;
                            } else {
                                vd0Var4.a = 1;
                                vd0Var4.c = true;
                                arrayList10.add(fragment7);
                            }
                        }
                        i26 += i5;
                        i9 = i5;
                        z3 = z8;
                        i8 = i4;
                        z4 = z4;
                    } else {
                        i4 = i8;
                        i5 = i9;
                    }
                    z4 = z4;
                    arrayList10.add(vd0Var4.b);
                    i26 += i5;
                    i9 = i5;
                    z3 = z8;
                    i8 = i4;
                    z4 = z4;
                }
                z = z3;
                i3 = i8;
                z2 = z4;
            }
            z4 = z2 || aVar4.i;
            i8 = i3 + 1;
            z3 = z;
        }
    }

    public final int B(String str, int i, boolean z) {
        if (this.d.isEmpty()) {
            return -1;
        }
        if (str == null && i < 0) {
            if (z) {
                return 0;
            }
            return this.d.size() - 1;
        }
        int size = this.d.size() - 1;
        while (size >= 0) {
            a aVar = (a) this.d.get(size);
            if ((str != null && str.equals(aVar.k)) || (i >= 0 && i == aVar.v)) {
                break;
            }
            size--;
        }
        if (size < 0) {
            return size;
        }
        if (!z) {
            if (size == this.d.size() - 1) {
                return -1;
            }
            return size + 1;
        }
        while (size > 0) {
            a aVar2 = (a) this.d.get(size - 1);
            if ((str == null || !str.equals(aVar2.k)) && (i < 0 || i != aVar2.v)) {
                break;
            }
            size--;
        }
        return size;
    }

    public final void D() {
        for (g0 g0Var : e()) {
            if (g0Var.f) {
                if (isLoggingEnabled(2)) {
                    Log.v(TAG, "SpecialEffectsController: Forcing postponed operations");
                }
                g0Var.f = false;
                g0Var.e();
            }
        }
    }

    public final ViewGroup F(Fragment fragment) {
        ViewGroup viewGroup = fragment.mContainer;
        if (viewGroup != null) {
            return viewGroup;
        }
        if (fragment.mContainerId <= 0 || !this.y.onHasView()) {
            return null;
        }
        View viewOnFindViewById = this.y.onFindViewById(fragment.mContainerId);
        if (viewOnFindViewById instanceof ViewGroup) {
            return (ViewGroup) viewOnFindViewById;
        }
        return null;
    }

    public final rc G() {
        Fragment fragment = this.z;
        return fragment != null ? fragment.mFragmentManager.G() : this.D;
    }

    public final void H(Fragment fragment) {
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "hide: " + fragment);
        }
        if (fragment.mHidden) {
            return;
        }
        fragment.mHidden = true;
        fragment.mHiddenChanged = true ^ fragment.mHiddenChanged;
        X(fragment);
    }

    public final boolean J() {
        Fragment fragment = this.z;
        if (fragment == null) {
            return true;
        }
        return fragment.isAdded() && this.z.getParentFragmentManager().J();
    }

    public final void L(int i, boolean z) {
        FragmentHostCallback fragmentHostCallback;
        if (this.x == null && i != -1) {
            my1.k("No activity");
            return;
        }
        if (z || i != this.w) {
            this.w = i;
            c0 c0Var = this.c;
            HashMap map = c0Var.b;
            ArrayList arrayList = c0Var.a;
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                b0 b0Var = (b0) map.get(((Fragment) obj).mWho);
                if (b0Var != null) {
                    b0Var.k();
                }
            }
            for (b0 b0Var2 : map.values()) {
                if (b0Var2 != null) {
                    b0Var2.k();
                    Fragment fragment = b0Var2.c;
                    if (fragment.mRemoving && !fragment.isInBackStack()) {
                        if (fragment.mBeingSaved && !c0Var.c.containsKey(fragment.mWho)) {
                            c0Var.i(b0Var2.n(), fragment.mWho);
                        }
                        c0Var.h(b0Var2);
                    }
                }
            }
            ArrayList arrayListD = c0Var.d();
            int size2 = arrayListD.size();
            int i3 = 0;
            while (i3 < size2) {
                Object obj2 = arrayListD.get(i3);
                i3++;
                b0 b0Var3 = (b0) obj2;
                Fragment fragment2 = b0Var3.c;
                if (fragment2.mDeferStart) {
                    if (this.b) {
                        this.M = true;
                    } else {
                        fragment2.mDeferStart = false;
                        b0Var3.k();
                    }
                }
            }
            if (this.I && (fragmentHostCallback = this.x) != null && this.w == 7) {
                fragmentHostCallback.onSupportInvalidateOptionsMenu();
                this.I = false;
            }
        }
    }

    public final void M() {
        if (this.x == null) {
            return;
        }
        this.J = false;
        this.K = false;
        this.Q.g = false;
        for (Fragment fragment : this.c.f()) {
            if (fragment != null) {
                fragment.noteStateNotSaved();
            }
        }
    }

    public final boolean N(ArrayList arrayList, ArrayList arrayList2, String str, int i, int i2) {
        int iB = B(str, i, (i2 & 1) != 0);
        if (iB < 0) {
            return false;
        }
        for (int size = this.d.size() - 1; size >= iB; size--) {
            arrayList.add((a) this.d.remove(size));
            arrayList2.add(Boolean.TRUE);
        }
        return true;
    }

    public final void O(Fragment fragment) {
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "remove: " + fragment + " nesting=" + fragment.mBackStackNesting);
        }
        boolean zIsInBackStack = fragment.isInBackStack();
        if (fragment.mDetached && zIsInBackStack) {
            return;
        }
        c0 c0Var = this.c;
        synchronized (c0Var.a) {
            c0Var.a.remove(fragment);
        }
        fragment.mAdded = false;
        if (I(fragment)) {
            this.I = true;
        }
        fragment.mRemoving = true;
        X(fragment);
    }

    public final void P(ArrayList arrayList, ArrayList arrayList2) {
        if (arrayList.isEmpty()) {
            return;
        }
        if (arrayList.size() != arrayList2.size()) {
            my1.k("Internal error with the back stack records");
            return;
        }
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        while (i < size) {
            if (!((a) arrayList.get(i)).r) {
                if (i2 != i) {
                    A(arrayList, arrayList2, i2, i);
                }
                i2 = i + 1;
                if (((Boolean) arrayList2.get(i)).booleanValue()) {
                    while (i2 < size && ((Boolean) arrayList2.get(i2)).booleanValue() && !((a) arrayList.get(i2)).r) {
                        i2++;
                    }
                }
                A(arrayList, arrayList2, i, i2);
                i = i2 - 1;
            }
            i++;
        }
        if (i2 != size) {
            A(arrayList, arrayList2, i2, size);
        }
    }

    public final boolean Q(ArrayList arrayList, ArrayList arrayList2, String str) {
        xd xdVar = (xd) this.l.remove(str);
        boolean z = false;
        if (xdVar == null) {
            return false;
        }
        HashMap map = new HashMap();
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            a aVar = (a) obj;
            if (aVar.w) {
                ArrayList arrayList3 = aVar.c;
                int size2 = arrayList3.size();
                int i2 = 0;
                while (i2 < size2) {
                    Object obj2 = arrayList3.get(i2);
                    i2++;
                    Fragment fragment = ((vd0) obj2).b;
                    if (fragment != null) {
                        map.put(fragment.mWho, fragment);
                    }
                }
            }
        }
        ArrayList arrayList4 = xdVar.a;
        HashMap map2 = new HashMap(arrayList4.size());
        int size3 = arrayList4.size();
        int i3 = 0;
        while (i3 < size3) {
            Object obj3 = arrayList4.get(i3);
            i3++;
            String str2 = (String) obj3;
            Fragment fragment2 = (Fragment) map.get(str2);
            if (fragment2 != null) {
                map2.put(fragment2.mWho, fragment2);
            } else {
                Bundle bundleI = this.c.i(null, str2);
                if (bundleI != null) {
                    ClassLoader classLoader = getHost().getContext().getClassLoader();
                    Fragment fragmentA = ((a0) bundleI.getParcelable("state")).a(getFragmentFactory(), classLoader);
                    fragmentA.mSavedFragmentState = bundleI;
                    if (bundleI.getBundle("savedInstanceState") == null) {
                        fragmentA.mSavedFragmentState.putBundle("savedInstanceState", new Bundle());
                    }
                    Bundle bundle = bundleI.getBundle("arguments");
                    if (bundle != null) {
                        bundle.setClassLoader(classLoader);
                    }
                    fragmentA.setArguments(bundle);
                    map2.put(fragmentA.mWho, fragmentA);
                }
            }
        }
        ArrayList arrayList5 = new ArrayList();
        ArrayList arrayList6 = xdVar.b;
        int size4 = arrayList6.size();
        int i4 = 0;
        while (i4 < size4) {
            Object obj4 = arrayList6.get(i4);
            i4++;
            b bVar = (b) obj4;
            ArrayList arrayList7 = bVar.b;
            a aVar2 = new a(this);
            bVar.a(aVar2);
            for (int i5 = 0; i5 < arrayList7.size(); i5++) {
                String str3 = (String) arrayList7.get(i5);
                if (str3 != null) {
                    Fragment fragment3 = (Fragment) map2.get(str3);
                    if (fragment3 == null) {
                        my1.l("Restoring FragmentTransaction ", bVar.f, " failed due to missing saved state for Fragment (", str3, ")");
                        return false;
                    }
                    ((vd0) aVar2.c.get(i5)).b = fragment3;
                }
            }
            arrayList5.add(aVar2);
        }
        int size5 = arrayList5.size();
        int i6 = 0;
        while (i6 < size5) {
            Object obj5 = arrayList5.get(i6);
            i6++;
            ((a) obj5).a(arrayList, arrayList2);
            z = true;
        }
        return z;
    }

    public final void R(Bundle bundle) {
        v vVar;
        Bundle bundle2;
        b0 b0Var;
        Bundle bundle3;
        Bundle bundle4;
        for (String str : bundle.keySet()) {
            if (str.startsWith("result_") && (bundle4 = bundle.getBundle(str)) != null) {
                bundle4.setClassLoader(this.x.getContext().getClassLoader());
                this.m.put(str.substring(7), bundle4);
            }
        }
        HashMap map = new HashMap();
        for (String str2 : bundle.keySet()) {
            if (str2.startsWith("fragment_") && (bundle3 = bundle.getBundle(str2)) != null) {
                bundle3.setClassLoader(this.x.getContext().getClassLoader());
                map.put(str2.substring(9), bundle3);
            }
        }
        c0 c0Var = this.c;
        HashMap map2 = c0Var.c;
        HashMap map3 = c0Var.b;
        map2.clear();
        map2.putAll(map);
        dd0 dd0Var = (dd0) bundle.getParcelable("state");
        if (dd0Var == null) {
            return;
        }
        map3.clear();
        ArrayList arrayList = dd0Var.a;
        int size = arrayList.size();
        int i = 0;
        while (true) {
            vVar = this.p;
            int i2 = 2;
            if (i >= size) {
                break;
            }
            Object obj = arrayList.get(i);
            i++;
            Bundle bundleI = c0Var.i(null, (String) obj);
            if (bundleI != null) {
                Fragment fragment = (Fragment) this.Q.b.get(((a0) bundleI.getParcelable("state")).b);
                if (fragment != null) {
                    if (isLoggingEnabled(2)) {
                        Log.v(TAG, "restoreSaveState: re-attaching retained " + fragment);
                    }
                    b0Var = new b0(vVar, c0Var, fragment, bundleI);
                    bundle2 = bundleI;
                } else {
                    i2 = 2;
                    bundle2 = bundleI;
                    b0Var = new b0(this.p, this.c, this.x.getContext().getClassLoader(), getFragmentFactory(), bundleI);
                }
                Fragment fragment2 = b0Var.c;
                fragment2.mSavedFragmentState = bundle2;
                fragment2.mFragmentManager = this;
                if (isLoggingEnabled(i2)) {
                    Log.v(TAG, "restoreSaveState: active (" + fragment2.mWho + "): " + fragment2);
                }
                b0Var.l(this.x.getContext().getClassLoader());
                c0Var.g(b0Var);
                b0Var.e = this.w;
            }
        }
        z zVar = this.Q;
        zVar.getClass();
        ArrayList arrayList2 = new ArrayList(zVar.b.values());
        int size2 = arrayList2.size();
        int i3 = 0;
        while (i3 < size2) {
            Object obj2 = arrayList2.get(i3);
            i3++;
            Fragment fragment3 = (Fragment) obj2;
            if (map3.get(fragment3.mWho) == null) {
                if (isLoggingEnabled(2)) {
                    Log.v(TAG, "Discarding retained Fragment " + fragment3 + " that was not found in the set of active Fragments " + dd0Var.a);
                }
                this.Q.f(fragment3);
                fragment3.mFragmentManager = this;
                b0 b0Var2 = new b0(vVar, c0Var, fragment3);
                b0Var2.e = 1;
                b0Var2.k();
                fragment3.mRemoving = true;
                b0Var2.k();
            }
        }
        ArrayList arrayList3 = dd0Var.b;
        c0Var.a.clear();
        if (arrayList3 != null) {
            int size3 = arrayList3.size();
            int i4 = 0;
            while (i4 < size3) {
                Object obj3 = arrayList3.get(i4);
                i4++;
                String str3 = (String) obj3;
                Fragment fragmentB = c0Var.b(str3);
                if (fragmentB == null) {
                    my1.k(b2.q("No instantiated fragment for (", str3, ")"));
                    return;
                }
                if (isLoggingEnabled(2)) {
                    Log.v(TAG, "restoreSaveState: added (" + str3 + "): " + fragmentB);
                }
                c0Var.a(fragmentB);
            }
        }
        if (dd0Var.c != null) {
            this.d = new ArrayList(dd0Var.c.length);
            int i5 = 0;
            while (true) {
                b[] bVarArr = dd0Var.c;
                if (i5 >= bVarArr.length) {
                    break;
                }
                b bVar = bVarArr[i5];
                ArrayList arrayList4 = bVar.b;
                a aVar = new a(this);
                bVar.a(aVar);
                aVar.v = bVar.g;
                for (int i6 = 0; i6 < arrayList4.size(); i6++) {
                    String str4 = (String) arrayList4.get(i6);
                    if (str4 != null) {
                        ((vd0) aVar.c.get(i6)).b = c0Var.b(str4);
                    }
                }
                aVar.e(1);
                if (isLoggingEnabled(2)) {
                    StringBuilder sbT = b2.t(i5, "restoreAllState: back stack #", " (index ");
                    sbT.append(aVar.v);
                    sbT.append("): ");
                    sbT.append(aVar);
                    Log.v(TAG, sbT.toString());
                    PrintWriter printWriter = new PrintWriter(new eu0());
                    aVar.h("  ", printWriter, false);
                    printWriter.close();
                }
                this.d.add(aVar);
                i5++;
            }
        } else {
            this.d = new ArrayList();
        }
        this.k.set(dd0Var.d);
        String str5 = dd0Var.e;
        if (str5 != null) {
            Fragment fragmentB2 = c0Var.b(str5);
            this.A = fragmentB2;
            r(fragmentB2);
        }
        ArrayList arrayList5 = dd0Var.f;
        if (arrayList5 != null) {
            for (int i7 = 0; i7 < arrayList5.size(); i7++) {
                this.l.put((String) arrayList5.get(i7), (xd) dd0Var.g.get(i7));
            }
        }
        this.H = new ArrayDeque(dd0Var.h);
    }

    public final Bundle S() {
        int i;
        ArrayList arrayList;
        b[] bVarArr;
        Bundle bundle = new Bundle();
        D();
        v();
        y(true);
        this.J = true;
        this.Q.g = true;
        c0 c0Var = this.c;
        c0Var.getClass();
        HashMap map = c0Var.b;
        ArrayList arrayList2 = new ArrayList(map.size());
        for (b0 b0Var : map.values()) {
            if (b0Var != null) {
                Fragment fragment = b0Var.c;
                c0Var.i(b0Var.n(), fragment.mWho);
                arrayList2.add(fragment.mWho);
                if (isLoggingEnabled(2)) {
                    Log.v(TAG, "Saved state of " + fragment + ": " + fragment.mSavedFragmentState);
                }
            }
        }
        HashMap map2 = this.c.c;
        if (!map2.isEmpty()) {
            c0 c0Var2 = this.c;
            synchronized (c0Var2.a) {
                try {
                    if (c0Var2.a.isEmpty()) {
                        arrayList = null;
                    } else {
                        arrayList = new ArrayList(c0Var2.a.size());
                        ArrayList arrayList3 = c0Var2.a;
                        int size = arrayList3.size();
                        int i2 = 0;
                        while (i2 < size) {
                            Object obj = arrayList3.get(i2);
                            i2++;
                            Fragment fragment2 = (Fragment) obj;
                            arrayList.add(fragment2.mWho);
                            if (isLoggingEnabled(2)) {
                                Log.v(TAG, "saveAllState: adding fragment (" + fragment2.mWho + "): " + fragment2);
                            }
                        }
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
            int size2 = this.d.size();
            if (size2 > 0) {
                bVarArr = new b[size2];
                for (i = 0; i < size2; i++) {
                    bVarArr[i] = new b((a) this.d.get(i));
                    if (isLoggingEnabled(2)) {
                        StringBuilder sbT = b2.t(i, "saveAllState: adding back stack #", ": ");
                        sbT.append(this.d.get(i));
                        Log.v(TAG, sbT.toString());
                    }
                }
            } else {
                bVarArr = null;
            }
            dd0 dd0Var = new dd0();
            dd0Var.e = null;
            ArrayList arrayList4 = new ArrayList();
            dd0Var.f = arrayList4;
            ArrayList arrayList5 = new ArrayList();
            dd0Var.g = arrayList5;
            dd0Var.a = arrayList2;
            dd0Var.b = arrayList;
            dd0Var.c = bVarArr;
            dd0Var.d = this.k.get();
            Fragment fragment3 = this.A;
            if (fragment3 != null) {
                dd0Var.e = fragment3.mWho;
            }
            arrayList4.addAll(this.l.keySet());
            arrayList5.addAll(this.l.values());
            dd0Var.h = new ArrayList(this.H);
            bundle.putParcelable("state", dd0Var);
            for (String str : this.m.keySet()) {
                bundle.putBundle(b2.p("result_", str), (Bundle) this.m.get(str));
            }
            for (String str2 : map2.keySet()) {
                bundle.putBundle(b2.p("fragment_", str2), (Bundle) map2.get(str2));
            }
        } else if (isLoggingEnabled(2)) {
            Log.v(TAG, "saveAllState: no fragments!");
            return bundle;
        }
        return bundle;
    }

    public final void T() {
        synchronized (this.a) {
            try {
                if (this.a.size() == 1) {
                    this.x.getHandler().removeCallbacks(this.S);
                    this.x.getHandler().post(this.S);
                    a0();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void U(Fragment fragment, boolean z) {
        ViewGroup viewGroupF = F(fragment);
        if (viewGroupF == null || !(viewGroupF instanceof FragmentContainerView)) {
            return;
        }
        ((FragmentContainerView) viewGroupF).setDrawDisappearingViewsLast(!z);
    }

    public final void V(Fragment fragment, Lifecycle.State state) {
        if (fragment.equals(this.c.b(fragment.mWho)) && (fragment.mHost == null || fragment.mFragmentManager == this)) {
            fragment.mMaxState = state;
        } else {
            cs.i("Fragment ", fragment, " is not an active fragment of FragmentManager ", this);
        }
    }

    public final void W(Fragment fragment) {
        if (fragment != null) {
            if (!fragment.equals(this.c.b(fragment.mWho)) || (fragment.mHost != null && fragment.mFragmentManager != this)) {
                cs.i("Fragment ", fragment, " is not an active fragment of FragmentManager ", this);
                return;
            }
        }
        Fragment fragment2 = this.A;
        this.A = fragment;
        r(fragment2);
        r(this.A);
    }

    public final void X(Fragment fragment) {
        ViewGroup viewGroupF = F(fragment);
        if (viewGroupF != null) {
            if (fragment.getPopExitAnim() + fragment.getPopEnterAnim() + fragment.getExitAnim() + fragment.getEnterAnim() > 0) {
                int i = wg1.visible_removing_fragment_view_tag;
                if (viewGroupF.getTag(i) == null) {
                    viewGroupF.setTag(i, fragment);
                }
                ((Fragment) viewGroupF.getTag(i)).setPopDirection(fragment.getPopDirection());
            }
        }
    }

    public final void Z(RuntimeException runtimeException) {
        Log.e(TAG, runtimeException.getMessage());
        Log.e(TAG, "Activity state:");
        PrintWriter printWriter = new PrintWriter(new eu0());
        FragmentHostCallback fragmentHostCallback = this.x;
        if (fragmentHostCallback != null) {
            try {
                fragmentHostCallback.onDump("  ", null, printWriter, new String[0]);
                throw runtimeException;
            } catch (Exception e) {
                Log.e(TAG, "Failed dumping state", e);
                throw runtimeException;
            }
        }
        try {
            dump("  ", null, printWriter, new String[0]);
            throw runtimeException;
        } catch (Exception e2) {
            Log.e(TAG, "Failed dumping state", e2);
            throw runtimeException;
        }
    }

    public final b0 a(Fragment fragment) {
        String str = fragment.mPreviousWho;
        if (str != null) {
            FragmentStrictMode.onFragmentReuse(fragment, str);
        }
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "add: " + fragment);
        }
        b0 b0VarG = g(fragment);
        fragment.mFragmentManager = this;
        c0 c0Var = this.c;
        c0Var.g(b0VarG);
        if (!fragment.mDetached) {
            c0Var.a(fragment);
            fragment.mRemoving = false;
            if (fragment.mView == null) {
                fragment.mHiddenChanged = false;
            }
            if (I(fragment)) {
                this.I = true;
            }
        }
        return b0VarG;
    }

    public final void a0() {
        synchronized (this.a) {
            try {
                if (!this.a.isEmpty()) {
                    this.j.setEnabled(true);
                    if (isLoggingEnabled(3)) {
                        Log.d(TAG, "FragmentManager " + this + " enabling OnBackPressedCallback, caused by non-empty pending actions");
                    }
                    return;
                }
                boolean z = getBackStackEntryCount() > 0 && K(this.z);
                if (isLoggingEnabled(3)) {
                    Log.d(TAG, "OnBackPressedCallback for FragmentManager " + this + " enabled state is " + z);
                }
                this.j.setEnabled(z);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public void addFragmentOnAttachListener(FragmentOnAttachListener fragmentOnAttachListener) {
        this.q.add(fragmentOnAttachListener);
    }

    public void addOnBackStackChangedListener(OnBackStackChangedListener onBackStackChangedListener) {
        this.o.add(onBackStackChangedListener);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void b(FragmentHostCallback fragmentHostCallback, FragmentContainer fragmentContainer, Fragment fragment) {
        z zVar;
        if (this.x != null) {
            my1.k("Already attached");
            return;
        }
        this.x = fragmentHostCallback;
        this.y = fragmentContainer;
        this.z = fragment;
        if (fragment != null) {
            addFragmentOnAttachListener(new vc0(fragment));
        } else if (fragmentHostCallback instanceof FragmentOnAttachListener) {
            addFragmentOnAttachListener((FragmentOnAttachListener) fragmentHostCallback);
        }
        if (this.z != null) {
            a0();
        }
        if (fragmentHostCallback instanceof z81) {
            z81 z81Var = (z81) fragmentHostCallback;
            OnBackPressedDispatcher onBackPressedDispatcher = z81Var.getOnBackPressedDispatcher();
            this.g = onBackPressedDispatcher;
            LifecycleOwner lifecycleOwner = z81Var;
            if (fragment != null) {
                lifecycleOwner = fragment;
            }
            onBackPressedDispatcher.addCallback(lifecycleOwner, this.j);
        }
        byte b = 0;
        if (fragment != null) {
            z zVar2 = fragment.mFragmentManager.Q;
            HashMap map = zVar2.c;
            zVar = (z) map.get(fragment.mWho);
            if (zVar == null) {
                zVar = new z(zVar2.e);
                map.put(fragment.mWho, zVar);
            }
            this.Q = zVar;
        } else if (fragmentHostCallback instanceof ViewModelStoreOwner) {
            zVar = (z) new ViewModelProvider(((ViewModelStoreOwner) fragmentHostCallback).getViewModelStore(), z.h).get(z.class);
            this.Q = zVar;
        } else {
            zVar = new z(false);
            this.Q = zVar;
        }
        zVar.g = isStateSaved();
        this.c.d = this.Q;
        Object obj = this.x;
        byte b2 = 1;
        if ((obj instanceof tq1) && fragment == null) {
            SavedStateRegistry savedStateRegistry = ((tq1) obj).getSavedStateRegistry();
            savedStateRegistry.registerSavedStateProvider("android:support:fragments", new vp(this, b2));
            Bundle bundleConsumeRestoredStateForKey = savedStateRegistry.consumeRestoredStateForKey("android:support:fragments");
            if (bundleConsumeRestoredStateForKey != null) {
                R(bundleConsumeRestoredStateForKey);
            }
        }
        Object obj2 = this.x;
        if (obj2 instanceof q3) {
            ActivityResultRegistry activityResultRegistry = ((q3) obj2).getActivityResultRegistry();
            String strConcat = "FragmentManager:".concat(fragment != null ? b2.s(new StringBuilder(), fragment.mWho, ":") : "");
            this.E = activityResultRegistry.register(strConcat.concat("StartActivityForResult"), new i3(), new rc0(this, b2));
            this.F = activityResultRegistry.register(strConcat.concat("StartIntentSenderForResult"), new xc0(), new rc0(this, (byte) 2));
            this.G = activityResultRegistry.register(strConcat.concat("RequestPermissions"), new androidx.activity.result.contract.i(), new rc0(this, b));
        }
        Object obj3 = this.x;
        if (obj3 instanceof a91) {
            ((a91) obj3).addOnConfigurationChangedListener(this.r);
        }
        Object obj4 = this.x;
        if (obj4 instanceof i91) {
            ((i91) obj4).addOnTrimMemoryListener(this.s);
        }
        Object obj5 = this.x;
        if (obj5 instanceof f91) {
            ((f91) obj5).addOnMultiWindowModeChangedListener(this.t);
        }
        Object obj6 = this.x;
        if (obj6 instanceof g91) {
            ((g91) obj6).addOnPictureInPictureModeChangedListener(this.u);
        }
        Object obj7 = this.x;
        if ((obj7 instanceof pz0) && fragment == null) {
            ((pz0) obj7).addMenuProvider(this.v);
        }
    }

    public FragmentTransaction beginTransaction() {
        return new a(this);
    }

    public final void c(Fragment fragment) {
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "attach: " + fragment);
        }
        if (fragment.mDetached) {
            fragment.mDetached = false;
            if (fragment.mAdded) {
                return;
            }
            this.c.a(fragment);
            if (isLoggingEnabled(2)) {
                Log.v(TAG, "add from attach: " + fragment);
            }
            if (I(fragment)) {
                this.I = true;
            }
        }
    }

    public void clearBackStack(String str) {
        w(new wc0(this, str, (byte) 0), false);
    }

    public final void clearFragmentResult(String str) {
        this.m.remove(str);
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "Clearing fragment result with key " + str);
        }
    }

    public final void clearFragmentResultListener(String str) {
        zc0 zc0Var = (zc0) this.n.remove(str);
        if (zc0Var != null) {
            zc0Var.a.removeObserver(zc0Var.c);
        }
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "Clearing FragmentResultListener for key " + str);
        }
    }

    public final void d() {
        this.b = false;
        this.O.clear();
        this.N.clear();
    }

    public void dump(String str, FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
        int size;
        String str2 = str + "    ";
        c0 c0Var = this.c;
        ArrayList arrayList = c0Var.a;
        String str3 = str + "    ";
        HashMap map = c0Var.b;
        if (!map.isEmpty()) {
            printWriter.print(str);
            printWriter.println("Active Fragments:");
            for (b0 b0Var : map.values()) {
                printWriter.print(str);
                if (b0Var != null) {
                    Fragment fragment = b0Var.c;
                    printWriter.println(fragment);
                    fragment.dump(str3, fileDescriptor, printWriter, strArr);
                } else {
                    printWriter.println("null");
                }
            }
        }
        int size2 = arrayList.size();
        if (size2 > 0) {
            printWriter.print(str);
            printWriter.println("Added Fragments:");
            for (int i = 0; i < size2; i++) {
                Fragment fragment2 = (Fragment) arrayList.get(i);
                printWriter.print(str);
                printWriter.print("  #");
                printWriter.print(i);
                printWriter.print(": ");
                printWriter.println(fragment2.toString());
            }
        }
        ArrayList arrayList2 = this.e;
        if (arrayList2 != null && (size = arrayList2.size()) > 0) {
            printWriter.print(str);
            printWriter.println("Fragments Created Menus:");
            for (int i2 = 0; i2 < size; i2++) {
                Fragment fragment3 = (Fragment) this.e.get(i2);
                printWriter.print(str);
                printWriter.print("  #");
                printWriter.print(i2);
                printWriter.print(": ");
                printWriter.println(fragment3.toString());
            }
        }
        int size3 = this.d.size();
        if (size3 > 0) {
            printWriter.print(str);
            printWriter.println("Back Stack:");
            for (int i3 = 0; i3 < size3; i3++) {
                a aVar = (a) this.d.get(i3);
                printWriter.print(str);
                printWriter.print("  #");
                printWriter.print(i3);
                printWriter.print(": ");
                printWriter.println(aVar.toString());
                aVar.h(str2, printWriter, true);
            }
        }
        printWriter.print(str);
        printWriter.println("Back Stack Index: " + this.k.get());
        synchronized (this.a) {
            try {
                int size4 = this.a.size();
                if (size4 > 0) {
                    printWriter.print(str);
                    printWriter.println("Pending Actions:");
                    for (int i4 = 0; i4 < size4; i4++) {
                        Object obj = (ad0) this.a.get(i4);
                        printWriter.print(str);
                        printWriter.print("  #");
                        printWriter.print(i4);
                        printWriter.print(": ");
                        printWriter.println(obj);
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        printWriter.print(str);
        printWriter.println("FragmentManager misc state:");
        printWriter.print(str);
        printWriter.print("  mHost=");
        printWriter.println(this.x);
        printWriter.print(str);
        printWriter.print("  mContainer=");
        printWriter.println(this.y);
        if (this.z != null) {
            printWriter.print(str);
            printWriter.print("  mParent=");
            printWriter.println(this.z);
        }
        printWriter.print(str);
        printWriter.print("  mCurState=");
        printWriter.print(this.w);
        printWriter.print(" mStateSaved=");
        printWriter.print(this.J);
        printWriter.print(" mStopped=");
        printWriter.print(this.K);
        printWriter.print(" mDestroyed=");
        printWriter.println(this.L);
        if (this.I) {
            printWriter.print(str);
            printWriter.print("  mNeedMenuInvalidate=");
            printWriter.println(this.I);
        }
    }

    public final HashSet e() {
        Object hVar;
        HashSet hashSet = new HashSet();
        ArrayList arrayListD = this.c.d();
        int size = arrayListD.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayListD.get(i);
            i++;
            ViewGroup viewGroup = ((b0) obj).c.mContainer;
            if (viewGroup != null) {
                rc rcVarG = G();
                g0.Companion.getClass();
                rcVarG.getClass();
                int i2 = wg1.special_effects_controller_view_tag;
                Object tag = viewGroup.getTag(i2);
                if (tag instanceof g0) {
                    hVar = (g0) tag;
                } else {
                    hVar = new h(viewGroup);
                    viewGroup.setTag(i2, hVar);
                }
                hashSet.add(hVar);
            }
        }
        return hashSet;
    }

    public boolean executePendingTransactions() {
        boolean zY = y(true);
        D();
        return zY;
    }

    public final HashSet f(ArrayList arrayList, int i, int i2) {
        ViewGroup viewGroup;
        HashSet hashSet = new HashSet();
        while (i < i2) {
            ArrayList arrayList2 = ((a) arrayList.get(i)).c;
            int size = arrayList2.size();
            int i3 = 0;
            while (i3 < size) {
                Object obj = arrayList2.get(i3);
                i3++;
                Fragment fragment = ((vd0) obj).b;
                if (fragment != null && (viewGroup = fragment.mContainer) != null) {
                    hashSet.add(g0.i(viewGroup, this));
                }
            }
            i++;
        }
        return hashSet;
    }

    public Fragment findFragmentById(int i) {
        c0 c0Var = this.c;
        ArrayList arrayList = c0Var.a;
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            Fragment fragment = (Fragment) arrayList.get(size);
            if (fragment != null && fragment.mFragmentId == i) {
                return fragment;
            }
        }
        for (b0 b0Var : c0Var.b.values()) {
            if (b0Var != null) {
                Fragment fragment2 = b0Var.c;
                if (fragment2.mFragmentId == i) {
                    return fragment2;
                }
            }
        }
        return null;
    }

    public Fragment findFragmentByTag(String str) {
        c0 c0Var = this.c;
        ArrayList arrayList = c0Var.a;
        if (str != null) {
            for (int size = arrayList.size() - 1; size >= 0; size--) {
                Fragment fragment = (Fragment) arrayList.get(size);
                if (fragment != null && str.equals(fragment.mTag)) {
                    return fragment;
                }
            }
        }
        if (str == null) {
            return null;
        }
        for (b0 b0Var : c0Var.b.values()) {
            if (b0Var != null) {
                Fragment fragment2 = b0Var.c;
                if (str.equals(fragment2.mTag)) {
                    return fragment2;
                }
            }
        }
        return null;
    }

    public final b0 g(Fragment fragment) {
        String str = fragment.mWho;
        c0 c0Var = this.c;
        b0 b0Var = (b0) c0Var.b.get(str);
        if (b0Var != null) {
            return b0Var;
        }
        b0 b0Var2 = new b0(this.p, c0Var, fragment);
        b0Var2.l(this.x.getContext().getClassLoader());
        b0Var2.e = this.w;
        return b0Var2;
    }

    public BackStackEntry getBackStackEntryAt(int i) {
        if (i != this.d.size()) {
            return (BackStackEntry) this.d.get(i);
        }
        a aVar = this.h;
        if (aVar != null) {
            return aVar;
        }
        throw new IndexOutOfBoundsException();
    }

    public int getBackStackEntryCount() {
        return this.d.size() + (this.h != null ? 1 : 0);
    }

    public Fragment getFragment(Bundle bundle, String str) {
        String string = bundle.getString(str);
        if (string == null) {
            return null;
        }
        Fragment fragmentB = this.c.b(string);
        if (fragmentB != null) {
            return fragmentB;
        }
        Z(new IllegalStateException("Fragment no longer exists for key " + str + ": unique id " + string));
        throw null;
    }

    public FragmentFactory getFragmentFactory() {
        FragmentFactory fragmentFactory = this.B;
        if (fragmentFactory != null) {
            return fragmentFactory;
        }
        Fragment fragment = this.z;
        return fragment != null ? fragment.mFragmentManager.getFragmentFactory() : this.C;
    }

    public List<Fragment> getFragments() {
        return this.c.f();
    }

    public FragmentHostCallback<?> getHost() {
        return this.x;
    }

    public Fragment getPrimaryNavigationFragment() {
        return this.A;
    }

    public FragmentStrictMode.Policy getStrictModePolicy() {
        return this.R;
    }

    public final void h(Fragment fragment) {
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "detach: " + fragment);
        }
        if (fragment.mDetached) {
            return;
        }
        fragment.mDetached = true;
        if (fragment.mAdded) {
            if (isLoggingEnabled(2)) {
                Log.v(TAG, "remove from detach: " + fragment);
            }
            c0 c0Var = this.c;
            synchronized (c0Var.a) {
                c0Var.a.remove(fragment);
            }
            fragment.mAdded = false;
            if (I(fragment)) {
                this.I = true;
            }
            X(fragment);
        }
    }

    public final void i(boolean z, Configuration configuration) {
        if (z && (this.x instanceof a91)) {
            Z(new IllegalStateException("Do not call dispatchConfigurationChanged() on host. Host implements OnConfigurationChangedProvider and automatically dispatches configuration changes to fragments."));
            throw null;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null) {
                fragment.performConfigurationChanged(configuration);
                if (z) {
                    fragment.mChildFragmentManager.i(true, configuration);
                }
            }
        }
    }

    public boolean isDestroyed() {
        return this.L;
    }

    public boolean isStateSaved() {
        return this.J || this.K;
    }

    public final boolean j(MenuItem menuItem) {
        if (this.w < 1) {
            return false;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null && fragment.performContextItemSelected(menuItem)) {
                return true;
            }
        }
        return false;
    }

    public final boolean k(Menu menu, MenuInflater menuInflater) {
        if (this.w < 1) {
            return false;
        }
        ArrayList arrayList = null;
        boolean z = false;
        for (Fragment fragment : this.c.f()) {
            if (fragment != null && fragment.isMenuVisible() && fragment.performCreateOptionsMenu(menu, menuInflater)) {
                if (arrayList == null) {
                    arrayList = new ArrayList();
                }
                arrayList.add(fragment);
                z = true;
            }
        }
        if (this.e != null) {
            for (int i = 0; i < this.e.size(); i++) {
                Fragment fragment2 = (Fragment) this.e.get(i);
                if (arrayList == null || !arrayList.contains(fragment2)) {
                    fragment2.onDestroyOptionsMenu();
                }
            }
        }
        this.e = arrayList;
        return z;
    }

    public final void l() {
        boolean zIsChangingConfigurations = true;
        this.L = true;
        y(true);
        v();
        FragmentHostCallback fragmentHostCallback = this.x;
        boolean z = fragmentHostCallback instanceof ViewModelStoreOwner;
        c0 c0Var = this.c;
        if (z) {
            zIsChangingConfigurations = c0Var.d.f;
        } else if (fragmentHostCallback.getContext() instanceof Activity) {
            zIsChangingConfigurations = true ^ ((Activity) this.x.getContext()).isChangingConfigurations();
        }
        if (zIsChangingConfigurations) {
            Iterator it = this.l.values().iterator();
            while (it.hasNext()) {
                ArrayList arrayList = ((xd) it.next()).a;
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    c0Var.d.d((String) obj, false);
                }
            }
        }
        u(-1);
        Object obj2 = this.x;
        if (obj2 instanceof i91) {
            ((i91) obj2).removeOnTrimMemoryListener(this.s);
        }
        Object obj3 = this.x;
        if (obj3 instanceof a91) {
            ((a91) obj3).removeOnConfigurationChangedListener(this.r);
        }
        Object obj4 = this.x;
        if (obj4 instanceof f91) {
            ((f91) obj4).removeOnMultiWindowModeChangedListener(this.t);
        }
        Object obj5 = this.x;
        if (obj5 instanceof g91) {
            ((g91) obj5).removeOnPictureInPictureModeChangedListener(this.u);
        }
        Object obj6 = this.x;
        if ((obj6 instanceof pz0) && this.z == null) {
            ((pz0) obj6).removeMenuProvider(this.v);
        }
        this.x = null;
        this.y = null;
        this.z = null;
        if (this.g != null) {
            this.j.remove();
            this.g = null;
        }
        ActivityResultLauncher activityResultLauncher = this.E;
        if (activityResultLauncher != null) {
            activityResultLauncher.unregister();
            this.F.unregister();
            this.G.unregister();
        }
    }

    public final void m(boolean z) {
        if (z && (this.x instanceof i91)) {
            Z(new IllegalStateException("Do not call dispatchLowMemory() on host. Host implements OnTrimMemoryProvider and automatically dispatches low memory callbacks to fragments."));
            throw null;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null) {
                fragment.performLowMemory();
                if (z) {
                    fragment.mChildFragmentManager.m(true);
                }
            }
        }
    }

    public final void n(boolean z, boolean z2) {
        if (z2 && (this.x instanceof f91)) {
            Z(new IllegalStateException("Do not call dispatchMultiWindowModeChanged() on host. Host implements OnMultiWindowModeChangedProvider and automatically dispatches multi-window mode changes to fragments."));
            throw null;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null) {
                fragment.performMultiWindowModeChanged(z);
                if (z2) {
                    fragment.mChildFragmentManager.n(z, true);
                }
            }
        }
    }

    public final void o() {
        ArrayList arrayListE = this.c.e();
        int size = arrayListE.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayListE.get(i);
            i++;
            Fragment fragment = (Fragment) obj;
            if (fragment != null) {
                fragment.onHiddenChanged(fragment.isHidden());
                fragment.mChildFragmentManager.o();
            }
        }
    }

    public final void onContainerAvailable(FragmentContainerView fragmentContainerView) {
        View view;
        ArrayList arrayListD = this.c.d();
        int size = arrayListD.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayListD.get(i);
            i++;
            b0 b0Var = (b0) obj;
            Fragment fragment = b0Var.c;
            if (fragment.mContainerId == fragmentContainerView.getId() && (view = fragment.mView) != null && view.getParent() == null) {
                fragment.mContainer = fragmentContainerView;
                b0Var.b();
                b0Var.k();
            }
        }
    }

    @Deprecated
    public FragmentTransaction openTransaction() {
        return beginTransaction();
    }

    public final boolean p(MenuItem menuItem) {
        if (this.w < 1) {
            return false;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null && fragment.performOptionsItemSelected(menuItem)) {
                return true;
            }
        }
        return false;
    }

    public void popBackStack(int i, int i2, boolean z) {
        if (i >= 0) {
            w(new bd0(this, null, i, i2), z);
        } else {
            jj1.h(b2.j(i, "Bad id: "));
        }
    }

    public void putFragment(Bundle bundle, String str, Fragment fragment) {
        if (fragment.mFragmentManager == this) {
            bundle.putString(str, fragment.mWho);
        } else {
            Z(new IllegalStateException(b2.o("Fragment ", fragment, " is not currently in the FragmentManager")));
            throw null;
        }
    }

    public final void q(Menu menu) {
        if (this.w < 1) {
            return;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null) {
                fragment.performOptionsMenuClosed(menu);
            }
        }
    }

    public final void r(Fragment fragment) {
        if (fragment != null) {
            if (fragment.equals(this.c.b(fragment.mWho))) {
                fragment.performPrimaryNavigationFragmentChanged();
            }
        }
    }

    public void registerFragmentLifecycleCallbacks(FragmentLifecycleCallbacks fragmentLifecycleCallbacks, boolean z) {
        v vVar = this.p;
        vVar.getClass();
        fragmentLifecycleCallbacks.getClass();
        vVar.b.add(new u(fragmentLifecycleCallbacks, z));
    }

    public void removeFragmentOnAttachListener(FragmentOnAttachListener fragmentOnAttachListener) {
        this.q.remove(fragmentOnAttachListener);
    }

    public void removeOnBackStackChangedListener(OnBackStackChangedListener onBackStackChangedListener) {
        this.o.remove(onBackStackChangedListener);
    }

    public void restoreBackStack(String str) {
        w(new wc0(this, str, (byte) 1), false);
    }

    public final void s(boolean z, boolean z2) {
        if (z2 && (this.x instanceof g91)) {
            Z(new IllegalStateException("Do not call dispatchPictureInPictureModeChanged() on host. Host implements OnPictureInPictureModeChangedProvider and automatically dispatches picture-in-picture mode changes to fragments."));
            throw null;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null) {
                fragment.performPictureInPictureModeChanged(z);
                if (z2) {
                    fragment.mChildFragmentManager.s(z, true);
                }
            }
        }
    }

    public void saveBackStack(String str) {
        w(new y(this, str), false);
    }

    public Fragment.SavedState saveFragmentInstanceState(Fragment fragment) {
        b0 b0Var = (b0) this.c.b.get(fragment.mWho);
        if (b0Var != null) {
            Fragment fragment2 = b0Var.c;
            if (fragment2.equals(fragment)) {
                if (fragment2.mState > -1) {
                    return new Fragment.SavedState(b0Var.n());
                }
                return null;
            }
        }
        Z(new IllegalStateException(b2.o("Fragment ", fragment, " is not currently in the FragmentManager")));
        throw null;
    }

    public void setFragmentFactory(FragmentFactory fragmentFactory) {
        this.B = fragmentFactory;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x001c  */
    public final void setFragmentResult(String str, Bundle bundle) {
        zc0 zc0Var = (zc0) this.n.get(str);
        if (zc0Var != null) {
            if (zc0Var.a.getCurrentState().isAtLeast(Lifecycle.State.STARTED)) {
                zc0Var.onFragmentResult(str, bundle);
            } else {
                this.m.put(str, bundle);
            }
        } else {
            this.m.put(str, bundle);
        }
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "Setting fragment result with key " + str + " and result " + bundle);
        }
    }

    public final void setFragmentResultListener(String str, LifecycleOwner lifecycleOwner, FragmentResultListener fragmentResultListener) {
        Lifecycle lifecycle = lifecycleOwner.getLifecycle();
        if (lifecycle.getCurrentState() == Lifecycle.State.DESTROYED) {
            return;
        }
        uc0 uc0Var = new uc0(this, str, fragmentResultListener, lifecycle);
        zc0 zc0Var = (zc0) this.n.put(str, new zc0(lifecycle, fragmentResultListener, uc0Var));
        if (zc0Var != null) {
            zc0Var.a.removeObserver(zc0Var.c);
        }
        if (isLoggingEnabled(2)) {
            Log.v(TAG, "Setting FragmentResultListener with key " + str + " lifecycleOwner " + lifecycle + " and listener " + fragmentResultListener);
        }
        lifecycle.addObserver(uc0Var);
    }

    public void setStrictModePolicy(FragmentStrictMode.Policy policy) {
        this.R = policy;
    }

    public final boolean t(Menu menu) {
        boolean z = false;
        if (this.w < 1) {
            return false;
        }
        for (Fragment fragment : this.c.f()) {
            if (fragment != null && fragment.isMenuVisible() && fragment.performPrepareOptionsMenu(menu)) {
                z = true;
            }
        }
        return z;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(128);
        sb.append("FragmentManager{");
        sb.append(Integer.toHexString(System.identityHashCode(this)));
        sb.append(" in ");
        Fragment fragment = this.z;
        if (fragment != null) {
            sb.append(fragment.getClass().getSimpleName());
            sb.append("{");
            sb.append(Integer.toHexString(System.identityHashCode(this.z)));
            sb.append("}");
        } else {
            FragmentHostCallback fragmentHostCallback = this.x;
            if (fragmentHostCallback != null) {
                sb.append(fragmentHostCallback.getClass().getSimpleName());
                sb.append("{");
                sb.append(Integer.toHexString(System.identityHashCode(this.x)));
                sb.append("}");
            } else {
                sb.append("null");
            }
        }
        sb.append("}}");
        return sb.toString();
    }

    public final void u(int i) {
        try {
            this.b = true;
            for (b0 b0Var : this.c.b.values()) {
                if (b0Var != null) {
                    b0Var.e = i;
                }
            }
            L(i, false);
            Iterator it = e().iterator();
            while (it.hasNext()) {
                ((g0) it.next()).h();
            }
            this.b = false;
            y(true);
        } catch (Throwable th) {
            this.b = false;
            throw th;
        }
    }

    public void unregisterFragmentLifecycleCallbacks(FragmentLifecycleCallbacks fragmentLifecycleCallbacks) {
        v vVar = this.p;
        vVar.getClass();
        fragmentLifecycleCallbacks.getClass();
        synchronized (vVar.b) {
            int size = vVar.b.size();
            for (int i = 0; i < size; i++) {
                if (((u) vVar.b.get(i)).a == fragmentLifecycleCallbacks) {
                    vVar.b.remove(i);
                    break;
                }
            }
        }
    }

    public final void v() {
        Iterator it = e().iterator();
        while (it.hasNext()) {
            ((g0) it.next()).h();
        }
    }

    public final void w(ad0 ad0Var, boolean z) {
        if (!z) {
            if (this.x == null) {
                if (this.L) {
                    my1.k("FragmentManager has been destroyed");
                    return;
                } else {
                    my1.k("FragmentManager has not been attached to a host.");
                    return;
                }
            }
            if (isStateSaved()) {
                my1.k("Can not perform this action after onSaveInstanceState");
                return;
            }
        }
        synchronized (this.a) {
            try {
                if (this.x == null) {
                    if (!z) {
                        throw new IllegalStateException("Activity has been destroyed");
                    }
                } else {
                    this.a.add(ad0Var);
                    T();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void x(boolean z) {
        if (this.b) {
            my1.k("FragmentManager is already executing transactions");
            return;
        }
        if (this.x == null) {
            if (this.L) {
                my1.k("FragmentManager has been destroyed");
                return;
            } else {
                my1.k("FragmentManager has not been attached to a host.");
                return;
            }
        }
        if (Looper.myLooper() != this.x.getHandler().getLooper()) {
            my1.k("Must be called from main thread of fragment host");
            return;
        }
        if (!z && isStateSaved()) {
            my1.k("Can not perform this action after onSaveInstanceState");
        } else if (this.N == null) {
            this.N = new ArrayList();
            this.O = new ArrayList();
        }
    }

    public final boolean y(boolean z) {
        boolean zA;
        ArrayList arrayList;
        a aVar;
        x(z);
        if (!this.i && (aVar = this.h) != null) {
            aVar.u = false;
            aVar.f();
            if (isLoggingEnabled(3)) {
                Log.d(TAG, "Reversing mTransitioningOp " + this.h + " as part of execPendingActions for actions " + this.a);
            }
            this.h.g(false, false);
            this.a.add(0, this.h);
            ArrayList arrayList2 = this.h.c;
            int size = arrayList2.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList2.get(i);
                i++;
                Fragment fragment = ((vd0) obj).b;
                if (fragment != null) {
                    fragment.mTransitioning = false;
                }
            }
            this.h = null;
        }
        boolean z2 = false;
        while (true) {
            ArrayList arrayList3 = this.N;
            ArrayList arrayList4 = this.O;
            synchronized (this.a) {
                if (this.a.isEmpty()) {
                    zA = false;
                } else {
                    try {
                        int size2 = this.a.size();
                        int i2 = 0;
                        zA = false;
                        while (true) {
                            arrayList = this.a;
                            if (i2 >= size2) {
                                break;
                            }
                            zA |= ((ad0) arrayList.get(i2)).a(arrayList3, arrayList4);
                            i2++;
                            throw th;
                        }
                        arrayList.clear();
                        this.x.getHandler().removeCallbacks(this.S);
                    } catch (Throwable th) {
                        this.a.clear();
                        this.x.getHandler().removeCallbacks(this.S);
                        throw th;
                    }
                }
            }
            if (!zA) {
                break;
            }
            this.b = true;
            try {
                P(this.N, this.O);
                d();
                z2 = true;
            } catch (Throwable th2) {
                d();
                throw th2;
            }
        }
        a0();
        if (this.M) {
            this.M = false;
            ArrayList arrayListD = this.c.d();
            int size3 = arrayListD.size();
            int i3 = 0;
            while (i3 < size3) {
                Object obj2 = arrayListD.get(i3);
                i3++;
                b0 b0Var = (b0) obj2;
                Fragment fragment2 = b0Var.c;
                if (fragment2.mDeferStart) {
                    if (this.b) {
                        this.M = true;
                    } else {
                        fragment2.mDeferStart = false;
                        b0Var.k();
                    }
                }
            }
        }
        this.c.b.values().removeAll(Collections.singleton(null));
        return z2;
    }

    public final void z(a aVar, boolean z) {
        if (z && (this.x == null || this.L)) {
            return;
        }
        x(z);
        a aVar2 = this.h;
        if (aVar2 != null) {
            aVar2.u = false;
            aVar2.f();
            if (isLoggingEnabled(3)) {
                Log.d(TAG, "Reversing mTransitioningOp " + this.h + " as part of execSingleAction for action " + aVar);
            }
            this.h.g(false, false);
            this.h.a(this.N, this.O);
            ArrayList arrayList = this.h.c;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                Fragment fragment = ((vd0) obj).b;
                if (fragment != null) {
                    fragment.mTransitioning = false;
                }
            }
            this.h = null;
        }
        aVar.a(this.N, this.O);
        this.b = true;
        try {
            P(this.N, this.O);
            d();
            a0();
            boolean z2 = this.M;
            c0 c0Var = this.c;
            if (z2) {
                this.M = false;
                ArrayList arrayListD = c0Var.d();
                int size2 = arrayListD.size();
                int i2 = 0;
                while (i2 < size2) {
                    Object obj2 = arrayListD.get(i2);
                    i2++;
                    b0 b0Var = (b0) obj2;
                    Fragment fragment2 = b0Var.c;
                    if (fragment2.mDeferStart) {
                        if (this.b) {
                            this.M = true;
                        } else {
                            fragment2.mDeferStart = false;
                            b0Var.k();
                        }
                    }
                }
            }
            c0Var.b.values().removeAll(Collections.singleton(null));
        } catch (Throwable th) {
            d();
            throw th;
        }
    }

    public void popBackStack(String str, int i) {
        w(new bd0(this, str, -1, i), false);
    }

    public void popBackStack(int i, int i2) {
        popBackStack(i, i2, false);
    }

    public void popBackStack() {
        w(new bd0(this, null, -1, 0), false);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class FragmentLifecycleCallbacks {
        public void onFragmentDestroyed(FragmentManager fragmentManager, Fragment fragment) {
        }

        public void onFragmentDetached(FragmentManager fragmentManager, Fragment fragment) {
        }

        public void onFragmentPaused(FragmentManager fragmentManager, Fragment fragment) {
        }

        public void onFragmentResumed(FragmentManager fragmentManager, Fragment fragment) {
        }

        public void onFragmentStarted(FragmentManager fragmentManager, Fragment fragment) {
        }

        public void onFragmentStopped(FragmentManager fragmentManager, Fragment fragment) {
        }

        public void onFragmentViewDestroyed(FragmentManager fragmentManager, Fragment fragment) {
        }

        @Deprecated
        public void onFragmentActivityCreated(FragmentManager fragmentManager, Fragment fragment, Bundle bundle) {
        }

        public void onFragmentAttached(FragmentManager fragmentManager, Fragment fragment, Context context) {
        }

        public void onFragmentCreated(FragmentManager fragmentManager, Fragment fragment, Bundle bundle) {
        }

        public void onFragmentPreAttached(FragmentManager fragmentManager, Fragment fragment, Context context) {
        }

        public void onFragmentPreCreated(FragmentManager fragmentManager, Fragment fragment, Bundle bundle) {
        }

        public void onFragmentSaveInstanceState(FragmentManager fragmentManager, Fragment fragment, Bundle bundle) {
        }

        public void onFragmentViewCreated(FragmentManager fragmentManager, Fragment fragment, View view, Bundle bundle) {
        }
    }

    public boolean popBackStackImmediate(String str, int i) {
        return popBackStackImmediate(str, -1, i);
    }

    public boolean popBackStackImmediate(int i, int i2) {
        if (i >= 0) {
            return popBackStackImmediate(null, i, i2);
        }
        jj1.h(b2.j(i, "Bad id: "));
        return false;
    }

    public boolean popBackStackImmediate() {
        return popBackStackImmediate(null, -1, 0);
    }
}
