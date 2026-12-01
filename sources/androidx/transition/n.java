package androidx.transition;

import android.animation.Animator;
import android.os.Build;
import android.util.SparseArray;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import android.view.WindowId;
import defpackage.ib;
import defpackage.t42;
import defpackage.tu0;
import defpackage.vn;
import defpackage.x42;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n implements ViewTreeObserver.OnPreDrawListener, View.OnAttachStateChangeListener {
    public Transition a;
    public ViewGroup b;

    /* JADX WARN: Code duplicated, block: B:100:0x0220  */
    /* JADX WARN: Code duplicated, block: B:101:0x022c  */
    /* JADX WARN: Code duplicated, block: B:105:0x0243  */
    /* JADX WARN: Code duplicated, block: B:137:0x02c5  */
    /* JADX WARN: Code duplicated, block: B:139:0x02d5  */
    /* JADX WARN: Code duplicated, block: B:143:0x02f5  */
    /* JADX WARN: Code duplicated, block: B:145:0x02fb  */
    /* JADX WARN: Code duplicated, block: B:147:0x0301  */
    /* JADX WARN: Code duplicated, block: B:149:0x0310  */
    /* JADX WARN: Code duplicated, block: B:14:0x004e  */
    /* JADX WARN: Code duplicated, block: B:152:0x0322  */
    /* JADX WARN: Code duplicated, block: B:154:0x0329  */
    /* JADX WARN: Code duplicated, block: B:156:0x032c  */
    /* JADX WARN: Code duplicated, block: B:158:0x0334 A[ORIG_RETURN, RETURN] */
    /* JADX WARN: Code duplicated, block: B:161:0x01ea A[EDGE_INSN: B:161:0x01ea->B:88:0x01ea BREAK  A[LOOP:1: B:18:0x0086->B:87:0x01e3], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:16:0x0055 A[LOOP:0: B:15:0x0053->B:16:0x0055, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:193:0x020a A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:20:0x008c  */
    /* JADX WARN: Code duplicated, block: B:210:0x02dd A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:212:? A[RETURN, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:22:0x0090 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:23:0x0092  */
    /* JADX WARN: Code duplicated, block: B:25:0x0095  */
    /* JADX WARN: Code duplicated, block: B:28:0x009d  */
    /* JADX WARN: Code duplicated, block: B:30:0x00ac  */
    /* JADX WARN: Code duplicated, block: B:43:0x00f5  */
    /* JADX WARN: Code duplicated, block: B:45:0x00ff  */
    /* JADX WARN: Code duplicated, block: B:47:0x0111  */
    /* JADX WARN: Code duplicated, block: B:60:0x0154  */
    /* JADX WARN: Code duplicated, block: B:62:0x0164  */
    /* JADX WARN: Code duplicated, block: B:75:0x01a9  */
    /* JADX WARN: Code duplicated, block: B:77:0x01b2  */
    /* JADX WARN: Code duplicated, block: B:91:0x01f1  */
    /* JADX WARN: Code duplicated, block: B:93:0x01ff  */
    /* JADX WARN: Code duplicated, block: B:98:0x0212  */
    /* JADX WARN: Instruction removed from duplicated block: B:147:0x0301, please report this as an issue */
    @Override // android.view.ViewTreeObserver.OnPreDrawListener
    public final boolean onPreDraw() {
        ArrayList arrayList;
        int i;
        vn vnVar;
        vn vnVar2;
        ib ibVar;
        ib ibVar2;
        int i2;
        int[] iArr;
        boolean z;
        int i3;
        int i4;
        ib ibVarI;
        ArrayList arrayList2;
        int i5;
        int i6;
        x42 x42Var;
        byte b;
        Transition transition;
        Animator animator;
        t42 t42Var;
        TransitionValues transitionValues;
        TransitionValues transitionValues2;
        int i7;
        boolean z2;
        int i8;
        int i9;
        View view;
        TransitionValues transitionValues3;
        ib ibVar3;
        int i10;
        int i11;
        View view2;
        View view3;
        SparseArray sparseArray;
        int size;
        int i12;
        View view4;
        View view5;
        tu0 tu0Var;
        int iJ;
        int i13;
        View view6;
        boolean z3;
        int i14;
        int size2;
        int i15;
        Transition transition2 = this.a;
        ViewGroup viewGroup = this.b;
        viewGroup.getViewTreeObserver().removeOnPreDrawListener(this);
        viewGroup.removeOnAttachStateChangeListener(this);
        boolean z4 = true;
        if (!TransitionManager.e.remove(viewGroup)) {
            return true;
        }
        ib ibVarB = TransitionManager.b();
        ArrayList arrayList3 = (ArrayList) ibVarB.get(viewGroup);
        if (arrayList3 != null) {
            arrayList = arrayList3.size() > 0 ? new ArrayList(arrayList3) : null;
            arrayList3.add(transition2);
            transition2.addListener(new m(this, ibVarB));
            i = 0;
            transition2.d(viewGroup, false);
            if (arrayList != null) {
                size2 = arrayList.size();
                i15 = 0;
                while (i15 < size2) {
                    Object obj = arrayList.get(i15);
                    i15++;
                    ((Transition) obj).resume(viewGroup);
                }
            }
            transition2.t = new ArrayList();
            transition2.u = new ArrayList();
            vnVar = transition2.p;
            vnVar2 = transition2.q;
            ibVar = new ib((ib) vnVar.d);
            ibVar2 = new ib((ib) vnVar2.d);
            i2 = 0;
            while (true) {
                iArr = transition2.s;
                if (i2 < iArr.length) {
                    break;
                }
                i7 = iArr[i2];
                if (i7 != z4) {
                    z2 = z4;
                    i8 = i2;
                    for (i9 = ibVar.c - 1; i9 >= 0; i9--) {
                        view = (View) ibVar.f(i9);
                        if (view == null && transition2.k(view) && (transitionValues3 = (TransitionValues) ibVar2.remove(view)) != null && transition2.k(transitionValues3.view)) {
                            transition2.t.add((TransitionValues) ibVar.g(i9));
                            transition2.u.add(transitionValues3);
                        }
                    }
                } else if (i7 != 2) {
                    z2 = z4;
                    i8 = i2;
                    ibVar3 = (ib) vnVar.e;
                    ib ibVar4 = (ib) vnVar2.e;
                    i10 = ibVar3.c;
                    for (i11 = 0; i11 < i10; i11++) {
                        view2 = (View) ibVar3.h(i11);
                        if (view2 == null && transition2.k(view2) && (view3 = (View) ibVar4.get((String) ibVar3.f(i11))) != null && transition2.k(view3)) {
                            TransitionValues transitionValues4 = (TransitionValues) ibVar.get(view2);
                            TransitionValues transitionValues5 = (TransitionValues) ibVar2.get(view3);
                            if (transitionValues4 != null && transitionValues5 != null) {
                                transition2.t.add(transitionValues4);
                                transition2.u.add(transitionValues5);
                                ibVar.remove(view2);
                                ibVar2.remove(view3);
                            }
                        }
                    }
                } else if (i7 != 3) {
                    if (i7 == 4) {
                        tu0Var = (tu0) vnVar.c;
                        tu0 tu0Var2 = (tu0) vnVar2.c;
                        iJ = tu0Var.j();
                        i13 = i;
                        while (i13 < iJ) {
                            view6 = (View) tu0Var.k(i13);
                            if (view6 == null && transition2.k(view6)) {
                                i14 = i2;
                                View view7 = (View) tu0Var2.d(tu0Var.g(i13));
                                if (view7 == null || !transition2.k(view7)) {
                                    z3 = z4;
                                } else {
                                    TransitionValues transitionValues6 = (TransitionValues) ibVar.get(view6);
                                    z3 = z4;
                                    TransitionValues transitionValues7 = (TransitionValues) ibVar2.get(view7);
                                    if (transitionValues6 != null && transitionValues7 != null) {
                                        transition2.t.add(transitionValues6);
                                        transition2.u.add(transitionValues7);
                                        ibVar.remove(view6);
                                        ibVar2.remove(view7);
                                    }
                                }
                            } else {
                                z3 = z4;
                                i14 = i2;
                            }
                            i13++;
                            i2 = i14;
                            z4 = z3;
                        }
                    }
                    z2 = z4;
                    i8 = i2;
                } else {
                    z2 = z4;
                    i8 = i2;
                    sparseArray = (SparseArray) vnVar.b;
                    SparseArray sparseArray2 = (SparseArray) vnVar2.b;
                    size = sparseArray.size();
                    for (i12 = 0; i12 < size; i12++) {
                        view4 = (View) sparseArray.valueAt(i12);
                        if (view4 == null && transition2.k(view4) && (view5 = (View) sparseArray2.get(sparseArray.keyAt(i12))) != null && transition2.k(view5)) {
                            TransitionValues transitionValues8 = (TransitionValues) ibVar.get(view4);
                            TransitionValues transitionValues9 = (TransitionValues) ibVar2.get(view5);
                            if (transitionValues8 != null && transitionValues9 != null) {
                                transition2.t.add(transitionValues8);
                                transition2.u.add(transitionValues9);
                                ibVar.remove(view4);
                                ibVar2.remove(view5);
                            }
                        }
                    }
                }
                i2 = i8 + 1;
                z4 = z2;
                i = 0;
            }
            z = z4;
            for (i3 = 0; i3 < ibVar.c; i3++) {
                transitionValues2 = (TransitionValues) ibVar.h(i3);
                if (transition2.k(transitionValues2.view)) {
                    transition2.t.add(transitionValues2);
                    transition2.u.add(null);
                }
            }
            for (i4 = 0; i4 < ibVar2.c; i4++) {
                transitionValues = (TransitionValues) ibVar2.h(i4);
                if (transition2.k(transitionValues.view)) {
                    transition2.u.add(transitionValues);
                    transition2.t.add(null);
                }
            }
            ibVarI = Transition.i();
            int i16 = ibVarI.c;
            WindowId windowId = viewGroup.getWindowId();
            arrayList2 = new ArrayList();
            i5 = i16 - 1;
            while (i5 >= 0) {
                animator = (Animator) ibVarI.f(i5);
                if (animator == null && (t42Var = (t42) ibVarI.get(animator)) != null) {
                    Transition transition3 = t42Var.e;
                    View view8 = t42Var.a;
                    if (view8 != null && windowId.equals(t42Var.d)) {
                        TransitionValues transitionValues10 = t42Var.c;
                        boolean z5 = z;
                        TransitionValues transitionValues11 = transition2.getTransitionValues(view8, z5);
                        TransitionValues transitionValuesH = transition2.h(view8, z5);
                        if (transitionValues11 == null && transitionValuesH == null) {
                            transitionValuesH = (TransitionValues) ((ib) transition2.q.d).get(view8);
                        }
                        if ((transitionValues11 != null || transitionValuesH != null) && transition3.isTransitionRequired(transitionValues10, transitionValuesH)) {
                            Transition rootTransition = transition3.getRootTransition();
                            ArrayList arrayList4 = transition3.x;
                            if (rootTransition.J != null) {
                                animator.cancel();
                                arrayList4.remove(animator);
                                ibVarI.g(i5);
                                if (arrayList4.size() == 0) {
                                    arrayList2.add(transition3);
                                }
                            } else if (animator.isRunning() || animator.isStarted()) {
                                animator.cancel();
                            } else {
                                ibVarI.g(i5);
                            }
                        }
                    }
                }
                i5--;
                z = true;
            }
            for (i6 = 0; i6 < arrayList2.size(); i6++) {
                transition = (Transition) arrayList2.get(i6);
                transition.l(transition, l.ON_CANCEL, false);
                if (!transition.B) {
                    transition.B = true;
                    transition.l(transition, l.ON_END, false);
                }
            }
            transition2.f(viewGroup, transition2.p, transition2.q, transition2.t, transition2.u);
            if (transition2.J == null) {
                transition2.runAnimators();
                return true;
            }
            if (Build.VERSION.SDK_INT >= 34) {
                return true;
            }
            transition2.m();
            x42 x42Var2 = transition2.J;
            TransitionSet transitionSet = x42Var2.h;
            long j = transitionSet.I == 0 ? 1L : 0L;
            transitionSet.o(j, x42Var2.a);
            x42Var2.a = j;
            x42Var = transition2.J;
            x42Var.b = true;
            b = x42Var.d;
            if (b == 1) {
                x42Var.d = (byte) 0;
                x42Var.b();
                return true;
            }
            if (b == 2) {
                return true;
            }
            x42Var.d = (byte) 0;
            x42Var.c(x42Var.g);
            return true;
        }
        arrayList3 = new ArrayList();
        ibVarB.put(viewGroup, arrayList3);
        arrayList3.add(transition2);
        transition2.addListener(new m(this, ibVarB));
        i = 0;
        transition2.d(viewGroup, false);
        if (arrayList != null) {
            size2 = arrayList.size();
            i15 = 0;
            while (i15 < size2) {
                Object obj2 = arrayList.get(i15);
                i15++;
                ((Transition) obj2).resume(viewGroup);
            }
        }
        transition2.t = new ArrayList();
        transition2.u = new ArrayList();
        vnVar = transition2.p;
        vnVar2 = transition2.q;
        ibVar = new ib((ib) vnVar.d);
        ibVar2 = new ib((ib) vnVar2.d);
        i2 = 0;
        while (true) {
            iArr = transition2.s;
            if (i2 < iArr.length) {
                break;
                break;
            }
            i7 = iArr[i2];
            if (i7 != z4) {
                z2 = z4;
                i8 = i2;
                while (i9 >= 0) {
                    view = (View) ibVar.f(i9);
                    if (view == null) {
                    }
                }
            } else if (i7 != 2) {
                z2 = z4;
                i8 = i2;
                ibVar3 = (ib) vnVar.e;
                ib ibVar5 = (ib) vnVar2.e;
                i10 = ibVar3.c;
                while (i11 < i10) {
                    view2 = (View) ibVar3.h(i11);
                    if (view2 == null) {
                    }
                }
            } else if (i7 != 3) {
                if (i7 == 4) {
                    tu0Var = (tu0) vnVar.c;
                    tu0 tu0Var3 = (tu0) vnVar2.c;
                    iJ = tu0Var.j();
                    i13 = i;
                    while (i13 < iJ) {
                        view6 = (View) tu0Var.k(i13);
                        if (view6 == null) {
                            z3 = z4;
                            i14 = i2;
                        } else {
                            z3 = z4;
                            i14 = i2;
                        }
                        i13++;
                        i2 = i14;
                        z4 = z3;
                    }
                }
                z2 = z4;
                i8 = i2;
            } else {
                z2 = z4;
                i8 = i2;
                sparseArray = (SparseArray) vnVar.b;
                SparseArray sparseArray3 = (SparseArray) vnVar2.b;
                size = sparseArray.size();
                while (i12 < size) {
                    view4 = (View) sparseArray.valueAt(i12);
                    if (view4 == null) {
                    }
                }
            }
            i2 = i8 + 1;
            z4 = z2;
            i = 0;
        }
        z = z4;
        while (i3 < ibVar.c) {
            transitionValues2 = (TransitionValues) ibVar.h(i3);
            if (transition2.k(transitionValues2.view)) {
                transition2.t.add(transitionValues2);
                transition2.u.add(null);
            }
        }
        while (i4 < ibVar2.c) {
            transitionValues = (TransitionValues) ibVar2.h(i4);
            if (transition2.k(transitionValues.view)) {
                transition2.u.add(transitionValues);
                transition2.t.add(null);
            }
        }
        ibVarI = Transition.i();
        int i17 = ibVarI.c;
        WindowId windowId2 = viewGroup.getWindowId();
        arrayList2 = new ArrayList();
        i5 = i17 - 1;
        while (i5 >= 0) {
            animator = (Animator) ibVarI.f(i5);
            if (animator == null) {
            }
            i5--;
            z = true;
        }
        while (i6 < arrayList2.size()) {
            transition = (Transition) arrayList2.get(i6);
            transition.l(transition, l.ON_CANCEL, false);
            if (!transition.B) {
                transition.B = true;
                transition.l(transition, l.ON_END, false);
            }
        }
        transition2.f(viewGroup, transition2.p, transition2.q, transition2.t, transition2.u);
        if (transition2.J == null) {
            transition2.runAnimators();
            return true;
        }
        if (Build.VERSION.SDK_INT >= 34) {
            return true;
        }
        transition2.m();
        x42 x42Var3 = transition2.J;
        TransitionSet transitionSet2 = x42Var3.h;
        if (transitionSet2.I == 0) {
        }
        transitionSet2.o(j, x42Var3.a);
        x42Var3.a = j;
        x42Var = transition2.J;
        x42Var.b = true;
        b = x42Var.d;
        if (b == 1) {
            x42Var.d = (byte) 0;
            x42Var.b();
            return true;
        }
        if (b == 2) {
            return true;
        }
        x42Var.d = (byte) 0;
        x42Var.c(x42Var.g);
        return true;
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewDetachedFromWindow(View view) {
        ViewGroup viewGroup = this.b;
        viewGroup.getViewTreeObserver().removeOnPreDrawListener(this);
        viewGroup.removeOnAttachStateChangeListener(this);
        TransitionManager.e.remove(viewGroup);
        ArrayList arrayList = (ArrayList) TransitionManager.b().get(viewGroup);
        if (arrayList != null && arrayList.size() > 0) {
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                ((Transition) obj).resume(viewGroup);
            }
        }
        this.a.e(true);
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewAttachedToWindow(View view) {
    }
}
