package androidx.fragment.app;

import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import defpackage.ap;
import defpackage.e8;
import defpackage.qf;
import defpackage.rw1;
import defpackage.sw1;
import defpackage.tw1;
import defpackage.uo;
import defpackage.uw1;
import defpackage.wg1;
import defpackage.ww1;
import java.util.ArrayList;
import java.util.List;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class g0 {
    public static final rw1 Companion = new rw1();
    public final ViewGroup a;
    public final ArrayList b;
    public final ArrayList c;
    public boolean d;
    public boolean e;
    public boolean f;

    public g0(ViewGroup viewGroup) {
        viewGroup.getClass();
        this.a = viewGroup;
        this.b = new ArrayList();
        this.c = new ArrayList();
    }

    public static final g0 i(ViewGroup viewGroup, FragmentManager fragmentManager) {
        Companion.getClass();
        viewGroup.getClass();
        fragmentManager.getClass();
        fragmentManager.G().getClass();
        int i = wg1.special_effects_controller_view_tag;
        Object tag = viewGroup.getTag(i);
        if (tag instanceof g0) {
            return (g0) tag;
        }
        h hVar = new h(viewGroup);
        viewGroup.setTag(i, hVar);
        return hVar;
    }

    public static boolean j(ArrayList arrayList) {
        boolean z;
        Object obj;
        int size = arrayList.size();
        int i = 0;
        loop0: while (true) {
            z = true;
            while (true) {
                if (i >= size) {
                    break loop0;
                }
                Object obj2 = arrayList.get(i);
                i++;
                f0 f0Var = (f0) obj2;
                if (!f0Var.k.isEmpty()) {
                    ArrayList arrayList2 = f0Var.k;
                    if (!arrayList2.isEmpty()) {
                        int size2 = arrayList2.size();
                        int i2 = 0;
                        do {
                            if (i2 >= size2) {
                                break;
                            }
                            obj = arrayList2.get(i2);
                            i2++;
                        } while (((sw1) obj).a());
                    } else {
                        break;
                    }
                }
                z = false;
            }
        }
        if (z) {
            ArrayList arrayList3 = new ArrayList();
            int size3 = arrayList.size();
            int i3 = 0;
            while (i3 < size3) {
                Object obj3 = arrayList.get(i3);
                i3++;
                ap.A(((f0) obj3).k, arrayList3);
            }
            if (!arrayList3.isEmpty()) {
                return true;
            }
        }
        return false;
    }

    public final void a(f0 f0Var) {
        f0Var.getClass();
        if (f0Var.i) {
            ww1 ww1Var = f0Var.a;
            View viewRequireView = f0Var.c.requireView();
            viewRequireView.getClass();
            ww1Var.b(viewRequireView, this.a);
            f0Var.i = false;
        }
    }

    public abstract void b(ArrayList arrayList, boolean z);

    public final void c(ArrayList arrayList) {
        ArrayList arrayList2 = new ArrayList();
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ap.A(((f0) obj).k, arrayList2);
        }
        List listX = uo.X(uo.a0(arrayList2));
        int size2 = listX.size();
        for (int i2 = 0; i2 < size2; i2++) {
            ((sw1) listX.get(i2)).c(this.a);
        }
        int size3 = arrayList.size();
        for (int i3 = 0; i3 < size3; i3++) {
            a((f0) arrayList.get(i3));
        }
        List listX2 = uo.X(arrayList);
        int size4 = listX2.size();
        for (int i4 = 0; i4 < size4; i4++) {
            f0 f0Var = (f0) listX2.get(i4);
            if (f0Var.k.isEmpty()) {
                f0Var.b();
            }
        }
    }

    public final void d(ww1 ww1Var, tw1 tw1Var, b0 b0Var) {
        synchronized (this.b) {
            try {
                f0 f0VarF = f(b0Var.c);
                if (f0VarF == null) {
                    Fragment fragment = b0Var.c;
                    f0VarF = (fragment.mTransitioning || fragment.mRemoving) ? g(fragment) : null;
                }
                if (f0VarF != null) {
                    f0VarF.d(ww1Var, tw1Var);
                    return;
                }
                final f0 f0Var = new f0(ww1Var, tw1Var, b0Var);
                this.b.add(f0Var);
                f0Var.d.add(new Runnable() { // from class: androidx.fragment.app.e0
                    @Override // java.lang.Runnable
                    public final void run() {
                        g0 g0Var = this.a;
                        ArrayList arrayList = g0Var.b;
                        f0 f0Var2 = f0Var;
                        if (arrayList.contains(f0Var2)) {
                            ww1 ww1Var2 = f0Var2.a;
                            View view = f0Var2.c.mView;
                            view.getClass();
                            ww1Var2.b(view, g0Var.a);
                        }
                    }
                });
                f0Var.d.add(new e8((Object) this, (Object) f0Var, (byte) 19));
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void e() {
        boolean z;
        if (this.f) {
            return;
        }
        if (!this.a.isAttachedToWindow()) {
            h();
            this.e = false;
            return;
        }
        synchronized (this.b) {
            try {
                ArrayList arrayList = new ArrayList(this.c);
                this.c.clear();
                int size = arrayList.size();
                int i = 0;
                while (true) {
                    z = true;
                    if (i >= size) {
                        break;
                    }
                    Object obj = arrayList.get(i);
                    i++;
                    f0 f0Var = (f0) obj;
                    if (this.b.isEmpty() || !f0Var.c.mTransitioning) {
                        z = false;
                    }
                    f0Var.g = z;
                }
                int size2 = arrayList.size();
                int i2 = 0;
                while (i2 < size2) {
                    Object obj2 = arrayList.get(i2);
                    i2++;
                    f0 f0Var2 = (f0) obj2;
                    if (this.d) {
                        if (FragmentManager.isLoggingEnabled(2)) {
                            Log.v(FragmentManager.TAG, "SpecialEffectsController: Completing non-seekable operation " + f0Var2);
                        }
                        f0Var2.b();
                    } else {
                        if (FragmentManager.isLoggingEnabled(2)) {
                            Log.v(FragmentManager.TAG, "SpecialEffectsController: Cancelling operation " + f0Var2);
                        }
                        f0Var2.a(this.a);
                    }
                    this.d = false;
                    if (!f0Var2.f) {
                        this.c.add(f0Var2);
                    }
                }
                if (!this.b.isEmpty()) {
                    m();
                    ArrayList arrayList2 = new ArrayList(this.b);
                    if (arrayList2.isEmpty()) {
                        return;
                    }
                    this.b.clear();
                    this.c.addAll(arrayList2);
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: Executing pending operations");
                    }
                    b(arrayList2, this.e);
                    boolean zJ = j(arrayList2);
                    int size3 = arrayList2.size();
                    int i3 = 0;
                    boolean z2 = true;
                    while (i3 < size3) {
                        Object obj3 = arrayList2.get(i3);
                        i3++;
                        if (!((f0) obj3).c.mTransitioning) {
                            z2 = false;
                        }
                    }
                    if (!z2 || zJ) {
                        z = false;
                    }
                    this.d = z;
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: Operation seekable = " + zJ + " \ntransition = " + z2);
                    }
                    if (!z2) {
                        l(arrayList2);
                        c(arrayList2);
                    } else if (zJ) {
                        l(arrayList2);
                        int size4 = arrayList2.size();
                        for (int i4 = 0; i4 < size4; i4++) {
                            a((f0) arrayList2.get(i4));
                        }
                    }
                    this.e = false;
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: Finished executing pending operations");
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final f0 f(Fragment fragment) {
        Object obj;
        ArrayList arrayList = this.b;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            obj = arrayList.get(i);
            i++;
            f0 f0Var = (f0) obj;
            if (f0Var.c.equals(fragment) && !f0Var.e) {
                return (f0) obj;
            }
        }
        obj = null;
        return (f0) obj;
    }

    public final f0 g(Fragment fragment) {
        Object obj;
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            obj = arrayList.get(i);
            i++;
            f0 f0Var = (f0) obj;
            if (f0Var.c.equals(fragment) && !f0Var.e) {
                return (f0) obj;
            }
        }
        obj = null;
        return (f0) obj;
    }

    public final void h() {
        String str;
        String str2;
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "SpecialEffectsController: Forcing all operations to complete");
        }
        boolean zIsAttachedToWindow = this.a.isAttachedToWindow();
        synchronized (this.b) {
            try {
                m();
                l(this.b);
                ArrayList arrayList = new ArrayList(this.c);
                int size = arrayList.size();
                int i = 0;
                int i2 = 0;
                while (i2 < size) {
                    Object obj = arrayList.get(i2);
                    i2++;
                    ((f0) obj).g = false;
                }
                int size2 = arrayList.size();
                int i3 = 0;
                while (i3 < size2) {
                    Object obj2 = arrayList.get(i3);
                    i3++;
                    f0 f0Var = (f0) obj2;
                    if (FragmentManager.isLoggingEnabled(2)) {
                        if (zIsAttachedToWindow) {
                            str2 = "";
                        } else {
                            str2 = "Container " + this.a + " is not attached to window. ";
                        }
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: " + str2 + "Cancelling running operation " + f0Var);
                    }
                    f0Var.a(this.a);
                }
                ArrayList arrayList2 = new ArrayList(this.b);
                int size3 = arrayList2.size();
                int i4 = 0;
                while (i4 < size3) {
                    Object obj3 = arrayList2.get(i4);
                    i4++;
                    ((f0) obj3).g = false;
                }
                int size4 = arrayList2.size();
                while (i < size4) {
                    Object obj4 = arrayList2.get(i);
                    i++;
                    f0 f0Var2 = (f0) obj4;
                    if (FragmentManager.isLoggingEnabled(2)) {
                        if (zIsAttachedToWindow) {
                            str = "";
                        } else {
                            str = "Container " + this.a + " is not attached to window. ";
                        }
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: " + str + "Cancelling pending operation " + f0Var2);
                    }
                    f0Var2.a(this.a);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void k() {
        Object objPrevious;
        synchronized (this.b) {
            try {
                m();
                ArrayList arrayList = this.b;
                ListIterator listIterator = arrayList.listIterator(arrayList.size());
                while (true) {
                    if (!listIterator.hasPrevious()) {
                        objPrevious = null;
                        break;
                    }
                    objPrevious = listIterator.previous();
                    f0 f0Var = (f0) objPrevious;
                    uw1 uw1Var = ww1.Companion;
                    View view = f0Var.c.mView;
                    view.getClass();
                    uw1Var.getClass();
                    ww1 ww1VarA = uw1.a(view);
                    ww1 ww1Var = f0Var.a;
                    ww1 ww1Var2 = ww1.VISIBLE;
                    if (ww1Var == ww1Var2 && ww1VarA != ww1Var2) {
                        break;
                    }
                }
                f0 f0Var2 = (f0) objPrevious;
                Fragment fragment = f0Var2 != null ? f0Var2.c : null;
                this.f = fragment != null ? fragment.isPostponed() : false;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void l(ArrayList arrayList) {
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            f0 f0Var = (f0) arrayList.get(i);
            b0 b0Var = f0Var.l;
            Fragment fragment = b0Var.c;
            if (!f0Var.h) {
                f0Var.h = true;
                tw1 tw1Var = f0Var.b;
                if (tw1Var == tw1.ADDING) {
                    View viewFindFocus = fragment.mView.findFocus();
                    if (viewFindFocus != null) {
                        fragment.setFocusedView(viewFindFocus);
                        if (FragmentManager.isLoggingEnabled(2)) {
                            Log.v(FragmentManager.TAG, "requestFocus: Saved focused view " + viewFindFocus + " for Fragment " + fragment);
                        }
                    }
                    View viewRequireView = f0Var.c.requireView();
                    viewRequireView.getClass();
                    if (viewRequireView.getParent() == null) {
                        if (FragmentManager.isLoggingEnabled(2)) {
                            Log.v(FragmentManager.TAG, "Adding fragment " + fragment + " view " + viewRequireView + " to container in onStart");
                        }
                        b0Var.b();
                        viewRequireView.setAlpha(qf.HUE_RED);
                    }
                    if (viewRequireView.getAlpha() == qf.HUE_RED && viewRequireView.getVisibility() == 0) {
                        if (FragmentManager.isLoggingEnabled(2)) {
                            Log.v(FragmentManager.TAG, "Making view " + viewRequireView + " INVISIBLE in onStart");
                        }
                        viewRequireView.setVisibility(4);
                    }
                    viewRequireView.setAlpha(fragment.getPostOnViewCreatedAlpha());
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "Setting view alpha to " + fragment.getPostOnViewCreatedAlpha() + " in onStart");
                    }
                } else if (tw1Var == tw1.REMOVING) {
                    View viewRequireView2 = fragment.requireView();
                    viewRequireView2.getClass();
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "Clearing focus " + viewRequireView2.findFocus() + " on view " + viewRequireView2 + " for Fragment " + fragment);
                    }
                    viewRequireView2.clearFocus();
                }
            }
        }
        ArrayList arrayList2 = new ArrayList();
        int size2 = arrayList.size();
        int i2 = 0;
        while (i2 < size2) {
            Object obj = arrayList.get(i2);
            i2++;
            ap.A(((f0) obj).k, arrayList2);
        }
        List listX = uo.X(uo.a0(arrayList2));
        int size3 = listX.size();
        for (int i3 = 0; i3 < size3; i3++) {
            sw1 sw1Var = (sw1) listX.get(i3);
            sw1Var.getClass();
            ViewGroup viewGroup = this.a;
            viewGroup.getClass();
            if (!sw1Var.a) {
                sw1Var.e(viewGroup);
            }
            sw1Var.a = true;
        }
    }

    public final void m() {
        ArrayList arrayList = this.b;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            f0 f0Var = (f0) obj;
            if (f0Var.b == tw1.ADDING) {
                View viewRequireView = f0Var.c.requireView();
                viewRequireView.getClass();
                uw1 uw1Var = ww1.Companion;
                int visibility = viewRequireView.getVisibility();
                uw1Var.getClass();
                f0Var.d(uw1.b(visibility), tw1.NONE);
            }
        }
    }
}
