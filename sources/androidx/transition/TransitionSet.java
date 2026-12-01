package androidx.transition;

import android.animation.TimeInterpolator;
import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.util.AndroidRuntimeException;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import defpackage.b2;
import defpackage.e72;
import defpackage.vn;
import defpackage.wm3;
import defpackage.y42;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TransitionSet extends Transition {
    public static final int ORDERING_SEQUENTIAL = 1;
    public static final int ORDERING_TOGETHER = 0;
    public ArrayList P;
    public boolean Q;
    public int R;
    public boolean S;
    public int T;
    public Transition[] U;

    public TransitionSet(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.P = new ArrayList();
        this.Q = true;
        this.S = false;
        this.T = 0;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.i);
        setOrdering(e72.b(typedArrayObtainStyledAttributes, (XmlResourceParser) attributeSet, "transitionOrdering", 0, 0));
        typedArrayObtainStyledAttributes.recycle();
    }

    @Override // androidx.transition.Transition
    public final Transition addListener(Transition.TransitionListener transitionListener) {
        return (TransitionSet) super.addListener(transitionListener);
    }

    @Override // androidx.transition.Transition
    public final Transition addTarget(View view) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).addTarget(view);
        }
        return (TransitionSet) super.addTarget(view);
    }

    public TransitionSet addTransition(Transition transition) {
        this.P.add(transition);
        transition.r = this;
        long j = this.c;
        if (j >= 0) {
            transition.setDuration(j);
        }
        if ((this.T & 1) != 0) {
            transition.setInterpolator(getInterpolator());
        }
        if ((this.T & 2) != 0) {
            transition.setPropagation(getPropagation());
        }
        if ((this.T & 4) != 0) {
            transition.setPathMotion(getPathMotion());
        }
        if ((this.T & 8) != 0) {
            transition.setEpicenterCallback(getEpicenterCallback());
        }
        return this;
    }

    @Override // androidx.transition.Transition
    public final void c(TransitionValues transitionValues) {
        super.c(transitionValues);
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            ((Transition) this.P.get(i)).c(transitionValues);
        }
    }

    @Override // androidx.transition.Transition
    public final void cancel() {
        super.cancel();
        Transition[] transitionArrS = s();
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            transitionArrS[i].cancel();
        }
        Arrays.fill(transitionArrS, (Object) null);
        this.U = transitionArrS;
    }

    @Override // androidx.transition.Transition
    public void captureEndValues(TransitionValues transitionValues) {
        if (k(transitionValues.view)) {
            ArrayList arrayList = this.P;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                Transition transition = (Transition) obj;
                if (transition.k(transitionValues.view)) {
                    transition.captureEndValues(transitionValues);
                    transitionValues.a.add(transition);
                }
            }
        }
    }

    @Override // androidx.transition.Transition
    public void captureStartValues(TransitionValues transitionValues) {
        if (k(transitionValues.view)) {
            ArrayList arrayList = this.P;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                Transition transition = (Transition) obj;
                if (transition.k(transitionValues.view)) {
                    transition.captureStartValues(transitionValues);
                    transitionValues.a.add(transition);
                }
            }
        }
    }

    @Override // androidx.transition.Transition
    /* JADX INFO: renamed from: clone */
    public final Transition mo12clone() {
        TransitionSet transitionSet = (TransitionSet) super.mo12clone();
        transitionSet.P = new ArrayList();
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            Transition transitionMo12clone = ((Transition) this.P.get(i)).mo12clone();
            transitionSet.P.add(transitionMo12clone);
            transitionMo12clone.r = transitionSet;
        }
        return transitionSet;
    }

    @Override // androidx.transition.Transition
    public final Transition excludeTarget(View view, boolean z) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).excludeTarget(view, z);
        }
        return super.excludeTarget(view, z);
    }

    @Override // androidx.transition.Transition
    public final void f(ViewGroup viewGroup, vn vnVar, vn vnVar2, ArrayList arrayList, ArrayList arrayList2) {
        long startDelay = getStartDelay();
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            Transition transition = (Transition) this.P.get(i);
            if (startDelay > 0 && (this.Q || i == 0)) {
                long startDelay2 = transition.getStartDelay();
                if (startDelay2 > 0) {
                    transition.setStartDelay(startDelay2 + startDelay);
                } else {
                    transition.setStartDelay(startDelay);
                }
            }
            transition.f(viewGroup, vnVar, vnVar2, arrayList, arrayList2);
        }
    }

    @Override // androidx.transition.Transition
    public final void g(ViewGroup viewGroup) {
        super.g(viewGroup);
        Transition[] transitionArrS = s();
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            transitionArrS[i].g(viewGroup);
        }
        Arrays.fill(transitionArrS, (Object) null);
        this.U = transitionArrS;
    }

    public int getOrdering() {
        return !this.Q ? 1 : 0;
    }

    public Transition getTransitionAt(int i) {
        if (i < 0 || i >= this.P.size()) {
            return null;
        }
        return (Transition) this.P.get(i);
    }

    public int getTransitionCount() {
        return this.P.size();
    }

    @Override // androidx.transition.Transition
    public final boolean isSeekingSupported() {
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            if (!((Transition) this.P.get(i)).isSeekingSupported()) {
                return false;
            }
        }
        return true;
    }

    @Override // androidx.transition.Transition
    public final boolean j() {
        for (int i = 0; i < this.P.size(); i++) {
            if (((Transition) this.P.get(i)).j()) {
                return true;
            }
        }
        return false;
    }

    @Override // androidx.transition.Transition
    public final void m() {
        this.I = 0L;
        y42 y42Var = new y42(this);
        for (int i = 0; i < this.P.size(); i++) {
            Transition transition = (Transition) this.P.get(i);
            transition.addListener(y42Var);
            transition.m();
            long j = transition.I;
            boolean z = this.Q;
            long j2 = this.I;
            if (z) {
                this.I = Math.max(j2, j);
            } else {
                transition.K = j2;
                this.I = j2 + j;
            }
        }
    }

    @Override // androidx.transition.Transition
    public final void n() {
        this.w = true;
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            ((Transition) this.P.get(i)).n();
        }
    }

    /* JADX WARN: Code duplicated, block: B:55:0x00c7  */
    /* JADX WARN: Code duplicated, block: B:63:0x00d7  */
    /* JADX WARN: Code duplicated, block: B:74:? A[RETURN, SYNTHETIC] */
    @Override // androidx.transition.Transition
    public final void o(long j, long j2) {
        long j3;
        long j4 = this.I;
        long j5 = 0;
        if (this.r != null) {
            if (j < 0 && j2 < 0) {
                return;
            }
            if (j > j4 && j2 > j4) {
                return;
            }
        }
        boolean z = j < j2;
        if ((j >= 0 && j2 < 0) || (j <= j4 && j2 > j4)) {
            this.B = false;
            l(this, l.ON_START, z);
        }
        if (!this.Q) {
            int size = 1;
            while (true) {
                int size2 = this.P.size();
                ArrayList arrayList = this.P;
                if (size >= size2) {
                    size = arrayList.size();
                    break;
                } else if (((Transition) arrayList.get(size)).K > j2) {
                    break;
                } else {
                    size++;
                }
            }
            int i = size - 1;
            if (j >= j2) {
                while (true) {
                    if (i < this.P.size()) {
                        Transition transition = (Transition) this.P.get(i);
                        long j6 = transition.K;
                        j3 = j5;
                        long j7 = j - j6;
                        if (j7 < j3) {
                            break;
                        }
                        transition.o(j7, j2 - j6);
                        i++;
                        j5 = j3;
                    }
                }
            } else {
                j3 = 0;
                while (i >= 0) {
                    Transition transition2 = (Transition) this.P.get(i);
                    long j8 = transition2.K;
                    long j9 = j - j8;
                    transition2.o(j9, j2 - j8);
                    if (j9 >= 0) {
                        break;
                    } else {
                        i--;
                    }
                }
            }
            if (this.r != null) {
                if ((j > j4 || j2 > j4) && (j >= 0 || j2 < j3)) {
                    return;
                }
                if (j > j4) {
                    this.B = true;
                }
                l(this, l.ON_END, z);
            }
        }
        for (int i2 = 0; i2 < this.P.size(); i2++) {
            ((Transition) this.P.get(i2)).o(j, j2);
        }
        j3 = j5;
        if (this.r != null) {
            if (j > j4) {
                return;
            } else {
                return;
            }
            if (j > j4) {
                this.B = true;
            }
            l(this, l.ON_END, z);
        }
    }

    @Override // androidx.transition.Transition
    public final String p(String str) {
        String strP = super.p(str);
        for (int i = 0; i < this.P.size(); i++) {
            StringBuilder sbU = b2.u(strP, "\n");
            sbU.append(((Transition) this.P.get(i)).p(str.concat("  ")));
            strP = sbU.toString();
        }
        return strP;
    }

    @Override // androidx.transition.Transition
    public final void pause(View view) {
        super.pause(view);
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            ((Transition) this.P.get(i)).pause(view);
        }
    }

    public final void q(long j) {
        ArrayList arrayList;
        super.setDuration(j);
        if (this.c < 0 || (arrayList = this.P) == null) {
            return;
        }
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            ((Transition) this.P.get(i)).setDuration(j);
        }
    }

    @Override // androidx.transition.Transition
    /* JADX INFO: renamed from: r, reason: merged with bridge method [inline-methods] */
    public final TransitionSet setInterpolator(TimeInterpolator timeInterpolator) {
        this.T |= 1;
        ArrayList arrayList = this.P;
        if (arrayList != null) {
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                ((Transition) this.P.get(i)).setInterpolator(timeInterpolator);
            }
        }
        return (TransitionSet) super.setInterpolator(timeInterpolator);
    }

    @Override // androidx.transition.Transition
    public final Transition removeListener(Transition.TransitionListener transitionListener) {
        return (TransitionSet) super.removeListener(transitionListener);
    }

    @Override // androidx.transition.Transition
    public final Transition removeTarget(int i) {
        for (int i2 = 0; i2 < this.P.size(); i2++) {
            ((Transition) this.P.get(i2)).removeTarget(i);
        }
        return (TransitionSet) super.removeTarget(i);
    }

    public TransitionSet removeTransition(Transition transition) {
        this.P.remove(transition);
        transition.r = null;
        return this;
    }

    @Override // androidx.transition.Transition
    public final void resume(View view) {
        super.resume(view);
        Transition[] transitionArrS = s();
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            transitionArrS[i].resume(view);
        }
        Arrays.fill(transitionArrS, (Object) null);
        this.U = transitionArrS;
    }

    @Override // androidx.transition.Transition
    public final void runAnimators() {
        ArrayList arrayList;
        if (this.P.isEmpty()) {
            start();
            end();
            return;
        }
        p pVar = new p();
        pVar.a = this;
        ArrayList arrayList2 = this.P;
        int size = arrayList2.size();
        int i = 0;
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList2.get(i2);
            i2++;
            ((Transition) obj).addListener(pVar);
        }
        this.R = this.P.size();
        if (this.Q) {
            ArrayList arrayList3 = this.P;
            int size2 = arrayList3.size();
            while (i < size2) {
                Object obj2 = arrayList3.get(i);
                i++;
                ((Transition) obj2).runAnimators();
            }
            return;
        }
        int i3 = 1;
        while (true) {
            int size3 = this.P.size();
            arrayList = this.P;
            if (i3 >= size3) {
                break;
            }
            ((Transition) arrayList.get(i3 - 1)).addListener(new o((Transition) this.P.get(i3)));
            i3++;
        }
        Transition transition = (Transition) arrayList.get(0);
        if (transition != null) {
            transition.runAnimators();
        }
    }

    public final Transition[] s() {
        Transition[] transitionArr = this.U;
        this.U = null;
        if (transitionArr == null) {
            transitionArr = new Transition[this.P.size()];
        }
        return (Transition[]) this.P.toArray(transitionArr);
    }

    @Override // androidx.transition.Transition
    public final /* bridge */ /* synthetic */ Transition setDuration(long j) {
        q(j);
        return this;
    }

    @Override // androidx.transition.Transition
    public final void setEpicenterCallback(Transition.EpicenterCallback epicenterCallback) {
        super.setEpicenterCallback(epicenterCallback);
        this.T |= 8;
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            ((Transition) this.P.get(i)).setEpicenterCallback(epicenterCallback);
        }
    }

    public TransitionSet setOrdering(int i) {
        if (i == 0) {
            this.Q = true;
            return this;
        }
        if (i != 1) {
            throw new AndroidRuntimeException(b2.j(i, "Invalid parameter for TransitionSet ordering: "));
        }
        this.Q = false;
        return this;
    }

    @Override // androidx.transition.Transition
    public final void setPathMotion(PathMotion pathMotion) {
        super.setPathMotion(pathMotion);
        this.T |= 4;
        if (this.P != null) {
            for (int i = 0; i < this.P.size(); i++) {
                ((Transition) this.P.get(i)).setPathMotion(pathMotion);
            }
        }
    }

    @Override // androidx.transition.Transition
    public final void setPropagation(TransitionPropagation transitionPropagation) {
        super.setPropagation(transitionPropagation);
        this.T |= 2;
        int size = this.P.size();
        for (int i = 0; i < size; i++) {
            ((Transition) this.P.get(i)).setPropagation(transitionPropagation);
        }
    }

    @Override // androidx.transition.Transition
    public final Transition setStartDelay(long j) {
        return (TransitionSet) super.setStartDelay(j);
    }

    @Override // androidx.transition.Transition
    public final Transition excludeTarget(String str, boolean z) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).excludeTarget(str, z);
        }
        return super.excludeTarget(str, z);
    }

    @Override // androidx.transition.Transition
    public final Transition addTarget(int i) {
        for (int i2 = 0; i2 < this.P.size(); i2++) {
            ((Transition) this.P.get(i2)).addTarget(i);
        }
        return (TransitionSet) super.addTarget(i);
    }

    @Override // androidx.transition.Transition
    public final Transition removeTarget(View view) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).removeTarget(view);
        }
        return (TransitionSet) super.removeTarget(view);
    }

    @Override // androidx.transition.Transition
    public final Transition excludeTarget(int i, boolean z) {
        for (int i2 = 0; i2 < this.P.size(); i2++) {
            ((Transition) this.P.get(i2)).excludeTarget(i, z);
        }
        return super.excludeTarget(i, z);
    }

    @Override // androidx.transition.Transition
    public final Transition addTarget(String str) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).addTarget(str);
        }
        return (TransitionSet) super.addTarget(str);
    }

    @Override // androidx.transition.Transition
    public final Transition removeTarget(Class cls) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).removeTarget((Class<?>) cls);
        }
        return (TransitionSet) super.removeTarget((Class<?>) cls);
    }

    @Override // androidx.transition.Transition
    public final Transition excludeTarget(Class cls, boolean z) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).excludeTarget((Class<?>) cls, z);
        }
        return super.excludeTarget((Class<?>) cls, z);
    }

    @Override // androidx.transition.Transition
    public final Transition addTarget(Class cls) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).addTarget((Class<?>) cls);
        }
        return (TransitionSet) super.addTarget((Class<?>) cls);
    }

    @Override // androidx.transition.Transition
    public final Transition removeTarget(String str) {
        for (int i = 0; i < this.P.size(); i++) {
            ((Transition) this.P.get(i)).removeTarget(str);
        }
        return (TransitionSet) super.removeTarget(str);
    }

    public TransitionSet() {
        this.P = new ArrayList();
        this.Q = true;
        this.S = false;
        this.T = 0;
    }
}
