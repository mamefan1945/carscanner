package androidx.fragment.app.strictmode;

import android.os.Handler;
import android.os.Looper;
import android.util.Log;
import android.view.ViewGroup;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import defpackage.b2;
import defpackage.b50;
import defpackage.e8;
import defpackage.ht1;
import defpackage.im0;
import defpackage.it1;
import defpackage.jt1;
import defpackage.kd0;
import defpackage.li2;
import defpackage.mi2;
import defpackage.td0;
import defpackage.ud0;
import defpackage.uo;
import defpackage.vf0;
import defpackage.x40;
import defpackage.xf0;
import defpackage.yf0;
import defpackage.z40;
import java.util.LinkedHashMap;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FragmentStrictMode {
    public static final FragmentStrictMode INSTANCE = new FragmentStrictMode();
    public static Policy a = Policy.LAX;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Policy {
        public static final a Companion = new a();
        public static final Policy LAX;
        public final Set a;
        public final LinkedHashMap b;

        static {
            b50 b50Var = b50.INSTANCE;
            z40 z40Var = z40.INSTANCE;
            z40Var.getClass();
            LAX = new Policy(b50Var, z40Var);
        }

        public Policy(b50 b50Var, z40 z40Var) {
            b50Var.getClass();
            this.a = b50Var;
            LinkedHashMap linkedHashMap = new LinkedHashMap();
            b50.INSTANCE.getClass();
            x40.INSTANCE.getClass();
            this.b = linkedHashMap;
        }
    }

    private FragmentStrictMode() {
    }

    public static Policy a(Fragment fragment) {
        while (fragment != null) {
            if (fragment.isAdded()) {
                FragmentManager parentFragmentManager = fragment.getParentFragmentManager();
                parentFragmentManager.getClass();
                if (parentFragmentManager.getStrictModePolicy() != null) {
                    Policy strictModePolicy = parentFragmentManager.getStrictModePolicy();
                    strictModePolicy.getClass();
                    return strictModePolicy;
                }
            }
            fragment = fragment.getParentFragment();
        }
        return a;
    }

    public static void b(Policy policy, Violation violation) {
        Fragment fragment = violation.getFragment();
        String name = fragment.getClass().getName();
        Set set = policy.a;
        if (set.contains(td0.PENALTY_LOG)) {
            Log.d("FragmentStrictMode", "Policy violation in ".concat(name), violation);
        }
        if (set.contains(td0.PENALTY_DEATH)) {
            e8 e8Var = new e8((Object) name, (Object) violation, (byte) 12);
            if (!fragment.isAdded()) {
                e8Var.run();
                throw null;
            }
            Handler handler = fragment.getParentFragmentManager().getHost().getHandler();
            if (im0.c(handler.getLooper(), Looper.myLooper())) {
                e8Var.run();
                throw null;
            }
            handler.post(e8Var);
        }
    }

    public static void c(Violation violation) {
        if (FragmentManager.isLoggingEnabled(3)) {
            Log.d(FragmentManager.TAG, "StrictMode violation in ".concat(violation.getFragment().getClass().getName()), violation);
        }
    }

    public static boolean d(Policy policy, Class cls, Class cls2) {
        Set set = (Set) policy.b.get(cls.getName());
        if (set == null) {
            return true;
        }
        if (im0.c(cls2.getSuperclass(), Violation.class) || !uo.E(set, cls2.getSuperclass())) {
            return !set.contains(cls2);
        }
        return false;
    }

    public static final void onFragmentReuse(Fragment fragment, String str) {
        fragment.getClass();
        str.getClass();
        kd0 kd0Var = new kd0(fragment, "Attempting to reuse fragment " + fragment + " with previous ID " + str);
        INSTANCE.getClass();
        c(kd0Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_FRAGMENT_REUSE) && d(policyA, fragment.getClass(), kd0.class)) {
            b(policyA, kd0Var);
        }
    }

    public static final void onFragmentTagUsage(Fragment fragment, ViewGroup viewGroup) {
        fragment.getClass();
        ud0 ud0Var = new ud0(fragment, "Attempting to use <fragment> tag to add fragment " + fragment + " to container " + viewGroup);
        INSTANCE.getClass();
        c(ud0Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_FRAGMENT_TAG_USAGE) && d(policyA, fragment.getClass(), ud0.class)) {
            b(policyA, ud0Var);
        }
    }

    public static final void onGetRetainInstanceUsage(Fragment fragment) {
        fragment.getClass();
        vf0 vf0Var = new vf0(fragment, "Attempting to get retain instance for fragment " + fragment);
        INSTANCE.getClass();
        c(vf0Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_RETAIN_INSTANCE_USAGE) && d(policyA, fragment.getClass(), vf0.class)) {
            b(policyA, vf0Var);
        }
    }

    public static final void onGetTargetFragmentRequestCodeUsage(Fragment fragment) {
        fragment.getClass();
        xf0 xf0Var = new xf0(fragment, "Attempting to get target request code from fragment " + fragment);
        INSTANCE.getClass();
        c(xf0Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_TARGET_FRAGMENT_USAGE) && d(policyA, fragment.getClass(), xf0.class)) {
            b(policyA, xf0Var);
        }
    }

    public static final void onGetTargetFragmentUsage(Fragment fragment) {
        fragment.getClass();
        yf0 yf0Var = new yf0(fragment, "Attempting to get target fragment from fragment " + fragment);
        INSTANCE.getClass();
        c(yf0Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_TARGET_FRAGMENT_USAGE) && d(policyA, fragment.getClass(), yf0.class)) {
            b(policyA, yf0Var);
        }
    }

    public static final void onSetRetainInstanceUsage(Fragment fragment) {
        fragment.getClass();
        ht1 ht1Var = new ht1(fragment, "Attempting to set retain instance for fragment " + fragment);
        INSTANCE.getClass();
        c(ht1Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_RETAIN_INSTANCE_USAGE) && d(policyA, fragment.getClass(), ht1.class)) {
            b(policyA, ht1Var);
        }
    }

    public static final void onSetTargetFragmentUsage(Fragment fragment, Fragment fragment2, int i) {
        fragment.getClass();
        fragment2.getClass();
        it1 it1Var = new it1(fragment, "Attempting to set target fragment " + fragment2 + " with request code " + i + " for fragment " + fragment);
        INSTANCE.getClass();
        c(it1Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_TARGET_FRAGMENT_USAGE) && d(policyA, fragment.getClass(), it1.class)) {
            b(policyA, it1Var);
        }
    }

    public static final void onSetUserVisibleHint(Fragment fragment, boolean z) {
        fragment.getClass();
        jt1 jt1Var = new jt1(fragment, "Attempting to set user visible hint to " + z + " for fragment " + fragment);
        INSTANCE.getClass();
        c(jt1Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_SET_USER_VISIBLE_HINT) && d(policyA, fragment.getClass(), jt1.class)) {
            b(policyA, jt1Var);
        }
    }

    public static final void onWrongFragmentContainer(Fragment fragment, ViewGroup viewGroup) {
        fragment.getClass();
        viewGroup.getClass();
        li2 li2Var = new li2(fragment, "Attempting to add fragment " + fragment + " to container " + viewGroup + " which is not a FragmentContainerView");
        INSTANCE.getClass();
        c(li2Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_WRONG_FRAGMENT_CONTAINER) && d(policyA, fragment.getClass(), li2.class)) {
            b(policyA, li2Var);
        }
    }

    public static final void onWrongNestedHierarchy(Fragment fragment, Fragment fragment2, int i) {
        fragment.getClass();
        fragment2.getClass();
        StringBuilder sb = new StringBuilder("Attempting to nest fragment ");
        sb.append(fragment);
        sb.append(" within the view of parent fragment ");
        sb.append(fragment2);
        sb.append(" via container with ID ");
        mi2 mi2Var = new mi2(fragment, b2.r(sb, " without using parent's childFragmentManager", i));
        INSTANCE.getClass();
        c(mi2Var);
        Policy policyA = a(fragment);
        if (policyA.a.contains(td0.DETECT_WRONG_NESTED_HIERARCHY) && d(policyA, fragment.getClass(), mi2.class)) {
            b(policyA, mi2Var);
        }
    }

    public final Policy getDefaultPolicy() {
        return a;
    }

    public final void onPolicyViolation(Violation violation) {
        violation.getClass();
        c(violation);
        Fragment fragment = violation.getFragment();
        Policy policyA = a(fragment);
        if (d(policyA, fragment.getClass(), violation.getClass())) {
            b(policyA, violation);
        }
    }

    public final void setDefaultPolicy(Policy policy) {
        policy.getClass();
        a = policy;
    }
}
