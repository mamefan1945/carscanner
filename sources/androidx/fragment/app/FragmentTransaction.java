package androidx.fragment.app;

import android.os.Bundle;
import android.view.View;
import android.view.ViewGroup;
import androidx.core.view.ViewCompat;
import androidx.fragment.app.strictmode.FragmentStrictMode;
import androidx.lifecycle.Lifecycle;
import defpackage.b2;
import defpackage.jj1;
import defpackage.my1;
import defpackage.p5;
import defpackage.vd0;
import defpackage.wd0;
import java.lang.reflect.Modifier;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class FragmentTransaction {
    public static final int TRANSIT_ENTER_MASK = 4096;
    public static final int TRANSIT_EXIT_MASK = 8192;
    public static final int TRANSIT_FRAGMENT_CLOSE = 8194;
    public static final int TRANSIT_FRAGMENT_FADE = 4099;
    public static final int TRANSIT_FRAGMENT_MATCH_ACTIVITY_CLOSE = 8197;
    public static final int TRANSIT_FRAGMENT_MATCH_ACTIVITY_OPEN = 4100;
    public static final int TRANSIT_FRAGMENT_OPEN = 4097;
    public static final int TRANSIT_NONE = 0;
    public static final int TRANSIT_UNSET = -1;
    public final FragmentFactory a;
    public final ClassLoader b;
    public final ArrayList c;
    public int d;
    public int e;
    public int f;
    public int g;
    public int h;
    public boolean i;
    public boolean j;
    public String k;
    public int l;
    public CharSequence m;
    public int n;
    public CharSequence o;
    public ArrayList p;
    public ArrayList q;
    public boolean r;
    public ArrayList s;

    public FragmentTransaction(FragmentFactory fragmentFactory, ClassLoader classLoader, FragmentTransaction fragmentTransaction) {
        this(fragmentFactory, classLoader);
        ArrayList arrayList = fragmentTransaction.c;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            vd0 vd0Var = (vd0) obj;
            ArrayList arrayList2 = this.c;
            vd0 vd0Var2 = new vd0();
            vd0Var2.a = vd0Var.a;
            vd0Var2.b = vd0Var.b;
            vd0Var2.c = vd0Var.c;
            vd0Var2.d = vd0Var.d;
            vd0Var2.e = vd0Var.e;
            vd0Var2.f = vd0Var.f;
            vd0Var2.g = vd0Var.g;
            vd0Var2.h = vd0Var.h;
            vd0Var2.i = vd0Var.i;
            arrayList2.add(vd0Var2);
        }
        this.d = fragmentTransaction.d;
        this.e = fragmentTransaction.e;
        this.f = fragmentTransaction.f;
        this.g = fragmentTransaction.g;
        this.h = fragmentTransaction.h;
        this.i = fragmentTransaction.i;
        this.j = fragmentTransaction.j;
        this.k = fragmentTransaction.k;
        this.n = fragmentTransaction.n;
        this.o = fragmentTransaction.o;
        this.l = fragmentTransaction.l;
        this.m = fragmentTransaction.m;
        if (fragmentTransaction.p != null) {
            ArrayList arrayList3 = new ArrayList();
            this.p = arrayList3;
            arrayList3.addAll(fragmentTransaction.p);
        }
        if (fragmentTransaction.q != null) {
            ArrayList arrayList4 = new ArrayList();
            this.q = arrayList4;
            arrayList4.addAll(fragmentTransaction.q);
        }
        this.r = fragmentTransaction.r;
    }

    public final FragmentTransaction add(ViewGroup viewGroup, Fragment fragment, String str) {
        fragment.mContainer = viewGroup;
        fragment.mInDynamicContainer = true;
        return add(viewGroup.getId(), fragment, str);
    }

    public FragmentTransaction addSharedElement(View view, String str) {
        if (wd0.PLATFORM_IMPL == null && wd0.SUPPORT_IMPL == null) {
            return this;
        }
        String transitionName = ViewCompat.getTransitionName(view);
        if (transitionName == null) {
            jj1.h("Unique transitionNames are required for all sharedElements");
            return null;
        }
        if (this.p == null) {
            this.p = new ArrayList();
            this.q = new ArrayList();
        } else {
            if (this.q.contains(str)) {
                jj1.h(b2.q("A shared element with the target name '", str, "' has already been added to the transaction."));
                return null;
            }
            if (this.p.contains(transitionName)) {
                jj1.h(b2.q("A shared element with the source name '", transitionName, "' has already been added to the transaction."));
                return null;
            }
        }
        this.p.add(transitionName);
        this.q.add(str);
        return this;
    }

    public FragmentTransaction addToBackStack(String str) {
        if (!this.j) {
            my1.k("This FragmentTransaction is not allowed to be added to the back stack.");
            return null;
        }
        this.i = true;
        this.k = str;
        return this;
    }

    public FragmentTransaction attach(Fragment fragment) {
        b(new vd0(7, fragment));
        return this;
    }

    public final void b(vd0 vd0Var) {
        this.c.add(vd0Var);
        vd0Var.d = this.d;
        vd0Var.e = this.e;
        vd0Var.f = this.f;
        vd0Var.g = this.g;
    }

    public final Fragment c(Class cls, Bundle bundle) {
        FragmentFactory fragmentFactory = this.a;
        if (fragmentFactory == null) {
            my1.k("Creating a Fragment requires that this FragmentTransaction was built with FragmentManager.beginTransaction()");
            return null;
        }
        ClassLoader classLoader = this.b;
        if (classLoader == null) {
            my1.k("The FragmentManager must be attached to itshost to create a Fragment");
            return null;
        }
        Fragment fragmentInstantiate = fragmentFactory.instantiate(classLoader, cls.getName());
        if (bundle != null) {
            fragmentInstantiate.setArguments(bundle);
        }
        return fragmentInstantiate;
    }

    public abstract int commit();

    public abstract int commitAllowingStateLoss();

    public abstract void commitNow();

    public abstract void commitNowAllowingStateLoss();

    public void d(int i, Fragment fragment, String str, int i2) {
        String str2 = fragment.mPreviousWho;
        if (str2 != null) {
            FragmentStrictMode.onFragmentReuse(fragment, str2);
        }
        Class<?> cls = fragment.getClass();
        int modifiers = cls.getModifiers();
        if (cls.isAnonymousClass() || !Modifier.isPublic(modifiers) || (cls.isMemberClass() && !Modifier.isStatic(modifiers))) {
            throw new IllegalStateException("Fragment " + cls.getCanonicalName() + " must be a public static class to be  properly recreated from instance state.");
        }
        if (str != null) {
            String str3 = fragment.mTag;
            if (str3 != null && !str.equals(str3)) {
                StringBuilder sb = new StringBuilder("Can't change tag of fragment ");
                sb.append(fragment);
                String str4 = fragment.mTag;
                sb.append(": was ");
                sb.append(str4);
                sb.append(" now ");
                sb.append(str);
                throw new IllegalStateException(sb.toString());
            }
            fragment.mTag = str;
        }
        if (i != 0) {
            if (i == -1) {
                p5.l("Can't add fragment ", fragment, " with tag ", str, " to container view with no id");
                return;
            }
            int i3 = fragment.mFragmentId;
            if (i3 != 0 && i3 != i) {
                StringBuilder sb2 = new StringBuilder("Can't change container ID of fragment ");
                sb2.append(fragment);
                int i4 = fragment.mFragmentId;
                sb2.append(": was ");
                sb2.append(i4);
                sb2.append(" now ");
                sb2.append(i);
                throw new IllegalStateException(sb2.toString());
            }
            fragment.mFragmentId = i;
            fragment.mContainerId = i;
        }
        b(new vd0(i2, fragment));
    }

    public FragmentTransaction detach(Fragment fragment) {
        b(new vd0(6, fragment));
        return this;
    }

    public FragmentTransaction disallowAddToBackStack() {
        if (this.i) {
            my1.k("This transaction is already being added to the back stack");
            return null;
        }
        this.j = false;
        return this;
    }

    public FragmentTransaction hide(Fragment fragment) {
        b(new vd0(4, fragment));
        return this;
    }

    public boolean isAddToBackStackAllowed() {
        return this.j;
    }

    public boolean isEmpty() {
        return this.c.isEmpty();
    }

    public FragmentTransaction remove(Fragment fragment) {
        b(new vd0(3, fragment));
        return this;
    }

    public FragmentTransaction replace(int i, Fragment fragment, String str) {
        if (i != 0) {
            d(i, fragment, str, 2);
            return this;
        }
        jj1.h("Must use non-zero containerViewId");
        return null;
    }

    public FragmentTransaction runOnCommit(Runnable runnable) {
        disallowAddToBackStack();
        ArrayList arrayList = this.s;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.s = arrayList;
        }
        arrayList.add(runnable);
        return this;
    }

    @Deprecated
    public FragmentTransaction setAllowOptimization(boolean z) {
        return setReorderingAllowed(z);
    }

    @Deprecated
    public FragmentTransaction setBreadCrumbShortTitle(int i) {
        this.n = i;
        this.o = null;
        return this;
    }

    @Deprecated
    public FragmentTransaction setBreadCrumbTitle(int i) {
        this.l = i;
        this.m = null;
        return this;
    }

    public FragmentTransaction setCustomAnimations(int i, int i2, int i3, int i4) {
        this.d = i;
        this.e = i2;
        this.f = i3;
        this.g = i4;
        return this;
    }

    public FragmentTransaction setMaxLifecycle(Fragment fragment, Lifecycle.State state) {
        vd0 vd0Var = new vd0();
        vd0Var.a = 10;
        vd0Var.b = fragment;
        vd0Var.c = false;
        vd0Var.h = fragment.mMaxState;
        vd0Var.i = state;
        b(vd0Var);
        return this;
    }

    public FragmentTransaction setPrimaryNavigationFragment(Fragment fragment) {
        b(new vd0(8, fragment));
        return this;
    }

    public FragmentTransaction setReorderingAllowed(boolean z) {
        this.r = z;
        return this;
    }

    public FragmentTransaction setTransition(int i) {
        this.h = i;
        return this;
    }

    public FragmentTransaction show(Fragment fragment) {
        b(new vd0(5, fragment));
        return this;
    }

    @Deprecated
    public FragmentTransaction setBreadCrumbShortTitle(CharSequence charSequence) {
        this.n = 0;
        this.o = charSequence;
        return this;
    }

    @Deprecated
    public FragmentTransaction setBreadCrumbTitle(CharSequence charSequence) {
        this.l = 0;
        this.m = charSequence;
        return this;
    }

    public FragmentTransaction setCustomAnimations(int i, int i2) {
        return setCustomAnimations(i, i2, 0, 0);
    }

    public FragmentTransaction add(Fragment fragment, String str) {
        d(0, fragment, str, 1);
        return this;
    }

    public FragmentTransaction replace(int i, Fragment fragment) {
        return replace(i, fragment, (String) null);
    }

    public final FragmentTransaction add(int i, Class<? extends Fragment> cls, Bundle bundle) {
        return add(i, c(cls, bundle));
    }

    public final FragmentTransaction replace(int i, Class<? extends Fragment> cls, Bundle bundle, String str) {
        return replace(i, c(cls, bundle), str);
    }

    public FragmentTransaction add(int i, Fragment fragment) {
        d(i, fragment, null, 1);
        return this;
    }

    public final FragmentTransaction replace(int i, Class<? extends Fragment> cls, Bundle bundle) {
        return replace(i, cls, bundle, null);
    }

    public final FragmentTransaction add(int i, Class<? extends Fragment> cls, Bundle bundle, String str) {
        return add(i, c(cls, bundle), str);
    }

    public FragmentTransaction add(int i, Fragment fragment, String str) {
        d(i, fragment, str, 1);
        return this;
    }

    public final FragmentTransaction add(Class<? extends Fragment> cls, Bundle bundle, String str) {
        return add(c(cls, bundle), str);
    }

    @Deprecated
    public FragmentTransaction setTransitionStyle(int i) {
        return this;
    }

    public FragmentTransaction(FragmentFactory fragmentFactory, ClassLoader classLoader) {
        this.c = new ArrayList();
        this.j = true;
        this.r = false;
        this.a = fragmentFactory;
        this.b = classLoader;
    }

    @Deprecated
    public FragmentTransaction() {
        this.c = new ArrayList();
        this.j = true;
        this.r = false;
        this.a = null;
        this.b = null;
    }
}
