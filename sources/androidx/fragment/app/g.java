package androidx.fragment.app;

import android.graphics.Rect;
import android.os.Build;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import androidx.activity.BackEventCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewGroupCompat;
import defpackage.ce0;
import defpackage.de0;
import defpackage.e8;
import defpackage.ib;
import defpackage.ij;
import defpackage.j91;
import defpackage.k2;
import defpackage.lu;
import defpackage.mx;
import defpackage.nx;
import defpackage.oj1;
import defpackage.ox;
import defpackage.px;
import defpackage.sw1;
import defpackage.uo;
import defpackage.wd0;
import defpackage.wo;
import defpackage.ww1;
import defpackage.z91;
import java.util.ArrayList;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends sw1 {
    public final ArrayList c;
    public final f0 d;
    public final f0 e;
    public final de0 f;
    public final Object g;
    public final ArrayList h;
    public final ArrayList i;
    public final ib j;
    public final ArrayList k;
    public final ArrayList l;
    public final ib m;
    public final ib n;
    public final boolean o;
    public final ij p = new ij();
    public Object q;
    public boolean r;

    public g(ArrayList arrayList, f0 f0Var, f0 f0Var2, de0 de0Var, Object obj, ArrayList arrayList2, ArrayList arrayList3, ib ibVar, ArrayList arrayList4, ArrayList arrayList5, ib ibVar2, ib ibVar3, boolean z) {
        this.c = arrayList;
        this.d = f0Var;
        this.e = f0Var2;
        this.f = de0Var;
        this.g = obj;
        this.h = arrayList2;
        this.i = arrayList3;
        this.j = ibVar;
        this.k = arrayList4;
        this.l = arrayList5;
        this.m = ibVar2;
        this.n = ibVar3;
        this.o = z;
    }

    public static void f(View view, ArrayList arrayList) {
        if (!(view instanceof ViewGroup)) {
            if (arrayList.contains(view)) {
                return;
            }
            arrayList.add(view);
            return;
        }
        ViewGroup viewGroup = (ViewGroup) view;
        if (ViewGroupCompat.isTransitionGroup(viewGroup)) {
            if (arrayList.contains(view)) {
                return;
            }
            arrayList.add(view);
            return;
        }
        int childCount = viewGroup.getChildCount();
        for (int i = 0; i < childCount; i++) {
            View childAt = viewGroup.getChildAt(i);
            if (childAt.getVisibility() == 0) {
                f(childAt, arrayList);
            }
        }
    }

    @Override // defpackage.sw1
    public final boolean a() {
        Object obj;
        Object obj2;
        de0 de0Var = this.f;
        if (de0Var.g()) {
            ArrayList arrayList = this.c;
            if (!arrayList.isEmpty()) {
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj3 = arrayList.get(i);
                    i++;
                    px pxVar = (px) obj3;
                    if (Build.VERSION.SDK_INT < 34 || (obj2 = pxVar.b) == null || !de0Var.h(obj2)) {
                    }
                }
                obj = this.g;
                return obj != null ? true : true;
            }
            obj = this.g;
            if (obj != null || de0Var.h(obj)) {
            }
        }
        return false;
    }

    @Override // defpackage.sw1
    public final void b(ViewGroup viewGroup) {
        viewGroup.getClass();
        this.p.a();
    }

    @Override // defpackage.sw1
    public final void c(ViewGroup viewGroup) {
        viewGroup.getClass();
        boolean zIsLaidOut = viewGroup.isLaidOut();
        int i = 0;
        ArrayList arrayList = this.c;
        int i2 = 2;
        if (!zIsLaidOut || this.r) {
            int size = arrayList.size();
            int i3 = 0;
            while (i3 < size) {
                Object obj = arrayList.get(i3);
                i3++;
                px pxVar = (px) obj;
                f0 f0Var = pxVar.a;
                if (FragmentManager.isLoggingEnabled(2)) {
                    if (this.r) {
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: TransitionSeekController was not created. Completing operation " + f0Var);
                    } else {
                        Log.v(FragmentManager.TAG, "SpecialEffectsController: Container " + viewGroup + " has not been laid out. Completing operation " + f0Var);
                    }
                }
                pxVar.a.c(this);
            }
            this.r = false;
            return;
        }
        Object obj2 = this.q;
        de0 de0Var = this.f;
        f0 f0Var2 = this.e;
        f0 f0Var3 = this.d;
        if (obj2 != null) {
            de0Var.a(obj2);
            if (FragmentManager.isLoggingEnabled(2)) {
                Log.v(FragmentManager.TAG, "Ending execution of operations from " + f0Var3 + " to " + f0Var2);
                return;
            }
            return;
        }
        z91 z91VarG = g(viewGroup, f0Var2, f0Var3);
        ArrayList arrayList2 = (ArrayList) z91VarG.a;
        Object obj3 = z91VarG.b;
        ArrayList arrayList3 = new ArrayList(wo.z(arrayList, 10));
        int size2 = arrayList.size();
        int i4 = 0;
        while (i4 < size2) {
            Object obj4 = arrayList.get(i4);
            i4++;
            arrayList3.add(((px) obj4).a);
        }
        int size3 = arrayList3.size();
        while (i < size3) {
            Object obj5 = arrayList3.get(i);
            i++;
            f0 f0Var4 = (f0) obj5;
            de0Var.j(f0Var4.c, obj3, this.p, new mx(f0Var4, this, (byte) 1));
            i2 = i2;
        }
        i(arrayList2, viewGroup, new nx(this, viewGroup, obj3));
        if (FragmentManager.isLoggingEnabled(i2)) {
            Log.v(FragmentManager.TAG, "Completed executing operations from " + f0Var3 + " to " + f0Var2);
        }
    }

    @Override // defpackage.sw1
    public final void d(BackEventCompat backEventCompat, ViewGroup viewGroup) {
        viewGroup.getClass();
        Object obj = this.q;
        if (obj != null) {
            this.f.i(obj, backEventCompat.getProgress());
        }
    }

    @Override // defpackage.sw1
    public final void e(ViewGroup viewGroup) {
        Object obj;
        viewGroup.getClass();
        boolean zIsLaidOut = viewGroup.isLaidOut();
        int i = 0;
        ArrayList arrayList = this.c;
        if (!zIsLaidOut) {
            int size = arrayList.size();
            while (i < size) {
                Object obj2 = arrayList.get(i);
                i++;
                f0 f0Var = ((px) obj2).a;
                if (FragmentManager.isLoggingEnabled(2)) {
                    Log.v(FragmentManager.TAG, "SpecialEffectsController: Container " + viewGroup + " has not been laid out. Skipping onStart for operation " + f0Var);
                }
            }
            return;
        }
        boolean zH = h();
        f0 f0Var2 = this.e;
        f0 f0Var3 = this.d;
        if (zH && (obj = this.g) != null && !a()) {
            Log.i(FragmentManager.TAG, "Ignoring shared elements transition " + obj + " between " + f0Var3 + " and " + f0Var2 + " as neither fragment has set a Transition. In order to run a SharedElementTransition, you must also set either an enter or exit transition on a fragment involved in the transaction. The sharedElementTransition will run after the back gesture has been committed.");
        }
        if (a() && h()) {
            oj1 oj1Var = new oj1();
            z91 z91VarG = g(viewGroup, f0Var2, f0Var3);
            ArrayList arrayList2 = (ArrayList) z91VarG.a;
            Object obj3 = z91VarG.b;
            ArrayList arrayList3 = new ArrayList(wo.z(arrayList, 10));
            int size2 = arrayList.size();
            int i2 = 0;
            while (i2 < size2) {
                Object obj4 = arrayList.get(i2);
                i2++;
                arrayList3.add(((px) obj4).a);
            }
            int size3 = arrayList3.size();
            int i3 = 0;
            while (i3 < size3) {
                Object obj5 = arrayList3.get(i3);
                i3++;
                f0 f0Var4 = (f0) obj5;
                k2 k2Var = new k2(oj1Var, (byte) 9);
                Fragment fragment = f0Var4.c;
                this.f.k(obj3, this.p, k2Var, new mx(f0Var4, this, (byte) 0));
            }
            i(arrayList2, viewGroup, new ox(this, viewGroup, obj3, oj1Var));
        }
    }

    /* JADX WARN: Code duplicated, block: B:21:0x00b4  */
    public final z91 g(ViewGroup viewGroup, f0 f0Var, f0 f0Var2) {
        ArrayList arrayList;
        ArrayList arrayList2;
        Object obj;
        de0 de0Var;
        ArrayList arrayList3;
        View view;
        View view2;
        f0Var = f0Var;
        f0Var2 = f0Var2;
        View view3 = new View(viewGroup.getContext());
        Rect rect = new Rect();
        ArrayList arrayList4 = this.c;
        int size = arrayList4.size();
        View view4 = null;
        boolean z = false;
        int i = 0;
        while (true) {
            arrayList = this.i;
            arrayList2 = this.h;
            obj = this.g;
            de0Var = this.f;
            if (i >= size) {
                break;
            }
            Object obj2 = arrayList4.get(i);
            int i2 = i + 1;
            if (((px) obj2).d == null || f0Var2 == null || f0Var == null || this.j.isEmpty() || obj == null) {
                z = z;
                view4 = view4;
            } else {
                Fragment fragment = f0Var.c;
                Fragment fragment2 = f0Var2.c;
                boolean z2 = z;
                boolean z3 = this.o;
                ib ibVar = this.m;
                View view5 = view4;
                wd0.a(fragment, fragment2, z3, ibVar, true);
                j91.a(viewGroup, new lu(f0Var, f0Var2, this, (byte) 2));
                arrayList2.addAll(ibVar.values());
                ArrayList arrayList5 = this.l;
                if (arrayList5.isEmpty()) {
                    view2 = view5;
                } else {
                    Object obj3 = arrayList5.get(0);
                    obj3.getClass();
                    view2 = (View) ibVar.get((String) obj3);
                    de0Var.setEpicenter(obj, view2);
                }
                ib ibVar2 = this.n;
                arrayList.addAll(ibVar2.values());
                ArrayList arrayList6 = this.k;
                if (arrayList6.isEmpty()) {
                    z = z2;
                } else {
                    Object obj4 = arrayList6.get(0);
                    obj4.getClass();
                    View view6 = (View) ibVar2.get((String) obj4);
                    if (view6 != null) {
                        j91.a(viewGroup, new e8(de0Var, view6, rect));
                        z = true;
                    } else {
                        z = z2;
                    }
                }
                de0Var.setSharedElementTargets(obj, view3, arrayList2);
                Object obj5 = this.g;
                de0Var.scheduleRemoveTargets(obj5, null, null, null, null, obj5, arrayList);
                view4 = view2;
            }
            size = size;
            i = i2;
        }
        View view7 = view4;
        boolean z4 = z;
        ArrayList arrayList7 = new ArrayList();
        int size2 = arrayList4.size();
        Object objMergeTransitionsTogether = null;
        Object objMergeTransitionsTogether2 = null;
        int i3 = 0;
        while (i3 < size2) {
            Object obj6 = arrayList4.get(i3);
            i3++;
            px pxVar = (px) obj6;
            arrayList4 = arrayList4;
            f0 f0Var3 = pxVar.a;
            size2 = size2;
            Object objCloneTransition = de0Var.cloneTransition(pxVar.b);
            if (objCloneTransition != null) {
                ArrayList arrayList8 = new ArrayList();
                ArrayList arrayList9 = arrayList2;
                Fragment fragment3 = f0Var3.c;
                Object obj7 = obj;
                View view8 = fragment3.mView;
                view8.getClass();
                f(view8, arrayList8);
                if (obj7 != null && (f0Var3 == f0Var2 || f0Var3 == f0Var)) {
                    if (f0Var3 == f0Var2) {
                        arrayList8.removeAll(uo.a0(arrayList9));
                    } else {
                        arrayList8.removeAll(uo.a0(arrayList));
                    }
                }
                if (arrayList8.isEmpty()) {
                    de0Var.addTarget(objCloneTransition, view3);
                    arrayList3 = arrayList8;
                } else {
                    de0Var.addTargets(objCloneTransition, arrayList8);
                    de0Var.scheduleRemoveTargets(objCloneTransition, objCloneTransition, arrayList8, null, null, null, null);
                    arrayList3 = arrayList8;
                    if (f0Var3.a == ww1.GONE) {
                        f0Var3.i = false;
                        ArrayList arrayList10 = new ArrayList(arrayList3);
                        arrayList10.remove(fragment3.mView);
                        de0Var.scheduleHideFragmentView(objCloneTransition, fragment3.mView, arrayList10);
                        j91.a(viewGroup, new k2(arrayList3, (byte) 10));
                    }
                }
                if (f0Var3.a == ww1.VISIBLE) {
                    arrayList7.addAll(arrayList3);
                    if (z4) {
                        de0Var.setEpicenter(objCloneTransition, rect);
                    }
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "Entering Transition: " + objCloneTransition);
                        Log.v(FragmentManager.TAG, ">>>>> EnteringViews <<<<<");
                        int i4 = 0;
                        for (int size3 = arrayList3.size(); i4 < size3; size3 = size3) {
                            Object obj8 = arrayList3.get(i4);
                            i4++;
                            obj8.getClass();
                            Log.v(FragmentManager.TAG, "View: " + ((View) obj8));
                        }
                    }
                    view = view7;
                } else {
                    View view9 = view7;
                    de0Var.setEpicenter(objCloneTransition, view9);
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "Exiting Transition: " + objCloneTransition);
                        Log.v(FragmentManager.TAG, ">>>>> ExitingViews <<<<<");
                        int size4 = arrayList3.size();
                        int i5 = 0;
                        while (i5 < size4) {
                            Object obj9 = arrayList3.get(i5);
                            i5++;
                            obj9.getClass();
                            Log.v(FragmentManager.TAG, "View: " + ((View) obj9));
                            view9 = view9;
                        }
                    }
                    view = view9;
                }
                if (pxVar.c) {
                    objMergeTransitionsTogether = de0Var.mergeTransitionsTogether(objMergeTransitionsTogether, objCloneTransition, null);
                } else {
                    objMergeTransitionsTogether2 = de0Var.mergeTransitionsTogether(objMergeTransitionsTogether2, objCloneTransition, null);
                }
                view7 = view;
                i3 = i3;
                arrayList2 = arrayList9;
                obj = obj7;
            }
        }
        Object objMergeTransitionsInSequence = de0Var.mergeTransitionsInSequence(objMergeTransitionsTogether, objMergeTransitionsTogether2, obj);
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Final merged transition: " + objMergeTransitionsInSequence + " for container " + viewGroup);
        }
        return new z91(arrayList7, objMergeTransitionsInSequence);
    }

    public final boolean h() {
        ArrayList arrayList = this.c;
        if (arrayList.isEmpty()) {
            return true;
        }
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            if (!((px) obj).a.c.mTransitioning) {
                return false;
            }
        }
        return true;
    }

    public final void i(ArrayList arrayList, ViewGroup viewGroup, Function0 function0) {
        wd0.c(arrayList, 4);
        ArrayList arrayList2 = new ArrayList();
        ArrayList arrayList3 = this.i;
        int size = arrayList3.size();
        for (int i = 0; i < size; i++) {
            View view = (View) arrayList3.get(i);
            arrayList2.add(ViewCompat.getTransitionName(view));
            ViewCompat.setTransitionName(view, null);
        }
        boolean zIsLoggingEnabled = FragmentManager.isLoggingEnabled(2);
        ArrayList arrayList4 = this.h;
        if (zIsLoggingEnabled) {
            Log.v(FragmentManager.TAG, ">>>>> Beginning transition <<<<<");
            Log.v(FragmentManager.TAG, ">>>>> SharedElementFirstOutViews <<<<<");
            int size2 = arrayList4.size();
            int i2 = 0;
            while (i2 < size2) {
                Object obj = arrayList4.get(i2);
                i2++;
                obj.getClass();
                View view2 = (View) obj;
                Log.v(FragmentManager.TAG, "View: " + view2 + " Name: " + ViewCompat.getTransitionName(view2));
            }
            Log.v(FragmentManager.TAG, ">>>>> SharedElementLastInViews <<<<<");
            int size3 = arrayList3.size();
            int i3 = 0;
            while (i3 < size3) {
                Object obj2 = arrayList3.get(i3);
                i3++;
                obj2.getClass();
                View view3 = (View) obj2;
                Log.v(FragmentManager.TAG, "View: " + view3 + " Name: " + ViewCompat.getTransitionName(view3));
            }
        }
        function0.invoke();
        int size4 = arrayList3.size();
        ArrayList arrayList5 = new ArrayList();
        for (int i4 = 0; i4 < size4; i4++) {
            View view4 = (View) arrayList4.get(i4);
            String transitionName = ViewCompat.getTransitionName(view4);
            arrayList5.add(transitionName);
            if (transitionName != null) {
                ViewCompat.setTransitionName(view4, null);
                String str = (String) this.j.get(transitionName);
                for (int i5 = 0; i5 < size4; i5++) {
                    if (str.equals(arrayList2.get(i5))) {
                        ViewCompat.setTransitionName((View) arrayList3.get(i5), transitionName);
                        break;
                    }
                }
            }
        }
        j91.a(viewGroup, new ce0(size4, arrayList3, arrayList2, arrayList4, arrayList5));
        wd0.c(arrayList, 0);
        this.f.swapSharedElementTargets(this.g, arrayList4, arrayList3);
    }
}
