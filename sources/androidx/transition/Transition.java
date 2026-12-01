package androidx.transition;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.TimeInterpolator;
import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Rect;
import android.util.AttributeSet;
import android.util.SparseArray;
import android.util.SparseIntArray;
import android.view.InflateException;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowId;
import android.view.animation.AnimationUtils;
import android.widget.ListView;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.core.view.ViewCompat;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b2;
import defpackage.b43;
import defpackage.c10;
import defpackage.e72;
import defpackage.hu0;
import defpackage.ib;
import defpackage.jj1;
import defpackage.kw0;
import defpackage.my1;
import defpackage.s42;
import defpackage.t42;
import defpackage.tu0;
import defpackage.vn;
import defpackage.wm3;
import defpackage.x42;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.StringTokenizer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Transition implements Cloneable {
    public static final int MATCH_ID = 3;
    public static final int MATCH_INSTANCE = 1;
    public static final int MATCH_ITEM_ID = 4;
    public static final int MATCH_NAME = 2;
    public TransitionPropagation F;
    public EpicenterCallback G;
    public long I;
    public x42 J;
    public long K;
    public ArrayList t;
    public ArrayList u;
    public TransitionListener[] v;
    public static final Animator[] L = new Animator[0];
    public static final int[] M = {2, 1, 3, 4};
    public static final s42 N = new s42();
    public static final ThreadLocal O = new ThreadLocal();
    public final String a = getClass().getName();
    public long b = -1;
    public long c = -1;
    public TimeInterpolator d = null;
    public final ArrayList e = new ArrayList();
    public final ArrayList f = new ArrayList();
    public ArrayList g = null;
    public ArrayList h = null;
    public ArrayList i = null;
    public ArrayList j = null;
    public ArrayList k = null;
    public ArrayList l = null;
    public ArrayList m = null;
    public ArrayList n = null;
    public ArrayList o = null;
    public vn p = new vn((byte) 3);
    public vn q = new vn((byte) 3);
    public TransitionSet r = null;
    public int[] s = M;
    public boolean w = false;
    public final ArrayList x = new ArrayList();
    public Animator[] y = L;
    public int z = 0;
    public boolean A = false;
    public boolean B = false;
    public Transition C = null;
    public ArrayList D = null;
    public ArrayList E = new ArrayList();
    public PathMotion H = N;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class EpicenterCallback {
        public abstract Rect onGetEpicenter(Transition transition);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface MatchOrder {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface TransitionListener {
        void onTransitionCancel(Transition transition);

        void onTransitionEnd(Transition transition);

        void onTransitionEnd(Transition transition, boolean z);

        void onTransitionPause(Transition transition);

        void onTransitionResume(Transition transition);

        void onTransitionStart(Transition transition);

        void onTransitionStart(Transition transition, boolean z);
    }

    public Transition(Context context, AttributeSet attributeSet) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.c);
        XmlResourceParser xmlResourceParser = (XmlResourceParser) attributeSet;
        long jB = e72.b(typedArrayObtainStyledAttributes, xmlResourceParser, TypedValues.TransitionType.S_DURATION, 1, -1);
        if (jB >= 0) {
            setDuration(jB);
        }
        long j = xmlResourceParser.getAttributeValue("http://schemas.android.com/apk/res/android", "startDelay") != null ? typedArrayObtainStyledAttributes.getInt(2, -1) : -1;
        if (j > 0) {
            setStartDelay(j);
        }
        int resourceId = xmlResourceParser.getAttributeValue("http://schemas.android.com/apk/res/android", "interpolator") != null ? typedArrayObtainStyledAttributes.getResourceId(0, 0) : 0;
        if (resourceId > 0) {
            setInterpolator(AnimationUtils.loadInterpolator(context, resourceId));
        }
        String strC = e72.c(typedArrayObtainStyledAttributes, xmlResourceParser, "matchOrder", 3);
        if (strC != null) {
            StringTokenizer stringTokenizer = new StringTokenizer(strC, ",");
            int[] iArr = new int[stringTokenizer.countTokens()];
            int i = 0;
            while (stringTokenizer.hasMoreTokens()) {
                String strTrim = stringTokenizer.nextToken().trim();
                if ("id".equalsIgnoreCase(strTrim)) {
                    iArr[i] = 3;
                } else if ("instance".equalsIgnoreCase(strTrim)) {
                    iArr[i] = 1;
                } else if (AppMeasurementSdk.ConditionalUserProperty.NAME.equalsIgnoreCase(strTrim)) {
                    iArr[i] = 2;
                } else if ("itemId".equalsIgnoreCase(strTrim)) {
                    iArr[i] = 4;
                } else {
                    if (!strTrim.isEmpty()) {
                        throw new InflateException(b2.q("Unknown match type in matchOrder: '", strTrim, "'"));
                    }
                    int[] iArr2 = new int[iArr.length - 1];
                    System.arraycopy(iArr, 0, iArr2, 0, i);
                    i--;
                    iArr = iArr2;
                }
                i++;
            }
            setMatchOrder(iArr);
        }
        typedArrayObtainStyledAttributes.recycle();
    }

    public static void a(vn vnVar, View view, TransitionValues transitionValues) {
        ib ibVar = (ib) vnVar.d;
        ib ibVar2 = (ib) vnVar.e;
        SparseArray sparseArray = (SparseArray) vnVar.b;
        tu0 tu0Var = (tu0) vnVar.c;
        ibVar.put(view, transitionValues);
        int id = view.getId();
        if (id >= 0) {
            if (sparseArray.indexOfKey(id) >= 0) {
                sparseArray.put(id, null);
            } else {
                sparseArray.put(id, view);
            }
        }
        String transitionName = ViewCompat.getTransitionName(view);
        if (transitionName != null) {
            if (ibVar2.containsKey(transitionName)) {
                ibVar2.put(transitionName, null);
            } else {
                ibVar2.put(transitionName, view);
            }
        }
        if (view.getParent() instanceof ListView) {
            ListView listView = (ListView) view.getParent();
            if (listView.getAdapter().hasStableIds()) {
                long itemIdAtPosition = listView.getItemIdAtPosition(listView.getPositionForView(view));
                if (tu0Var.f(itemIdAtPosition) < 0) {
                    view.setHasTransientState(true);
                    tu0Var.h(itemIdAtPosition, view);
                    return;
                }
                View view2 = (View) tu0Var.d(itemIdAtPosition);
                if (view2 != null) {
                    view2.setHasTransientState(false);
                    tu0Var.h(itemIdAtPosition, null);
                }
            }
        }
    }

    public static ib i() {
        ThreadLocal threadLocal = O;
        ib ibVar = (ib) threadLocal.get();
        if (ibVar != null) {
            return ibVar;
        }
        ib ibVar2 = new ib(0);
        threadLocal.set(ibVar2);
        return ibVar2;
    }

    public Transition addListener(TransitionListener transitionListener) {
        ArrayList arrayList = this.D;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.D = arrayList;
        }
        arrayList.add(transitionListener);
        return this;
    }

    public Transition addTarget(String str) {
        ArrayList arrayList = this.g;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.g = arrayList;
        }
        arrayList.add(str);
        return this;
    }

    public void animate(Animator animator) {
        if (animator == null) {
            end();
            return;
        }
        if (getDuration() >= 0) {
            animator.setDuration(getDuration());
        }
        if (getStartDelay() >= 0) {
            animator.setStartDelay(animator.getStartDelay() + getStartDelay());
        }
        if (getInterpolator() != null) {
            animator.setInterpolator(getInterpolator());
        }
        animator.addListener(new kw0(this, (byte) 13));
        animator.start();
    }

    public final void b(View view, boolean z) {
        if (view == null) {
            return;
        }
        int id = view.getId();
        ArrayList arrayList = this.i;
        if (arrayList == null || !arrayList.contains(Integer.valueOf(id))) {
            ArrayList arrayList2 = this.j;
            if (arrayList2 == null || !arrayList2.contains(view)) {
                ArrayList arrayList3 = this.k;
                if (arrayList3 != null) {
                    int size = arrayList3.size();
                    for (int i = 0; i < size; i++) {
                        if (((Class) this.k.get(i)).isInstance(view)) {
                            return;
                        }
                    }
                }
                if (view.getParent() instanceof ViewGroup) {
                    TransitionValues transitionValues = new TransitionValues(view);
                    if (z) {
                        captureStartValues(transitionValues);
                    } else {
                        captureEndValues(transitionValues);
                    }
                    transitionValues.a.add(this);
                    c(transitionValues);
                    if (z) {
                        a(this.p, view, transitionValues);
                    } else {
                        a(this.q, view, transitionValues);
                    }
                }
                if (view instanceof ViewGroup) {
                    ArrayList arrayList4 = this.m;
                    if (arrayList4 == null || !arrayList4.contains(Integer.valueOf(id))) {
                        ArrayList arrayList5 = this.n;
                        if (arrayList5 == null || !arrayList5.contains(view)) {
                            ArrayList arrayList6 = this.o;
                            if (arrayList6 != null) {
                                int size2 = arrayList6.size();
                                for (int i2 = 0; i2 < size2; i2++) {
                                    if (((Class) this.o.get(i2)).isInstance(view)) {
                                        return;
                                    }
                                }
                            }
                            ViewGroup viewGroup = (ViewGroup) view;
                            for (int i3 = 0; i3 < viewGroup.getChildCount(); i3++) {
                                b(viewGroup.getChildAt(i3), z);
                            }
                        }
                    }
                }
            }
        }
    }

    public void c(TransitionValues transitionValues) {
        String[] propagationProperties;
        if (this.F == null || transitionValues.values.isEmpty() || (propagationProperties = this.F.getPropagationProperties()) == null) {
            return;
        }
        for (String str : propagationProperties) {
            if (!transitionValues.values.containsKey(str)) {
                this.F.captureValues(transitionValues);
                return;
            }
        }
    }

    public void cancel() {
        ArrayList arrayList = this.x;
        int size = arrayList.size();
        Animator[] animatorArr = (Animator[]) arrayList.toArray(this.y);
        this.y = L;
        for (int i = size - 1; i >= 0; i--) {
            Animator animator = animatorArr[i];
            animatorArr[i] = null;
            animator.cancel();
        }
        this.y = animatorArr;
        l(this, l.ON_CANCEL, false);
    }

    public abstract void captureEndValues(TransitionValues transitionValues);

    public abstract void captureStartValues(TransitionValues transitionValues);

    @Override // 
    /* JADX INFO: renamed from: clone, reason: merged with bridge method [inline-methods] */
    public Transition mo12clone() {
        try {
            Transition transition = (Transition) super.clone();
            transition.E = new ArrayList();
            transition.p = new vn((byte) 3);
            transition.q = new vn((byte) 3);
            transition.t = null;
            transition.u = null;
            transition.J = null;
            transition.C = this;
            transition.D = null;
            return transition;
        } catch (CloneNotSupportedException e) {
            my1.m(e);
            return null;
        }
    }

    public Animator createAnimator(ViewGroup viewGroup, TransitionValues transitionValues, TransitionValues transitionValues2) {
        return null;
    }

    public final void d(ViewGroup viewGroup, boolean z) {
        ArrayList arrayList;
        ArrayList arrayList2;
        e(z);
        ArrayList arrayList3 = this.e;
        int size = arrayList3.size();
        ArrayList arrayList4 = this.f;
        if ((size <= 0 && arrayList4.size() <= 0) || (((arrayList = this.g) != null && !arrayList.isEmpty()) || ((arrayList2 = this.h) != null && !arrayList2.isEmpty()))) {
            b(viewGroup, z);
            return;
        }
        for (int i = 0; i < arrayList3.size(); i++) {
            View viewFindViewById = viewGroup.findViewById(((Integer) arrayList3.get(i)).intValue());
            if (viewFindViewById != null) {
                TransitionValues transitionValues = new TransitionValues(viewFindViewById);
                if (z) {
                    captureStartValues(transitionValues);
                } else {
                    captureEndValues(transitionValues);
                }
                transitionValues.a.add(this);
                c(transitionValues);
                if (z) {
                    a(this.p, viewFindViewById, transitionValues);
                } else {
                    a(this.q, viewFindViewById, transitionValues);
                }
            }
        }
        for (int i2 = 0; i2 < arrayList4.size(); i2++) {
            View view = (View) arrayList4.get(i2);
            TransitionValues transitionValues2 = new TransitionValues(view);
            if (z) {
                captureStartValues(transitionValues2);
            } else {
                captureEndValues(transitionValues2);
            }
            transitionValues2.a.add(this);
            c(transitionValues2);
            if (z) {
                a(this.p, view, transitionValues2);
            } else {
                a(this.q, view, transitionValues2);
            }
        }
    }

    public final void e(boolean z) {
        if (z) {
            ((ib) this.p.d).clear();
            ((SparseArray) this.p.b).clear();
            ((tu0) this.p.c).b();
        } else {
            ((ib) this.q.d).clear();
            ((SparseArray) this.q.b).clear();
            ((tu0) this.q.c).b();
        }
    }

    public void end() {
        int i = this.z - 1;
        this.z = i;
        if (i == 0) {
            l(this, l.ON_END, false);
            for (int i2 = 0; i2 < ((tu0) this.p.c).j(); i2++) {
                View view = (View) ((tu0) this.p.c).k(i2);
                if (view != null) {
                    view.setHasTransientState(false);
                }
            }
            for (int i3 = 0; i3 < ((tu0) this.q.c).j(); i3++) {
                View view2 = (View) ((tu0) this.q.c).k(i3);
                if (view2 != null) {
                    view2.setHasTransientState(false);
                }
            }
            this.B = true;
        }
    }

    public Transition excludeChildren(int i, boolean z) {
        ArrayList arrayListA = this.m;
        if (i > 0) {
            arrayListA = z ? b43.a(Integer.valueOf(i), arrayListA) : b43.u(Integer.valueOf(i), arrayListA);
        }
        this.m = arrayListA;
        return this;
    }

    public Transition excludeTarget(int i, boolean z) {
        ArrayList arrayListA = this.i;
        if (i > 0) {
            arrayListA = z ? b43.a(Integer.valueOf(i), arrayListA) : b43.u(Integer.valueOf(i), arrayListA);
        }
        this.i = arrayListA;
        return this;
    }

    public void f(ViewGroup viewGroup, vn vnVar, vn vnVar2, ArrayList arrayList, ArrayList arrayList2) {
        Animator animatorCreateAnimator;
        boolean z;
        int i;
        View view;
        TransitionValues transitionValues;
        Animator animator;
        Animator animator2;
        TransitionValues transitionValues2;
        ib ibVarI = i();
        SparseIntArray sparseIntArray = new SparseIntArray();
        int size = arrayList.size();
        boolean z2 = getRootTransition().J != null;
        long jMin = hu0.MAX_VALUE;
        int i2 = 0;
        while (i2 < size) {
            TransitionValues transitionValues3 = (TransitionValues) arrayList.get(i2);
            TransitionValues transitionValues4 = (TransitionValues) arrayList2.get(i2);
            if (transitionValues3 != null && !transitionValues3.a.contains(this)) {
                transitionValues3 = null;
            }
            if (transitionValues4 != null && !transitionValues4.a.contains(this)) {
                transitionValues4 = null;
            }
            if (!(transitionValues3 == null && transitionValues4 == null) && ((transitionValues3 == null || transitionValues4 == null || isTransitionRequired(transitionValues3, transitionValues4)) && (animatorCreateAnimator = createAnimator(viewGroup, transitionValues3, transitionValues4)) != null)) {
                if (transitionValues4 != null) {
                    view = transitionValues4.view;
                    String[] transitionProperties = getTransitionProperties();
                    if (transitionProperties != null && transitionProperties.length > 0) {
                        transitionValues2 = new TransitionValues(view);
                        z = z2;
                        i = i2;
                        TransitionValues transitionValues5 = (TransitionValues) ((ib) vnVar2.d).get(view);
                        if (transitionValues5 != null) {
                            int i3 = 0;
                            while (i3 < transitionProperties.length) {
                                Map<String, Object> map = transitionValues2.values;
                                int i4 = i3;
                                String str = transitionProperties[i4];
                                map.put(str, transitionValues5.values.get(str));
                                i3 = i4 + 1;
                            }
                        }
                        int i5 = ibVarI.c;
                        int i6 = 0;
                        while (true) {
                            if (i6 >= i5) {
                                animator2 = animatorCreateAnimator;
                                break;
                            }
                            t42 t42Var = (t42) ibVarI.get((Animator) ibVarI.f(i6));
                            if (t42Var.c != null && t42Var.a == view && t42Var.b.equals(getName()) && t42Var.c.equals(transitionValues2)) {
                                animator2 = null;
                                break;
                            }
                            i6++;
                        }
                    } else {
                        z = z2;
                        i = i2;
                        animator2 = animatorCreateAnimator;
                        transitionValues2 = null;
                    }
                    animator = animator2;
                    transitionValues = transitionValues2;
                } else {
                    z = z2;
                    i = i2;
                    view = transitionValues3.view;
                    transitionValues = null;
                    animator = animatorCreateAnimator;
                }
                if (animator != null) {
                    TransitionPropagation transitionPropagation = this.F;
                    if (transitionPropagation != null) {
                        long startDelay = transitionPropagation.getStartDelay(viewGroup, this, transitionValues3, transitionValues4);
                        sparseIntArray.put(this.E.size(), (int) startDelay);
                        jMin = Math.min(startDelay, jMin);
                    }
                    String name = getName();
                    WindowId windowId = viewGroup.getWindowId();
                    t42 t42Var2 = new t42();
                    t42Var2.a = view;
                    t42Var2.b = name;
                    t42Var2.c = transitionValues;
                    t42Var2.d = windowId;
                    t42Var2.e = this;
                    t42Var2.f = animator;
                    Object obj = animator;
                    if (z) {
                        AnimatorSet animatorSet = new AnimatorSet();
                        animatorSet.play(animator);
                        obj = animatorSet;
                    }
                    ibVarI.put(obj, t42Var2);
                    this.E.add(obj);
                }
            } else {
                size = size;
                z = z2;
                i = i2;
            }
            i2 = i + 1;
            size = size;
            z2 = z;
        }
        if (sparseIntArray.size() != 0) {
            for (int i7 = 0; i7 < sparseIntArray.size(); i7++) {
                t42 t42Var3 = (t42) ibVarI.get((Animator) this.E.get(sparseIntArray.keyAt(i7)));
                t42Var3.f.setStartDelay(t42Var3.f.getStartDelay() + (((long) sparseIntArray.valueAt(i7)) - jMin));
            }
        }
    }

    public void g(ViewGroup viewGroup) {
        ib ibVarI = i();
        int i = ibVarI.c;
        if (viewGroup == null || i == 0) {
            return;
        }
        WindowId windowId = viewGroup.getWindowId();
        ib ibVar = new ib(ibVarI);
        ibVarI.clear();
        for (int i2 = i - 1; i2 >= 0; i2--) {
            t42 t42Var = (t42) ibVar.h(i2);
            if (t42Var.a != null && windowId.equals(t42Var.d)) {
                ((Animator) ibVar.f(i2)).end();
            }
        }
    }

    public long getDuration() {
        return this.c;
    }

    public Rect getEpicenter() {
        EpicenterCallback epicenterCallback = this.G;
        if (epicenterCallback == null) {
            return null;
        }
        return epicenterCallback.onGetEpicenter(this);
    }

    public EpicenterCallback getEpicenterCallback() {
        return this.G;
    }

    public TimeInterpolator getInterpolator() {
        return this.d;
    }

    public String getName() {
        return this.a;
    }

    public PathMotion getPathMotion() {
        return this.H;
    }

    public TransitionPropagation getPropagation() {
        return this.F;
    }

    public final Transition getRootTransition() {
        TransitionSet transitionSet = this.r;
        return transitionSet != null ? transitionSet.getRootTransition() : this;
    }

    public long getStartDelay() {
        return this.b;
    }

    public List<Integer> getTargetIds() {
        return this.e;
    }

    public List<String> getTargetNames() {
        return this.g;
    }

    public List<Class<?>> getTargetTypes() {
        return this.h;
    }

    public List<View> getTargets() {
        return this.f;
    }

    public String[] getTransitionProperties() {
        return null;
    }

    public TransitionValues getTransitionValues(View view, boolean z) {
        TransitionSet transitionSet = this.r;
        if (transitionSet != null) {
            return transitionSet.getTransitionValues(view, z);
        }
        return (TransitionValues) ((ib) (z ? this.p : this.q).d).get(view);
    }

    public final TransitionValues h(View view, boolean z) {
        TransitionSet transitionSet = this.r;
        if (transitionSet != null) {
            return transitionSet.h(view, z);
        }
        ArrayList arrayList = z ? this.t : this.u;
        if (arrayList == null) {
            return null;
        }
        int size = arrayList.size();
        int i = 0;
        while (true) {
            if (i >= size) {
                i = -1;
                break;
            }
            TransitionValues transitionValues = (TransitionValues) arrayList.get(i);
            if (transitionValues == null) {
                return null;
            }
            if (transitionValues.view == view) {
                break;
            }
            i++;
        }
        if (i >= 0) {
            return (TransitionValues) (z ? this.u : this.t).get(i);
        }
        return null;
    }

    public boolean isSeekingSupported() {
        return false;
    }

    public boolean isTransitionRequired(TransitionValues transitionValues, TransitionValues transitionValues2) {
        if (transitionValues != null && transitionValues2 != null) {
            String[] transitionProperties = getTransitionProperties();
            if (transitionProperties != null) {
                for (String str : transitionProperties) {
                    Object obj = transitionValues.values.get(str);
                    Object obj2 = transitionValues2.values.get(str);
                    if ((obj == null && obj2 == null) ? false : (obj == null || obj2 == null) ? true : !obj.equals(obj2)) {
                        return true;
                    }
                }
            } else {
                for (String str2 : transitionValues.values.keySet()) {
                    Object obj3 = transitionValues.values.get(str2);
                    Object obj4 = transitionValues2.values.get(str2);
                    if ((obj3 == null && obj4 == null) ? false : (obj3 == null || obj4 == null) ? true : !obj3.equals(obj4)) {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public boolean j() {
        return !this.x.isEmpty();
    }

    public final boolean k(View view) {
        ArrayList arrayList;
        ArrayList arrayList2;
        int id = view.getId();
        ArrayList arrayList3 = this.i;
        if (arrayList3 != null && arrayList3.contains(Integer.valueOf(id))) {
            return false;
        }
        ArrayList arrayList4 = this.j;
        if (arrayList4 != null && arrayList4.contains(view)) {
            return false;
        }
        ArrayList arrayList5 = this.k;
        if (arrayList5 != null) {
            int size = arrayList5.size();
            for (int i = 0; i < size; i++) {
                if (((Class) this.k.get(i)).isInstance(view)) {
                    return false;
                }
            }
        }
        if (this.l != null && ViewCompat.getTransitionName(view) != null && this.l.contains(ViewCompat.getTransitionName(view))) {
            return false;
        }
        ArrayList arrayList6 = this.e;
        int size2 = arrayList6.size();
        ArrayList arrayList7 = this.f;
        if ((size2 == 0 && arrayList7.size() == 0 && (((arrayList = this.h) == null || arrayList.isEmpty()) && ((arrayList2 = this.g) == null || arrayList2.isEmpty()))) || arrayList6.contains(Integer.valueOf(id)) || arrayList7.contains(view)) {
            return true;
        }
        ArrayList arrayList8 = this.g;
        if (arrayList8 != null && arrayList8.contains(ViewCompat.getTransitionName(view))) {
            return true;
        }
        if (this.h != null) {
            for (int i2 = 0; i2 < this.h.size(); i2++) {
                if (((Class) this.h.get(i2)).isInstance(view)) {
                    return true;
                }
            }
        }
        return false;
    }

    public final void l(Transition transition, l lVar, boolean z) {
        Transition transition2 = this.C;
        if (transition2 != null) {
            transition2.l(transition, lVar, z);
        }
        ArrayList arrayList = this.D;
        if (arrayList == null || arrayList.isEmpty()) {
            return;
        }
        int size = this.D.size();
        TransitionListener[] transitionListenerArr = this.v;
        if (transitionListenerArr == null) {
            transitionListenerArr = new TransitionListener[size];
        }
        this.v = null;
        TransitionListener[] transitionListenerArr2 = (TransitionListener[]) this.D.toArray(transitionListenerArr);
        for (int i = 0; i < size; i++) {
            lVar.a(transitionListenerArr2[i], transition, z);
            transitionListenerArr2[i] = null;
        }
        this.v = transitionListenerArr2;
    }

    public void m() {
        ib ibVarI = i();
        this.I = 0L;
        int i = 0;
        while (true) {
            int size = this.E.size();
            ArrayList arrayList = this.E;
            if (i >= size) {
                arrayList.clear();
                return;
            }
            Animator animator = (Animator) arrayList.get(i);
            t42 t42Var = (t42) ibVarI.get(animator);
            if (animator != null && t42Var != null) {
                Animator animator2 = t42Var.f;
                if (getDuration() >= 0) {
                    animator2.setDuration(getDuration());
                }
                if (getStartDelay() >= 0) {
                    animator2.setStartDelay(animator2.getStartDelay() + getStartDelay());
                }
                if (getInterpolator() != null) {
                    animator2.setInterpolator(getInterpolator());
                }
                this.x.add(animator);
                this.I = Math.max(this.I, animator.getTotalDuration());
            }
            i++;
        }
    }

    public void n() {
        this.w = true;
    }

    public void o(long j, long j2) {
        long j3 = this.I;
        int i = 0;
        boolean z = j < j2;
        if ((j2 < 0 && j >= 0) || (j2 > j3 && j <= j3)) {
            this.B = false;
            l(this, l.ON_START, z);
        }
        ArrayList arrayList = this.x;
        int size = arrayList.size();
        Animator[] animatorArr = (Animator[]) arrayList.toArray(this.y);
        this.y = L;
        while (i < size) {
            Animator animator = animatorArr[i];
            animatorArr[i] = null;
            ((AnimatorSet) animator).setCurrentPlayTime(Math.min(Math.max(0L, j), animator.getTotalDuration()));
            i++;
            j3 = j3;
        }
        long j4 = j3;
        this.y = animatorArr;
        if ((j <= j4 || j2 > j4) && (j >= 0 || j2 < 0)) {
            return;
        }
        if (j > j4) {
            this.B = true;
        }
        l(this, l.ON_END, z);
    }

    public String p(String str) {
        StringBuilder sb = new StringBuilder(str);
        sb.append(getClass().getSimpleName());
        sb.append("@");
        sb.append(Integer.toHexString(hashCode()));
        sb.append(": ");
        if (this.c != -1) {
            sb.append("dur(");
            sb.append(this.c);
            sb.append(") ");
        }
        if (this.b != -1) {
            sb.append("dly(");
            sb.append(this.b);
            sb.append(") ");
        }
        if (this.d != null) {
            sb.append("interp(");
            sb.append(this.d);
            sb.append(") ");
        }
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        ArrayList arrayList2 = this.f;
        if (size > 0 || arrayList2.size() > 0) {
            sb.append("tgts(");
            if (arrayList.size() > 0) {
                for (int i = 0; i < arrayList.size(); i++) {
                    if (i > 0) {
                        sb.append(", ");
                    }
                    sb.append(arrayList.get(i));
                }
            }
            if (arrayList2.size() > 0) {
                for (int i2 = 0; i2 < arrayList2.size(); i2++) {
                    if (i2 > 0) {
                        sb.append(", ");
                    }
                    sb.append(arrayList2.get(i2));
                }
            }
            sb.append(")");
        }
        return sb.toString();
    }

    public void pause(View view) {
        if (this.B) {
            return;
        }
        ArrayList arrayList = this.x;
        int size = arrayList.size();
        Animator[] animatorArr = (Animator[]) arrayList.toArray(this.y);
        this.y = L;
        for (int i = size - 1; i >= 0; i--) {
            Animator animator = animatorArr[i];
            animatorArr[i] = null;
            animator.pause();
        }
        this.y = animatorArr;
        l(this, l.ON_PAUSE, false);
        this.A = true;
    }

    public Transition removeListener(TransitionListener transitionListener) {
        Transition transition;
        ArrayList arrayList = this.D;
        if (arrayList != null) {
            if (!arrayList.remove(transitionListener) && (transition = this.C) != null) {
                transition.removeListener(transitionListener);
            }
            if (this.D.size() == 0) {
                this.D = null;
            }
        }
        return this;
    }

    public Transition removeTarget(int i) {
        if (i != 0) {
            this.e.remove(Integer.valueOf(i));
        }
        return this;
    }

    public void resume(View view) {
        if (this.A) {
            if (!this.B) {
                ArrayList arrayList = this.x;
                int size = arrayList.size();
                Animator[] animatorArr = (Animator[]) arrayList.toArray(this.y);
                this.y = L;
                for (int i = size - 1; i >= 0; i--) {
                    Animator animator = animatorArr[i];
                    animatorArr[i] = null;
                    animator.resume();
                }
                this.y = animatorArr;
                l(this, l.ON_RESUME, false);
            }
            this.A = false;
        }
    }

    public void runAnimators() {
        start();
        ib ibVarI = i();
        ArrayList arrayList = this.E;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            Animator animator = (Animator) obj;
            if (ibVarI.containsKey(animator)) {
                start();
                if (animator != null) {
                    animator.addListener(new c10(this, ibVarI));
                    animate(animator);
                }
            }
        }
        this.E.clear();
        end();
    }

    public Transition setDuration(long j) {
        this.c = j;
        return this;
    }

    public void setEpicenterCallback(EpicenterCallback epicenterCallback) {
        this.G = epicenterCallback;
    }

    public Transition setInterpolator(TimeInterpolator timeInterpolator) {
        this.d = timeInterpolator;
        return this;
    }

    public void setMatchOrder(int... iArr) {
        if (iArr == null || iArr.length == 0) {
            this.s = M;
            return;
        }
        for (int i = 0; i < iArr.length; i++) {
            int i2 = iArr[i];
            if (i2 < 1 || i2 > 4) {
                jj1.h("matches contains invalid value");
                return;
            }
            for (int i3 = 0; i3 < i; i3++) {
                if (iArr[i3] == i2) {
                    jj1.h("matches contains a duplicate value");
                    return;
                }
            }
        }
        this.s = (int[]) iArr.clone();
    }

    public void setPathMotion(PathMotion pathMotion) {
        if (pathMotion == null) {
            this.H = N;
        } else {
            this.H = pathMotion;
        }
    }

    public void setPropagation(TransitionPropagation transitionPropagation) {
        this.F = transitionPropagation;
    }

    public Transition setStartDelay(long j) {
        this.b = j;
        return this;
    }

    public void start() {
        if (this.z == 0) {
            l(this, l.ON_START, false);
            this.B = false;
        }
        this.z++;
    }

    public final String toString() {
        return p("");
    }

    public Transition removeTarget(View view) {
        this.f.remove(view);
        return this;
    }

    public Transition removeTarget(String str) {
        ArrayList arrayList = this.g;
        if (arrayList != null) {
            arrayList.remove(str);
        }
        return this;
    }

    public Transition addTarget(int i) {
        if (i != 0) {
            this.e.add(Integer.valueOf(i));
        }
        return this;
    }

    public Transition removeTarget(Class<?> cls) {
        ArrayList arrayList = this.h;
        if (arrayList != null) {
            arrayList.remove(cls);
        }
        return this;
    }

    public Transition addTarget(View view) {
        this.f.add(view);
        return this;
    }

    public Transition addTarget(Class<?> cls) {
        ArrayList arrayList = this.h;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.h = arrayList;
        }
        arrayList.add(cls);
        return this;
    }

    public Transition excludeChildren(View view, boolean z) {
        ArrayList arrayListU = this.n;
        if (view != null) {
            if (z) {
                arrayListU = b43.a(view, arrayListU);
            } else {
                arrayListU = b43.u(view, arrayListU);
            }
        }
        this.n = arrayListU;
        return this;
    }

    public Transition excludeTarget(View view, boolean z) {
        ArrayList arrayListU = this.j;
        if (view != null) {
            if (z) {
                arrayListU = b43.a(view, arrayListU);
            } else {
                arrayListU = b43.u(view, arrayListU);
            }
        }
        this.j = arrayListU;
        return this;
    }

    public Transition excludeChildren(Class<?> cls, boolean z) {
        ArrayList arrayListU = this.o;
        if (cls != null) {
            if (z) {
                arrayListU = b43.a(cls, arrayListU);
            } else {
                arrayListU = b43.u(cls, arrayListU);
            }
        }
        this.o = arrayListU;
        return this;
    }

    public Transition excludeTarget(String str, boolean z) {
        ArrayList arrayListU = this.l;
        if (str != null) {
            if (z) {
                arrayListU = b43.a(str, arrayListU);
            } else {
                arrayListU = b43.u(str, arrayListU);
            }
        }
        this.l = arrayListU;
        return this;
    }

    public Transition excludeTarget(Class<?> cls, boolean z) {
        ArrayList arrayListU = this.k;
        if (cls != null) {
            if (z) {
                arrayListU = b43.a(cls, arrayListU);
            } else {
                arrayListU = b43.u(cls, arrayListU);
            }
        }
        this.k = arrayListU;
        return this;
    }

    public Transition() {
    }
}
