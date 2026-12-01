package androidx.constraintlayout.motion.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Matrix;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.Rect;
import android.graphics.RectF;
import android.os.Bundle;
import android.util.AttributeSet;
import android.util.Log;
import android.util.SparseArray;
import android.util.SparseBooleanArray;
import android.util.SparseIntArray;
import android.view.Display;
import android.view.MotionEvent;
import android.view.VelocityTracker;
import android.view.View;
import android.view.ViewGroup;
import android.view.animation.Interpolator;
import androidx.constraintlayout.core.motion.utils.CurveFit;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.motion.utils.VelocityMatrix;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.motion.utils.StopLogic;
import androidx.constraintlayout.motion.utils.ViewOscillator;
import androidx.constraintlayout.motion.utils.ViewState;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.ConstraintLayoutStates;
import androidx.constraintlayout.widget.ConstraintSet;
import androidx.constraintlayout.widget.StateSet;
import androidx.core.widget.NestedScrollView;
import com.google.android.gms.ads.AdError;
import defpackage.a42;
import defpackage.b2;
import defpackage.gi1;
import defpackage.h2;
import defpackage.hf;
import defpackage.j61;
import defpackage.m11;
import defpackage.md2;
import defpackage.oz1;
import defpackage.qf;
import defpackage.r11;
import defpackage.s11;
import defpackage.sg1;
import defpackage.t11;
import defpackage.u11;
import defpackage.v11;
import defpackage.w11;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionLayout extends ConstraintLayout implements j61 {
    public static final int DEBUG_SHOW_NONE = 0;
    public static final int DEBUG_SHOW_PATH = 2;
    public static final int DEBUG_SHOW_PROGRESS = 1;
    public static boolean IS_IN_EDIT_MODE = false;
    public static final int TOUCH_UP_COMPLETE = 0;
    public static final int TOUCH_UP_COMPLETE_TO_END = 2;
    public static final int TOUCH_UP_COMPLETE_TO_START = 1;
    public static final int TOUCH_UP_DECELERATE = 4;
    public static final int TOUCH_UP_DECELERATE_AND_COMPLETE = 5;
    public static final int TOUCH_UP_NEVER_TO_END = 7;
    public static final int TOUCH_UP_NEVER_TO_START = 6;
    public static final int TOUCH_UP_STOP = 3;
    public static final int VELOCITY_LAYOUT = 1;
    public static final int VELOCITY_POST_LAYOUT = 0;
    public static final int VELOCITY_STATIC_LAYOUT = 3;
    public static final int VELOCITY_STATIC_POST_LAYOUT = 2;
    public boolean A;
    public final HashMap A0;
    public final HashMap B;
    public int B0;
    public long C;
    public int C0;
    public float D;
    public int D0;
    public float E;
    public final Rect E0;
    public float F;
    public boolean F0;
    public long G;
    public v11 G0;
    public float H;
    public final a H0;
    public boolean I;
    public boolean I0;
    public boolean J;
    public final RectF J0;
    public TransitionListener K;
    public View K0;
    public int L;
    public Matrix L0;
    public t11 M;
    public final ArrayList M0;
    public boolean N;
    public final StopLogic O;
    public final s11 P;
    public DesignTool Q;
    public int R;
    public int S;
    public boolean T;
    public float U;
    public float V;
    public long W;
    public float a0;
    public boolean b0;
    public ArrayList c0;
    public ArrayList d0;
    public ArrayList e0;
    public CopyOnWriteArrayList f0;
    public int g0;
    public long h0;
    public float i0;
    public int j0;
    public float k0;
    public int l0;
    public int m0;
    protected boolean mMeasureDuringTransition;
    public int n0;
    public int o0;
    public int p0;
    public int q0;
    public MotionScene r;
    public float r0;
    public MotionInterpolator s;
    public final KeyCache s0;
    public Interpolator t;
    public boolean t0;
    public float u;
    public u11 u0;
    public int v;
    public Runnable v0;
    public int w;
    public int[] w0;
    public int x;
    public int x0;
    public int y;
    public boolean y0;
    public int z;
    public int z0;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface MotionTracker {
        void a(MotionEvent motionEvent);

        float b();

        float c();

        void d(int i);

        void recycle();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface TransitionListener {
        void onTransitionChange(MotionLayout motionLayout, int i, int i2, float f);

        void onTransitionCompleted(MotionLayout motionLayout, int i);

        void onTransitionStarted(MotionLayout motionLayout, int i, int i2);

        void onTransitionTrigger(MotionLayout motionLayout, int i, boolean z, float f);
    }

    public MotionLayout(Context context) {
        super(context);
        this.t = null;
        this.u = qf.HUE_RED;
        this.v = -1;
        this.w = -1;
        this.x = -1;
        this.y = 0;
        this.z = 0;
        this.A = true;
        this.B = new HashMap();
        this.C = 0L;
        this.D = 1.0f;
        this.E = qf.HUE_RED;
        this.F = qf.HUE_RED;
        this.H = qf.HUE_RED;
        this.J = false;
        this.L = 0;
        this.N = false;
        this.O = new StopLogic();
        this.P = new s11(this);
        this.T = false;
        this.b0 = false;
        this.c0 = null;
        this.d0 = null;
        this.e0 = null;
        this.f0 = null;
        this.g0 = 0;
        this.h0 = -1L;
        this.i0 = qf.HUE_RED;
        this.j0 = 0;
        this.k0 = qf.HUE_RED;
        this.mMeasureDuringTransition = false;
        this.s0 = new KeyCache();
        this.t0 = false;
        this.v0 = null;
        this.w0 = null;
        this.x0 = 0;
        this.y0 = false;
        this.z0 = 0;
        this.A0 = new HashMap();
        this.E0 = new Rect();
        this.F0 = false;
        this.G0 = v11.UNDEFINED;
        this.H0 = new a(this);
        this.I0 = false;
        this.J0 = new RectF();
        this.K0 = null;
        this.L0 = null;
        this.M0 = new ArrayList();
        n(null);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void setupMotionViews() {
        HashMap<View, MotionController> map;
        int childCount = getChildCount();
        this.H0.a();
        this.J = true;
        SparseArray sparseArray = new SparseArray();
        int i = 0;
        int i2 = 0;
        while (true) {
            map = this.B;
            if (i2 >= childCount) {
                break;
            }
            View childAt = getChildAt(i2);
            sparseArray.put(childAt.getId(), map.get(childAt));
            i2++;
        }
        int width = getWidth();
        int height = getHeight();
        int iGatPathMotionArc = this.r.gatPathMotionArc();
        if (iGatPathMotionArc != -1) {
            for (int i3 = 0; i3 < childCount; i3++) {
                MotionController motionController = map.get(getChildAt(i3));
                if (motionController != null) {
                    motionController.setPathMotionArc(iGatPathMotionArc);
                }
            }
        }
        SparseBooleanArray sparseBooleanArray = new SparseBooleanArray();
        int[] iArr = new int[map.size()];
        int i4 = 0;
        for (int i5 = 0; i5 < childCount; i5++) {
            MotionController motionController2 = map.get(getChildAt(i5));
            if (motionController2.getAnimateRelativeTo() != -1) {
                sparseBooleanArray.put(motionController2.getAnimateRelativeTo(), true);
                iArr[i4] = motionController2.getAnimateRelativeTo();
                i4++;
            }
        }
        if (this.e0 != null) {
            for (int i6 = 0; i6 < i4; i6++) {
                MotionController motionController3 = map.get(findViewById(iArr[i6]));
                if (motionController3 != null) {
                    this.r.getKeyFrames(motionController3);
                }
            }
            ArrayList arrayList = this.e0;
            int size = arrayList.size();
            int i7 = 0;
            while (i7 < size) {
                Object obj = arrayList.get(i7);
                i7++;
                ((MotionHelper) obj).onPreSetup(this, map);
            }
            for (int i8 = 0; i8 < i4; i8++) {
                MotionController motionController4 = map.get(findViewById(iArr[i8]));
                if (motionController4 != null) {
                    motionController4.setup(width, height, this.D, getNanoTime());
                }
            }
        } else {
            for (int i9 = 0; i9 < i4; i9++) {
                MotionController motionController5 = map.get(findViewById(iArr[i9]));
                if (motionController5 != null) {
                    this.r.getKeyFrames(motionController5);
                    motionController5.setup(width, height, this.D, getNanoTime());
                }
            }
        }
        for (int i10 = 0; i10 < childCount; i10++) {
            View childAt2 = getChildAt(i10);
            MotionController motionController6 = map.get(childAt2);
            if (!sparseBooleanArray.get(childAt2.getId()) && motionController6 != null) {
                this.r.getKeyFrames(motionController6);
                motionController6.setup(width, height, this.D, getNanoTime());
            }
        }
        float staggered = this.r.getStaggered();
        if (staggered != qf.HUE_RED) {
            boolean z = ((double) staggered) < 0.0d;
            float fAbs = Math.abs(staggered);
            float fMax = -3.4028235E38f;
            float fMin = Float.MAX_VALUE;
            float fMax2 = -3.4028235E38f;
            float fMin2 = Float.MAX_VALUE;
            for (int i11 = 0; i11 < childCount; i11++) {
                MotionController motionController7 = map.get(getChildAt(i11));
                if (!Float.isNaN(motionController7.l)) {
                    for (int i12 = 0; i12 < childCount; i12++) {
                        MotionController motionController8 = map.get(getChildAt(i12));
                        if (!Float.isNaN(motionController8.l)) {
                            fMin = Math.min(fMin, motionController8.l);
                            fMax = Math.max(fMax, motionController8.l);
                        }
                    }
                    while (i < childCount) {
                        MotionController motionController9 = map.get(getChildAt(i));
                        if (!Float.isNaN(motionController9.l)) {
                            motionController9.n = 1.0f / (1.0f - fAbs);
                            float f = motionController9.l;
                            if (z) {
                                motionController9.m = fAbs - (((fMax - f) / (fMax - fMin)) * fAbs);
                            } else {
                                motionController9.m = fAbs - (((f - fMin) * fAbs) / (fMax - fMin));
                            }
                        }
                        i++;
                    }
                    return;
                }
                float finalX = motionController7.getFinalX();
                float finalY = motionController7.getFinalY();
                float f2 = z ? finalY - finalX : finalY + finalX;
                fMin2 = Math.min(fMin2, f2);
                fMax2 = Math.max(fMax2, f2);
            }
            while (i < childCount) {
                MotionController motionController10 = map.get(getChildAt(i));
                float finalX2 = motionController10.getFinalX();
                float finalY2 = motionController10.getFinalY();
                float f3 = z ? finalY2 - finalX2 : finalY2 + finalX2;
                motionController10.n = 1.0f / (1.0f - fAbs);
                motionController10.m = fAbs - (((f3 - fMin2) * fAbs) / (fMax2 - fMin2));
                i++;
            }
        }
    }

    public boolean applyViewTransition(int i, MotionController motionController) {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            return motionScene.applyViewTransition(i, motionController);
        }
        return false;
    }

    public ConstraintSet cloneConstraintSet(int i) {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return null;
        }
        ConstraintSet constraintSet = motionScene.getConstraintSet(i);
        ConstraintSet constraintSet2 = new ConstraintSet();
        constraintSet2.clone(constraintSet);
        return constraintSet2;
    }

    /* JADX WARN: Code duplicated, block: B:81:0x02ca  */
    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.ViewGroup, android.view.View
    public final void dispatchDraw(Canvas canvas) {
        int i;
        int i2;
        ViewTransitionController viewTransitionController;
        ArrayList arrayList = this.e0;
        if (arrayList != null) {
            int size = arrayList.size();
            int i3 = 0;
            while (i3 < size) {
                Object obj = arrayList.get(i3);
                i3++;
                ((MotionHelper) obj).onPreDraw(canvas);
            }
        }
        j(false);
        MotionScene motionScene = this.r;
        if (motionScene != null && (viewTransitionController = motionScene.r) != null) {
            ArrayList arrayList2 = viewTransitionController.f;
            ArrayList arrayList3 = viewTransitionController.e;
            if (arrayList3 != null) {
                int size2 = arrayList3.size();
                int i4 = 0;
                while (i4 < size2) {
                    Object obj2 = arrayList3.get(i4);
                    i4++;
                    ((md2) obj2).a();
                }
                viewTransitionController.e.removeAll(arrayList2);
                arrayList2.clear();
                if (viewTransitionController.e.isEmpty()) {
                    viewTransitionController.e = null;
                }
            }
        }
        super.dispatchDraw(canvas);
        if (this.r == null) {
            return;
        }
        if ((this.L & 1) == 1 && !isInEditMode()) {
            this.g0++;
            long nanoTime = getNanoTime();
            long j = this.h0;
            if (j != -1) {
                long j2 = nanoTime - j;
                if (j2 > 200000000) {
                    this.i0 = ((int) ((this.g0 / (j2 * 1.0E-9f)) * 100.0f)) / 100.0f;
                    this.g0 = 0;
                    this.h0 = nanoTime;
                }
            } else {
                this.h0 = nanoTime;
            }
            Paint paint = new Paint();
            paint.setTextSize(42.0f);
            float progress = ((int) (getProgress() * 1000.0f)) / 10.0f;
            StringBuilder sb = new StringBuilder(this.i0 + " fps " + Debug.getState(this, this.v) + " -> ");
            sb.append(Debug.getState(this, this.x));
            sb.append(" (progress: ");
            sb.append(progress);
            sb.append(" ) state=");
            int i5 = this.w;
            sb.append(i5 == -1 ? AdError.UNDEFINED_DOMAIN : Debug.getState(this, i5));
            String string = sb.toString();
            paint.setColor(-16777216);
            canvas.drawText(string, 11.0f, getHeight() - 29, paint);
            paint.setColor(-7864184);
            canvas.drawText(string, 10.0f, getHeight() - 30, paint);
        }
        if (this.L <= 1) {
            i = 0;
        } else {
            t11 t11Var = this.M;
            if (t11Var == null) {
                t11Var = new t11(this);
                this.M = t11Var;
            }
            int duration = this.r.getDuration();
            int i6 = this.L;
            Paint paint2 = t11Var.g;
            Paint paint3 = t11Var.f;
            Paint paint4 = t11Var.i;
            Paint paint5 = t11Var.e;
            MotionLayout motionLayout = t11Var.m;
            HashMap map = this.B;
            if (map == null || map.size() == 0) {
                i = 0;
            } else {
                canvas.save();
                int i7 = 0;
                if (!motionLayout.isInEditMode() && (i6 & 1) == 2) {
                    String str = motionLayout.getContext().getResources().getResourceName(motionLayout.x) + ":" + motionLayout.getProgress();
                    canvas.drawText(str, 10.0f, motionLayout.getHeight() - 30, t11Var.h);
                    canvas.drawText(str, 11.0f, motionLayout.getHeight() - 29, paint5);
                }
                for (MotionController motionController : map.values()) {
                    int drawPath = motionController.getDrawPath();
                    if (i6 > 0 && drawPath == 0) {
                        drawPath = 1;
                    }
                    if (drawPath != 0) {
                        t11Var.k = motionController.a(t11Var.b, t11Var.c);
                        if (drawPath >= 1) {
                            int i8 = duration / 16;
                            float[] fArr = t11Var.a;
                            if (fArr == null || fArr.length != i8 * 2) {
                                t11Var.a = new float[i8 * 2];
                                t11Var.d = new Path();
                            }
                            canvas.translate(1.0f, 1.0f);
                            paint5.setColor(1996488704);
                            paint4.setColor(1996488704);
                            paint3.setColor(1996488704);
                            paint2.setColor(1996488704);
                            motionController.b(t11Var.a, i8);
                            t11Var.a(canvas, drawPath, t11Var.k, motionController);
                            paint5.setColor(-21965);
                            paint3.setColor(-2067046);
                            paint4.setColor(-2067046);
                            paint2.setColor(-13391360);
                            canvas.translate(-1.0f, -1.0f);
                            t11Var.a(canvas, drawPath, t11Var.k, motionController);
                            char c = 5;
                            if (drawPath == 5) {
                                float[] fArr2 = t11Var.j;
                                t11Var.d.reset();
                                int i9 = i7;
                                while (i9 <= 50) {
                                    char c2 = c;
                                    motionController.j[i7].getPos(motionController.c(i9 / 50.0f, null), motionController.p);
                                    int i10 = i7;
                                    motionController.f.h(motionController.o, motionController.p, fArr2, i10);
                                    t11Var.d.moveTo(fArr2[i10], fArr2[1]);
                                    t11Var.d.lineTo(fArr2[2], fArr2[3]);
                                    t11Var.d.lineTo(fArr2[4], fArr2[c2]);
                                    t11Var.d.lineTo(fArr2[6], fArr2[7]);
                                    t11Var.d.close();
                                    i9++;
                                    c = c2;
                                    duration = duration;
                                }
                                i2 = duration;
                                paint5.setColor(1140850688);
                                canvas.translate(2.0f, 2.0f);
                                canvas.drawPath(t11Var.d, paint5);
                                canvas.translate(-2.0f, -2.0f);
                                paint5.setColor(oz1.CATEGORY_MASK);
                                canvas.drawPath(t11Var.d, paint5);
                            } else {
                                i2 = duration;
                            }
                        } else {
                            i2 = duration;
                        }
                        i7 = i7;
                        duration = i2;
                    }
                }
                i = i7;
                canvas.restore();
            }
        }
        ArrayList arrayList4 = this.e0;
        if (arrayList4 != null) {
            int size3 = arrayList4.size();
            int i11 = i;
            while (i11 < size3) {
                Object obj3 = arrayList4.get(i11);
                i11++;
                ((MotionHelper) obj3).onPostDraw(canvas);
            }
        }
    }

    public void enableTransition(int i, boolean z) {
        MotionScene.Transition transition = getTransition(i);
        if (z) {
            transition.setEnabled(true);
            return;
        }
        MotionScene motionScene = this.r;
        if (transition == motionScene.c) {
            for (MotionScene.Transition transition2 : motionScene.getTransitionsWithState(this.w)) {
                if (transition2.isEnabled()) {
                    this.r.c = transition2;
                    break;
                }
            }
        }
        transition.setEnabled(false);
    }

    public void enableViewTransition(int i, boolean z) {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            motionScene.enableViewTransition(i, z);
        }
    }

    public void fireTransitionCompleted() {
        CopyOnWriteArrayList copyOnWriteArrayList;
        if ((this.K != null || ((copyOnWriteArrayList = this.f0) != null && !copyOnWriteArrayList.isEmpty())) && this.j0 == -1) {
            this.j0 = this.w;
            ArrayList arrayList = this.M0;
            int iIntValue = !arrayList.isEmpty() ? ((Integer) arrayList.get(arrayList.size() - 1)).intValue() : -1;
            int i = this.w;
            if (iIntValue != i && i != -1) {
                arrayList.add(Integer.valueOf(i));
            }
        }
        p();
        Runnable runnable = this.v0;
        if (runnable != null) {
            runnable.run();
            this.v0 = null;
        }
        int[] iArr = this.w0;
        if (iArr == null || this.x0 <= 0) {
            return;
        }
        transitionToState(iArr[0]);
        int[] iArr2 = this.w0;
        System.arraycopy(iArr2, 1, iArr2, 0, iArr2.length - 1);
        this.x0--;
    }

    public void fireTrigger(int i, boolean z, float f) {
        TransitionListener transitionListener = this.K;
        if (transitionListener != null) {
            transitionListener.onTransitionTrigger(this, i, z, f);
        }
        CopyOnWriteArrayList copyOnWriteArrayList = this.f0;
        if (copyOnWriteArrayList != null) {
            Iterator it = copyOnWriteArrayList.iterator();
            while (it.hasNext()) {
                ((TransitionListener) it.next()).onTransitionTrigger(this, i, z, f);
            }
        }
    }

    public ConstraintSet getConstraintSet(int i) {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return null;
        }
        return motionScene.getConstraintSet(i);
    }

    public int[] getConstraintSetIds() {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return null;
        }
        return motionScene.getConstraintSetIds();
    }

    public int getCurrentState() {
        return this.w;
    }

    public ArrayList<MotionScene.Transition> getDefinedTransitions() {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return null;
        }
        return motionScene.getDefinedTransitions();
    }

    public DesignTool getDesignTool() {
        DesignTool designTool = this.Q;
        if (designTool != null) {
            return designTool;
        }
        DesignTool designTool2 = new DesignTool(this);
        this.Q = designTool2;
        return designTool2;
    }

    public int getEndState() {
        return this.x;
    }

    public int[] getMatchingConstraintSetIds(String... strArr) {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return null;
        }
        return motionScene.getMatchingStateLabels(strArr);
    }

    public long getNanoTime() {
        return System.nanoTime();
    }

    public float getProgress() {
        return this.F;
    }

    public MotionScene getScene() {
        return this.r;
    }

    public int getStartState() {
        return this.v;
    }

    public float getTargetPosition() {
        return this.H;
    }

    public MotionScene.Transition getTransition(int i) {
        return this.r.getTransitionById(i);
    }

    public Bundle getTransitionState() {
        u11 u11Var = this.u0;
        if (u11Var == null) {
            u11Var = new u11(this);
            this.u0 = u11Var;
        }
        MotionLayout motionLayout = u11Var.e;
        u11Var.d = motionLayout.x;
        u11Var.c = motionLayout.v;
        u11Var.b = motionLayout.getVelocity();
        u11Var.a = motionLayout.getProgress();
        u11 u11Var2 = this.u0;
        u11Var2.getClass();
        Bundle bundle = new Bundle();
        bundle.putFloat("motion.progress", u11Var2.a);
        bundle.putFloat("motion.velocity", u11Var2.b);
        bundle.putInt("motion.StartState", u11Var2.c);
        bundle.putInt("motion.EndState", u11Var2.d);
        return bundle;
    }

    public long getTransitionTimeMs() {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            this.D = motionScene.getDuration() / 1000.0f;
        }
        return (long) (this.D * 1000.0f);
    }

    public float getVelocity() {
        return this.u;
    }

    public void getViewVelocity(View view, float f, float f2, float[] fArr, int i) {
        float[] fArr2;
        float f3;
        char c;
        char c2;
        double[] dArr;
        float velocity = this.u;
        float f4 = this.F;
        if (this.s != null) {
            float fSignum = Math.signum(this.H - f4);
            float interpolation = this.s.getInterpolation(this.F + 1.0E-5f);
            float interpolation2 = this.s.getInterpolation(this.F);
            velocity = (((interpolation - interpolation2) / 1.0E-5f) * fSignum) / this.D;
            f4 = interpolation2;
        }
        MotionInterpolator motionInterpolator = this.s;
        if (b2.A(motionInterpolator)) {
            velocity = motionInterpolator.getVelocity();
        }
        float f5 = velocity;
        MotionController motionController = (MotionController) this.B.get(view);
        if ((i & 1) == 0) {
            int width = view.getWidth();
            int height = view.getHeight();
            float[] fArr3 = motionController.v;
            w11 w11Var = motionController.f;
            float fC = motionController.c(f4, fArr3);
            HashMap map = motionController.y;
            SplineSet splineSet = map == null ? null : (SplineSet) map.get("translationX");
            HashMap map2 = motionController.y;
            SplineSet splineSet2 = map2 == null ? null : (SplineSet) map2.get("translationY");
            HashMap map3 = motionController.y;
            c = 0;
            SplineSet splineSet3 = map3 == null ? null : (SplineSet) map3.get(Key.ROTATION);
            c2 = 1;
            HashMap map4 = motionController.y;
            SplineSet splineSet4 = map4 == null ? null : (SplineSet) map4.get("scaleX");
            f3 = f5;
            HashMap map5 = motionController.y;
            SplineSet splineSet5 = map5 == null ? null : (SplineSet) map5.get("scaleY");
            HashMap map6 = motionController.z;
            ViewOscillator viewOscillator = map6 == null ? null : (ViewOscillator) map6.get("translationX");
            HashMap map7 = motionController.z;
            ViewOscillator viewOscillator2 = map7 == null ? null : (ViewOscillator) map7.get("translationY");
            HashMap map8 = motionController.z;
            ViewOscillator viewOscillator3 = map8 == null ? null : (ViewOscillator) map8.get(Key.ROTATION);
            HashMap map9 = motionController.z;
            ViewOscillator viewOscillator4 = map9 == null ? null : (ViewOscillator) map9.get("scaleX");
            HashMap map10 = motionController.z;
            ViewOscillator viewOscillator5 = map10 == null ? null : (ViewOscillator) map10.get("scaleY");
            VelocityMatrix velocityMatrix = new VelocityMatrix();
            velocityMatrix.clear();
            velocityMatrix.setRotationVelocity(splineSet3, fC);
            velocityMatrix.setTranslationVelocity(splineSet, splineSet2, fC);
            velocityMatrix.setScaleVelocity(splineSet4, splineSet5, fC);
            velocityMatrix.setRotationVelocity(viewOscillator3, fC);
            velocityMatrix.setTranslationVelocity(viewOscillator, viewOscillator2, fC);
            velocityMatrix.setScaleVelocity(viewOscillator4, viewOscillator5, fC);
            CurveFit curveFit = motionController.k;
            if (curveFit != null) {
                double[] dArr2 = motionController.p;
                if (dArr2.length > 0) {
                    double d = fC;
                    curveFit.getPos(d, dArr2);
                    motionController.k.getSlope(d, motionController.q);
                    int[] iArr = motionController.o;
                    double[] dArr3 = motionController.q;
                    double[] dArr4 = motionController.p;
                    w11Var.getClass();
                    w11.j(f, f2, fArr, iArr, dArr3, dArr4);
                }
                velocityMatrix.applyTransform(f, f2, width, height, fArr);
            } else if (motionController.j != null) {
                double dC = motionController.c(fC, fArr3);
                motionController.j[0].getSlope(dC, motionController.q);
                motionController.j[0].getPos(dC, motionController.p);
                float f6 = fArr3[0];
                int i2 = 0;
                while (true) {
                    dArr = motionController.q;
                    if (i2 >= dArr.length) {
                        break;
                    }
                    dArr[i2] = dArr[i2] * ((double) f6);
                    i2++;
                }
                int[] iArr2 = motionController.o;
                double[] dArr5 = motionController.p;
                w11Var.getClass();
                w11.j(f, f2, fArr, iArr2, dArr, dArr5);
                velocityMatrix.applyTransform(f, f2, width, height, fArr);
            } else {
                w11 w11Var2 = motionController.g;
                float f7 = w11Var2.e - w11Var.e;
                float f8 = w11Var2.f - w11Var.f;
                float f9 = w11Var2.g - w11Var.g;
                float f10 = f8 + (w11Var2.h - w11Var.h);
                fArr[0] = ((f7 + f9) * f) + ((1.0f - f) * f7);
                fArr[1] = (f10 * f2) + ((1.0f - f2) * f8);
                velocityMatrix.clear();
                velocityMatrix.setRotationVelocity(splineSet3, fC);
                velocityMatrix.setTranslationVelocity(splineSet, splineSet2, fC);
                velocityMatrix.setScaleVelocity(splineSet4, splineSet5, fC);
                velocityMatrix.setRotationVelocity(viewOscillator3, fC);
                velocityMatrix.setTranslationVelocity(viewOscillator, viewOscillator2, fC);
                velocityMatrix.setScaleVelocity(viewOscillator4, viewOscillator5, fC);
                fArr2 = fArr;
                velocityMatrix.applyTransform(f, f2, width, height, fArr2);
            }
            fArr2 = fArr;
        } else {
            fArr2 = fArr;
            f3 = f5;
            c = 0;
            c2 = 1;
            motionController.d(f4, f, f2, fArr2);
        }
        if (i < 2) {
            fArr2[c] = fArr2[c] * f3;
            fArr2[c2] = fArr2[c2] * f3;
        }
    }

    public final void h(float f) {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return;
        }
        float f2 = this.F;
        float f3 = this.E;
        if (f2 != f3 && this.I) {
            this.F = f3;
            f2 = f3;
        }
        if (f2 == f) {
            return;
        }
        this.N = false;
        this.H = f;
        this.D = motionScene.getDuration() / 1000.0f;
        setProgress(this.H);
        this.s = null;
        this.t = this.r.getInterpolator();
        this.I = false;
        this.C = getNanoTime();
        this.J = true;
        this.E = f2;
        this.F = f2;
        invalidate();
    }

    public final void i(boolean z) {
        int childCount = getChildCount();
        for (int i = 0; i < childCount; i++) {
            MotionController motionController = (MotionController) this.B.get(getChildAt(i));
            if (motionController != null && "button".equals(Debug.getName(motionController.b)) && motionController.A != null) {
                int i2 = 0;
                while (true) {
                    KeyTrigger[] keyTriggerArr = motionController.A;
                    if (i2 < keyTriggerArr.length) {
                        keyTriggerArr[i2].conditionallyFire(z ? -100.0f : 100.0f, motionController.b);
                        i2++;
                    }
                }
            }
        }
    }

    public boolean isDelayedApplicationOfInitialState() {
        return this.F0;
    }

    public boolean isInRotation() {
        return this.y0;
    }

    public boolean isInteractionEnabled() {
        return this.A;
    }

    public boolean isViewTransitionEnabled(int i) {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            return motionScene.isViewTransitionEnabled(i);
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:102:0x0177  */
    /* JADX WARN: Code duplicated, block: B:104:0x0186  */
    /* JADX WARN: Code duplicated, block: B:123:0x01be  */
    /* JADX WARN: Code duplicated, block: B:133:0x01eb  */
    /* JADX WARN: Code duplicated, block: B:135:0x01f1  */
    /* JADX WARN: Code duplicated, block: B:149:0x021f  */
    /* JADX WARN: Code duplicated, block: B:186:0x0193 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:29:0x0068 A[PHI: r14
  0x0068: PHI (r14v7 float) = (r14v2 float), (r14v9 float) binds: [B:33:0x0072, B:27:0x0065] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:30:0x006a  */
    /* JADX WARN: Code duplicated, block: B:32:0x006e  */
    /* JADX WARN: Code duplicated, block: B:65:0x00e6 A[PHI: r3
  0x00e6: PHI (r3v49 float) = (r3v48 float), (r3v50 float), (r3v50 float) binds: [B:50:0x00b4, B:61:0x00da, B:63:0x00de] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:75:0x0115  */
    /* JADX WARN: Code duplicated, block: B:77:0x011c A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:78:0x011e  */
    /* JADX WARN: Code duplicated, block: B:81:0x0125 A[PHI: r3
  0x0125: PHI (r3v44 float) = (r3v40 float), (r3v45 float) binds: [B:85:0x012f, B:79:0x0122] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:82:0x0127  */
    /* JADX WARN: Code duplicated, block: B:84:0x012b  */
    /* JADX WARN: Code duplicated, block: B:92:0x013c  */
    /* JADX WARN: Code duplicated, block: B:95:0x0153  */
    /* JADX WARN: Code duplicated, block: B:96:0x0156  */
    /* JADX WARN: Code duplicated, block: B:99:0x0160  */
    public final void j(boolean z) {
        boolean z2;
        float f;
        char c;
        int childCount;
        long nanoTime;
        Interpolator interpolator;
        float interpolation;
        Interpolator interpolator2;
        int i;
        int i2;
        int i3;
        int i4;
        View childAt;
        MotionController motionController;
        float f2;
        boolean z3;
        if (this.G == -1) {
            this.G = getNanoTime();
        }
        float f3 = this.F;
        if (f3 > qf.HUE_RED && f3 < 1.0f) {
            this.w = -1;
        }
        boolean z4 = false;
        if (this.b0 || (this.J && (z || this.H != f3))) {
            float fSignum = Math.signum(this.H - f3);
            long nanoTime2 = getNanoTime();
            MotionInterpolator motionInterpolator = this.s;
            float f4 = !b2.A(motionInterpolator) ? (((nanoTime2 - this.G) * fSignum) * 1.0E-9f) / this.D : 0.0f;
            float f5 = this.F + f4;
            if (this.I) {
                f5 = this.H;
            }
            if (fSignum > qf.HUE_RED) {
                f = this.H;
                if (f5 < f) {
                    if (fSignum <= qf.HUE_RED) {
                        f = this.H;
                        if (f5 <= f) {
                            f5 = f;
                            this.J = false;
                            z2 = true;
                        }
                    }
                    z2 = false;
                } else {
                    f5 = f;
                    this.J = false;
                    z2 = true;
                }
            } else {
                if (fSignum <= qf.HUE_RED) {
                    f = this.H;
                    if (f5 <= f) {
                        f5 = f;
                        this.J = false;
                        z2 = true;
                    }
                }
                z2 = false;
            }
            this.F = f5;
            this.E = f5;
            this.G = nanoTime2;
            if (motionInterpolator == null || z2) {
                this.u = f4;
            } else {
                if (this.N) {
                    float interpolation2 = motionInterpolator.getInterpolation((nanoTime2 - this.C) * 1.0E-9f);
                    MotionInterpolator motionInterpolator2 = this.s;
                    StopLogic stopLogic = this.O;
                    c = motionInterpolator2 == stopLogic ? stopLogic.isStopped() ? (char) 2 : (char) 1 : (char) 0;
                    this.F = interpolation2;
                    this.G = nanoTime2;
                    MotionInterpolator motionInterpolator3 = this.s;
                    if (b2.A(motionInterpolator3)) {
                        float velocity = motionInterpolator3.getVelocity();
                        this.u = velocity;
                        if (Math.abs(velocity) * this.D <= 1.0E-5f && c == 2) {
                            this.J = false;
                        }
                        if (velocity > qf.HUE_RED && interpolation2 >= 1.0f) {
                            this.F = 1.0f;
                            this.J = false;
                            interpolation2 = 1.0f;
                        }
                        if (velocity >= qf.HUE_RED || interpolation2 > qf.HUE_RED) {
                            f5 = interpolation2;
                        } else {
                            this.F = qf.HUE_RED;
                            this.J = false;
                            f5 = 0.0f;
                        }
                    } else {
                        f5 = interpolation2;
                    }
                } else {
                    float interpolation3 = motionInterpolator.getInterpolation(f5);
                    MotionInterpolator motionInterpolator4 = this.s;
                    if (b2.A(motionInterpolator4)) {
                        this.u = motionInterpolator4.getVelocity();
                    } else {
                        this.u = ((motionInterpolator4.getInterpolation(f5 + f4) - interpolation3) * fSignum) / f4;
                    }
                    f5 = interpolation3;
                }
                if (Math.abs(this.u) > 1.0E-5f) {
                    setState(v11.MOVING);
                }
                if (c != 1) {
                    if (fSignum > qf.HUE_RED) {
                        f2 = this.H;
                        if (f5 < f2) {
                            f5 = f2;
                            this.J = false;
                        } else if (fSignum <= qf.HUE_RED) {
                            f2 = this.H;
                            if (f5 <= f2) {
                                f5 = f2;
                                this.J = false;
                            }
                        }
                    } else if (fSignum <= qf.HUE_RED) {
                        f2 = this.H;
                        if (f5 <= f2) {
                            f5 = f2;
                            this.J = false;
                        }
                    }
                    if (f5 < 1.0f || f5 <= qf.HUE_RED) {
                        this.J = false;
                        setState(v11.FINISHED);
                    }
                }
                childCount = getChildCount();
                this.b0 = false;
                nanoTime = getNanoTime();
                this.r0 = f5;
                interpolator = this.t;
                if (interpolator == null) {
                    interpolation = f5;
                } else {
                    interpolation = interpolator.getInterpolation(f5);
                }
                interpolator2 = this.t;
                if (interpolator2 != null) {
                    float interpolation4 = interpolator2.getInterpolation((fSignum / this.D) + f5);
                    this.u = interpolation4;
                    this.u = interpolation4 - this.t.getInterpolation(f5);
                }
                for (i = 0; i < childCount; i++) {
                    childAt = getChildAt(i);
                    motionController = (MotionController) this.B.get(childAt);
                    if (motionController != null) {
                        this.b0 |= motionController.f(childAt, interpolation, nanoTime, this.s0);
                    }
                }
                boolean z5 = (fSignum <= qf.HUE_RED && f5 >= this.H) || (fSignum <= qf.HUE_RED && f5 <= this.H);
                if (!this.b0 && !this.J && z5) {
                    setState(v11.FINISHED);
                }
                if (this.mMeasureDuringTransition) {
                    requestLayout();
                }
                this.b0 = (!z5) | this.b0;
                if (f5 <= qf.HUE_RED && (i4 = this.v) != -1 && this.w != i4) {
                    this.w = i4;
                    this.r.getConstraintSet(i4).applyCustomAttributes(this);
                    setState(v11.FINISHED);
                    z4 = true;
                }
                if (f5 >= 1.0d) {
                    i2 = this.w;
                    i3 = this.x;
                    if (i2 != i3) {
                        this.w = i3;
                        this.r.getConstraintSet(i3).applyCustomAttributes(this);
                        setState(v11.FINISHED);
                        z4 = true;
                    }
                }
                if (!this.b0 || this.J) {
                    invalidate();
                } else if ((fSignum > qf.HUE_RED && f5 == 1.0f) || (fSignum < qf.HUE_RED && f5 == qf.HUE_RED)) {
                    setState(v11.FINISHED);
                }
                if (!this.b0 && !this.J && ((fSignum > qf.HUE_RED && f5 == 1.0f) || (fSignum < qf.HUE_RED && f5 == qf.HUE_RED))) {
                    o();
                }
            }
            c = 0;
            if (Math.abs(this.u) > 1.0E-5f) {
                setState(v11.MOVING);
            }
            if (c != 1) {
                if (fSignum > qf.HUE_RED) {
                    f2 = this.H;
                    if (f5 < f2) {
                        f5 = f2;
                        this.J = false;
                    } else if (fSignum <= qf.HUE_RED) {
                        f2 = this.H;
                        if (f5 <= f2) {
                            f5 = f2;
                            this.J = false;
                        }
                    }
                } else if (fSignum <= qf.HUE_RED) {
                    f2 = this.H;
                    if (f5 <= f2) {
                        f5 = f2;
                        this.J = false;
                    }
                }
                if (f5 < 1.0f) {
                    this.J = false;
                    setState(v11.FINISHED);
                } else {
                    this.J = false;
                    setState(v11.FINISHED);
                }
            }
            childCount = getChildCount();
            this.b0 = false;
            nanoTime = getNanoTime();
            this.r0 = f5;
            interpolator = this.t;
            if (interpolator == null) {
                interpolation = f5;
            } else {
                interpolation = interpolator.getInterpolation(f5);
            }
            interpolator2 = this.t;
            if (interpolator2 != null) {
                float interpolation5 = interpolator2.getInterpolation((fSignum / this.D) + f5);
                this.u = interpolation5;
                this.u = interpolation5 - this.t.getInterpolation(f5);
            }
            while (i < childCount) {
                childAt = getChildAt(i);
                motionController = (MotionController) this.B.get(childAt);
                if (motionController != null) {
                    this.b0 |= motionController.f(childAt, interpolation, nanoTime, this.s0);
                }
            }
            if (fSignum <= qf.HUE_RED) {
            }
            if (!this.b0) {
                setState(v11.FINISHED);
            }
            if (this.mMeasureDuringTransition) {
                requestLayout();
            }
            this.b0 = (!z5) | this.b0;
            if (f5 <= qf.HUE_RED) {
                this.w = i4;
                this.r.getConstraintSet(i4).applyCustomAttributes(this);
                setState(v11.FINISHED);
                z4 = true;
            }
            if (f5 >= 1.0d) {
                i2 = this.w;
                i3 = this.x;
                if (i2 != i3) {
                    this.w = i3;
                    this.r.getConstraintSet(i3).applyCustomAttributes(this);
                    setState(v11.FINISHED);
                    z4 = true;
                }
            }
            if (this.b0) {
                invalidate();
            } else {
                invalidate();
            }
            if (!this.b0) {
                o();
            }
        }
        float f6 = this.F;
        if (f6 < 1.0f) {
            if (f6 <= qf.HUE_RED) {
                int i5 = this.w;
                int i6 = this.v;
                z3 = i5 == i6 ? z4 : true;
                this.w = i6;
            }
            this.I0 |= z4;
            if (z4 && !this.t0) {
                requestLayout();
            }
            this.E = this.F;
        }
        int i7 = this.w;
        int i8 = this.x;
        z3 = i7 == i8 ? z4 : true;
        this.w = i8;
        z4 = z3;
        this.I0 |= z4;
        if (z4) {
            requestLayout();
        }
        this.E = this.F;
    }

    public void jumpToState(int i) {
        if (!isAttachedToWindow()) {
            this.w = i;
        }
        if (this.v == i) {
            setProgress(qf.HUE_RED);
        } else if (this.x == i) {
            setProgress(1.0f);
        } else {
            setTransition(i, i);
        }
    }

    public final void k() {
        CopyOnWriteArrayList copyOnWriteArrayList;
        if ((this.K == null && ((copyOnWriteArrayList = this.f0) == null || copyOnWriteArrayList.isEmpty())) || this.k0 == this.E) {
            return;
        }
        if (this.j0 != -1) {
            TransitionListener transitionListener = this.K;
            if (transitionListener != null) {
                transitionListener.onTransitionStarted(this, this.v, this.x);
            }
            CopyOnWriteArrayList copyOnWriteArrayList2 = this.f0;
            if (copyOnWriteArrayList2 != null) {
                Iterator it = copyOnWriteArrayList2.iterator();
                while (it.hasNext()) {
                    ((TransitionListener) it.next()).onTransitionStarted(this, this.v, this.x);
                }
            }
        }
        this.j0 = -1;
        float f = this.E;
        this.k0 = f;
        TransitionListener transitionListener2 = this.K;
        if (transitionListener2 != null) {
            transitionListener2.onTransitionChange(this, this.v, this.x, f);
        }
        CopyOnWriteArrayList copyOnWriteArrayList3 = this.f0;
        if (copyOnWriteArrayList3 != null) {
            Iterator it2 = copyOnWriteArrayList3.iterator();
            while (it2.hasNext()) {
                ((TransitionListener) it2.next()).onTransitionChange(this, this.v, this.x, this.E);
            }
        }
    }

    public final void l(int i, float f, float f2, float f3, float[] fArr) {
        View viewById = getViewById(i);
        MotionController motionController = (MotionController) this.B.get(viewById);
        if (motionController != null) {
            motionController.d(f, f2, f3, fArr);
            viewById.getY();
        } else {
            Log.w("MotionLayout", "WARNING could not find view id " + (viewById == null ? b2.j(i, "") : viewById.getContext().getResources().getResourceName(i)));
        }
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout
    public final void loadLayoutDescription(int i) {
        MotionScene.Transition transition;
        if (i == 0) {
            this.r = null;
            return;
        }
        try {
            MotionScene motionScene = new MotionScene(getContext(), this, i);
            this.r = motionScene;
            int i2 = -1;
            if (this.w == -1) {
                this.w = motionScene.f();
                this.v = this.r.f();
                MotionScene.Transition transition2 = this.r.c;
                if (transition2 != null) {
                    i2 = transition2.c;
                }
                this.x = i2;
            }
            if (!isAttachedToWindow()) {
                this.r = null;
                return;
            }
            try {
                Display display = getDisplay();
                byte b = 0;
                this.D0 = display == null ? 0 : display.getRotation();
                MotionScene motionScene2 = this.r;
                if (motionScene2 != null) {
                    ConstraintSet constraintSet = motionScene2.getConstraintSet(this.w);
                    this.r.l(this);
                    ArrayList arrayList = this.e0;
                    if (arrayList != null) {
                        int size = arrayList.size();
                        int i3 = 0;
                        while (i3 < size) {
                            Object obj = arrayList.get(i3);
                            i3++;
                            ((MotionHelper) obj).onFinishedMotionScene(this);
                        }
                    }
                    if (constraintSet != null) {
                        constraintSet.applyTo(this);
                    }
                    this.v = this.w;
                }
                o();
                u11 u11Var = this.u0;
                if (u11Var != null) {
                    if (this.F0) {
                        post(new r11(this, b));
                        return;
                    } else {
                        u11Var.a();
                        return;
                    }
                }
                MotionScene motionScene3 = this.r;
                if (motionScene3 == null || (transition = motionScene3.c) == null || transition.getAutoTransition() != 4) {
                    return;
                }
                transitionToEnd();
                setState(v11.SETUP);
                setState(v11.MOVING);
            } catch (Exception e) {
                throw new IllegalArgumentException("unable to parse MotionScene file", e);
            }
        } catch (Exception e2) {
            throw new IllegalArgumentException("unable to parse MotionScene file", e2);
        }
    }

    public final boolean m(float f, float f2, View view, MotionEvent motionEvent) {
        boolean z;
        boolean zOnTouchEvent;
        if (!(view instanceof ViewGroup)) {
            z = false;
            break;
        }
        ViewGroup viewGroup = (ViewGroup) view;
        int childCount = viewGroup.getChildCount() - 1;
        while (true) {
            if (childCount < 0) {
                z = false;
                break;
            }
            View childAt = viewGroup.getChildAt(childCount);
            if (m((childAt.getLeft() + f) - view.getScrollX(), (childAt.getTop() + f2) - view.getScrollY(), childAt, motionEvent)) {
                z = true;
                break;
            }
            childCount--;
        }
        if (!z) {
            float right = (view.getRight() + f) - view.getLeft();
            float bottom = (view.getBottom() + f2) - view.getTop();
            RectF rectF = this.J0;
            rectF.set(f, f2, right, bottom);
            if (motionEvent.getAction() != 0 || rectF.contains(motionEvent.getX(), motionEvent.getY())) {
                float f3 = -f;
                float f4 = -f2;
                Matrix matrix = view.getMatrix();
                if (matrix.isIdentity()) {
                    motionEvent.offsetLocation(f3, f4);
                    zOnTouchEvent = view.onTouchEvent(motionEvent);
                    motionEvent.offsetLocation(-f3, -f4);
                } else {
                    MotionEvent motionEventObtain = MotionEvent.obtain(motionEvent);
                    motionEventObtain.offsetLocation(f3, f4);
                    Matrix matrix2 = this.L0;
                    if (matrix2 == null) {
                        matrix2 = new Matrix();
                        this.L0 = matrix2;
                    }
                    matrix.invert(matrix2);
                    motionEventObtain.transform(this.L0);
                    zOnTouchEvent = view.onTouchEvent(motionEventObtain);
                    motionEventObtain.recycle();
                }
                if (zOnTouchEvent) {
                    return true;
                }
            }
        }
        return z;
    }

    public final void n(AttributeSet attributeSet) {
        MotionScene motionScene;
        IS_IN_EDIT_MODE = isInEditMode();
        int i = 0;
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = getContext().obtainStyledAttributes(attributeSet, gi1.MotionLayout);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            boolean z = true;
            for (int i2 = 0; i2 < indexCount; i2++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i2);
                if (index == gi1.MotionLayout_layoutDescription) {
                    this.r = new MotionScene(getContext(), this, typedArrayObtainStyledAttributes.getResourceId(index, -1));
                } else if (index == gi1.MotionLayout_currentState) {
                    this.w = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                } else if (index == gi1.MotionLayout_motionProgress) {
                    this.H = typedArrayObtainStyledAttributes.getFloat(index, qf.HUE_RED);
                    this.J = true;
                } else if (index == gi1.MotionLayout_applyMotionScene) {
                    z = typedArrayObtainStyledAttributes.getBoolean(index, z);
                } else if (index == gi1.MotionLayout_showPaths) {
                    if (this.L == 0) {
                        this.L = typedArrayObtainStyledAttributes.getBoolean(index, false) ? 2 : 0;
                    }
                } else if (index == gi1.MotionLayout_motionDebug) {
                    this.L = typedArrayObtainStyledAttributes.getInt(index, 0);
                }
            }
            typedArrayObtainStyledAttributes.recycle();
            if (this.r == null) {
                Log.e("MotionLayout", "WARNING NO app:layoutDescription tag");
            }
            if (!z) {
                this.r = null;
            }
        }
        if (this.L != 0) {
            MotionScene motionScene2 = this.r;
            if (motionScene2 == null) {
                Log.e("MotionLayout", "CHECK: motion scene not set! set \"app:layoutDescription=\"@xml/file\"");
            } else {
                int iF = motionScene2.f();
                MotionScene motionScene3 = this.r;
                ConstraintSet constraintSet = motionScene3.getConstraintSet(motionScene3.f());
                String name = Debug.getName(getContext(), iF);
                int childCount = getChildCount();
                for (int i3 = 0; i3 < childCount; i3++) {
                    View childAt = getChildAt(i3);
                    int id = childAt.getId();
                    if (id == -1) {
                        StringBuilder sbV = b2.v("CHECK: ", name, " ALL VIEWS SHOULD HAVE ID's ");
                        sbV.append(childAt.getClass().getName());
                        sbV.append(" does not!");
                        Log.w("MotionLayout", sbV.toString());
                    }
                    if (constraintSet.getConstraint(id) == null) {
                        StringBuilder sbV2 = b2.v("CHECK: ", name, " NO CONSTRAINTS for ");
                        sbV2.append(Debug.getName(childAt));
                        Log.w("MotionLayout", sbV2.toString());
                    }
                }
                int[] knownIds = constraintSet.getKnownIds();
                for (int i4 = 0; i4 < knownIds.length; i4++) {
                    int i5 = knownIds[i4];
                    String name2 = Debug.getName(getContext(), i5);
                    if (findViewById(knownIds[i4]) == null) {
                        Log.w("MotionLayout", "CHECK: " + name + " NO View matches id " + name2);
                    }
                    if (constraintSet.getHeight(i5) == -1) {
                        Log.w("MotionLayout", "CHECK: " + name + "(" + name2 + ") no LAYOUT_HEIGHT");
                    }
                    if (constraintSet.getWidth(i5) == -1) {
                        Log.w("MotionLayout", "CHECK: " + name + "(" + name2 + ") no LAYOUT_HEIGHT");
                    }
                }
                SparseIntArray sparseIntArray = new SparseIntArray();
                SparseIntArray sparseIntArray2 = new SparseIntArray();
                ArrayList<MotionScene.Transition> definedTransitions = this.r.getDefinedTransitions();
                int size = definedTransitions.size();
                while (i < size) {
                    MotionScene.Transition transition = definedTransitions.get(i);
                    i++;
                    MotionScene.Transition transition2 = transition;
                    if (transition2 == this.r.c) {
                        Log.v("MotionLayout", "CHECK: CURRENT");
                    }
                    if (transition2.getStartConstraintSetId() == transition2.getEndConstraintSetId()) {
                        Log.e("MotionLayout", "CHECK: start and end constraint set should not be the same!");
                    }
                    int startConstraintSetId = transition2.getStartConstraintSetId();
                    int endConstraintSetId = transition2.getEndConstraintSetId();
                    String name3 = Debug.getName(getContext(), startConstraintSetId);
                    String name4 = Debug.getName(getContext(), endConstraintSetId);
                    if (sparseIntArray.get(startConstraintSetId) == endConstraintSetId) {
                        Log.e("MotionLayout", "CHECK: two transitions with the same start and end " + name3 + "->" + name4);
                    }
                    if (sparseIntArray2.get(endConstraintSetId) == startConstraintSetId) {
                        Log.e("MotionLayout", "CHECK: you can't have reverse transitions" + name3 + "->" + name4);
                    }
                    sparseIntArray.put(startConstraintSetId, endConstraintSetId);
                    sparseIntArray2.put(endConstraintSetId, startConstraintSetId);
                    if (this.r.getConstraintSet(startConstraintSetId) == null) {
                        Log.e("MotionLayout", " no such constraintSetStart " + name3);
                    }
                    if (this.r.getConstraintSet(endConstraintSetId) == null) {
                        Log.e("MotionLayout", " no such constraintSetEnd " + name3);
                    }
                }
            }
        }
        if (this.w != -1 || (motionScene = this.r) == null) {
            return;
        }
        this.w = motionScene.f();
        this.v = this.r.f();
        MotionScene.Transition transition3 = this.r.c;
        this.x = transition3 != null ? transition3.c : -1;
    }

    public final void o() {
        MotionScene.Transition transition;
        c cVar;
        View viewFindViewById;
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            return;
        }
        if (motionScene.a(this, this.w)) {
            requestLayout();
            return;
        }
        int i = this.w;
        if (i != -1) {
            this.r.addOnClickListeners(this, i);
        }
        if (!this.r.m() || (transition = this.r.c) == null || (cVar = transition.l) == null) {
            return;
        }
        MotionLayout motionLayout = cVar.r;
        int i2 = cVar.d;
        if (i2 != -1) {
            viewFindViewById = motionLayout.findViewById(i2);
            if (viewFindViewById == null) {
                Log.e("TouchResponse", "cannot find TouchAnchorId @id/" + Debug.getName(motionLayout.getContext(), cVar.d));
            }
        } else {
            viewFindViewById = null;
        }
        if (viewFindViewById instanceof NestedScrollView) {
            NestedScrollView nestedScrollView = (NestedScrollView) viewFindViewById;
            nestedScrollView.setOnTouchListener(new hf((byte) 2));
            nestedScrollView.setOnScrollChangeListener(new a42());
        }
    }

    public MotionTracker obtainVelocityTracker() {
        VelocityTracker velocityTrackerObtain = VelocityTracker.obtain();
        b bVar = b.b;
        bVar.a = velocityTrackerObtain;
        return bVar;
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        MotionScene.Transition transition;
        int i;
        super.onAttachedToWindow();
        Display display = getDisplay();
        if (display != null) {
            this.D0 = display.getRotation();
        }
        MotionScene motionScene = this.r;
        if (motionScene != null && (i = this.w) != -1) {
            ConstraintSet constraintSet = motionScene.getConstraintSet(i);
            this.r.l(this);
            ArrayList arrayList = this.e0;
            if (arrayList != null) {
                int size = arrayList.size();
                int i2 = 0;
                while (i2 < size) {
                    Object obj = arrayList.get(i2);
                    i2++;
                    ((MotionHelper) obj).onFinishedMotionScene(this);
                }
            }
            if (constraintSet != null) {
                constraintSet.applyTo(this);
            }
            this.v = this.w;
        }
        o();
        u11 u11Var = this.u0;
        if (u11Var != null) {
            if (this.F0) {
                post(new r11(this, (byte) 2));
                return;
            } else {
                u11Var.a();
                return;
            }
        }
        MotionScene motionScene2 = this.r;
        if (motionScene2 == null || (transition = motionScene2.c) == null || transition.getAutoTransition() != 4) {
            return;
        }
        transitionToEnd();
        setState(v11.SETUP);
        setState(v11.MOVING);
    }

    /* JADX WARN: Code duplicated, block: B:122:0x00fe A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:125:0x00eb A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:63:0x00f1  */
    /* JADX WARN: Code duplicated, block: B:68:0x0109  */
    /* JADX WARN: Code duplicated, block: B:69:0x0117  */
    /* JADX WARN: Code duplicated, block: B:72:0x011c  */
    @Override // android.view.ViewGroup
    public final boolean onInterceptTouchEvent(MotionEvent motionEvent) {
        boolean z;
        c touchResponse;
        int i;
        RectF rectFB;
        MotionScene motionScene = this.r;
        if (motionScene == null || !this.A) {
            return false;
        }
        ViewTransitionController viewTransitionController = motionScene.r;
        if (viewTransitionController != null) {
            ArrayList arrayList = viewTransitionController.b;
            MotionLayout motionLayout = viewTransitionController.a;
            int currentState = motionLayout.getCurrentState();
            if (currentState == -1) {
                z = false;
            } else {
                if (viewTransitionController.c == null) {
                    viewTransitionController.c = new HashSet();
                    int size = arrayList.size();
                    int i2 = 0;
                    while (i2 < size) {
                        Object obj = arrayList.get(i2);
                        i2++;
                        ViewTransition viewTransition = (ViewTransition) obj;
                        int childCount = motionLayout.getChildCount();
                        for (int i3 = 0; i3 < childCount; i3++) {
                            View childAt = motionLayout.getChildAt(i3);
                            if (viewTransition.c(childAt)) {
                                childAt.getId();
                                viewTransitionController.c.add(childAt);
                            }
                        }
                    }
                }
                float x = motionEvent.getX();
                float y = motionEvent.getY();
                Rect rect = new Rect();
                int action = motionEvent.getAction();
                ArrayList arrayList2 = viewTransitionController.e;
                int i4 = 1;
                int i5 = 2;
                if (arrayList2 != null && !arrayList2.isEmpty()) {
                    ArrayList arrayList3 = viewTransitionController.e;
                    int size2 = arrayList3.size();
                    int i6 = 0;
                    while (i6 < size2) {
                        Object obj2 = arrayList3.get(i6);
                        i6++;
                        md2 md2Var = (md2) obj2;
                        Rect rect2 = md2Var.l;
                        if (action != i4) {
                            if (action == i5) {
                                md2Var.c.getView().getHitRect(rect2);
                                if (!rect2.contains((int) x, (int) y) && !md2Var.h) {
                                    md2Var.b();
                                }
                            }
                        } else if (!md2Var.h) {
                            md2Var.b();
                        }
                        i4 = 1;
                        i5 = 2;
                    }
                }
                z = false;
                if (action == 0 || action == 1) {
                    ConstraintSet constraintSet = motionLayout.getConstraintSet(currentState);
                    int size3 = arrayList.size();
                    int i7 = 0;
                    while (i7 < size3) {
                        Object obj3 = arrayList.get(i7);
                        i7++;
                        ViewTransition viewTransition2 = (ViewTransition) obj3;
                        int i8 = viewTransition2.b;
                        if (i8 != 1) {
                            if (i8 == 2) {
                                if (action == 1) {
                                }
                            } else if (i8 == 3 && action == 0) {
                            }
                            for (View view : viewTransitionController.c) {
                                if (!viewTransition2.c(view)) {
                                    view.getHitRect(rect);
                                    if (rect.contains((int) x, (int) y)) {
                                        viewTransition2.a(viewTransitionController, viewTransitionController.a, currentState, constraintSet, view);
                                    }
                                }
                            }
                        } else if (action == 0) {
                            while (r15.hasNext()) {
                                if (!viewTransition2.c(view)) {
                                    view.getHitRect(rect);
                                    if (rect.contains((int) x, (int) y)) {
                                        viewTransition2.a(viewTransitionController, viewTransitionController.a, currentState, constraintSet, view);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        } else {
            z = false;
        }
        MotionScene.Transition transition = this.r.c;
        if (transition == null || !transition.isEnabled() || (touchResponse = transition.getTouchResponse()) == null) {
            return z;
        }
        if ((motionEvent.getAction() == 0 && (rectFB = touchResponse.b(this, new RectF())) != null && !rectFB.contains(motionEvent.getX(), motionEvent.getY())) || (i = touchResponse.e) == -1) {
            return z;
        }
        View view2 = this.K0;
        if (view2 == null || view2.getId() != i) {
            this.K0 = findViewById(i);
        }
        View view3 = this.K0;
        if (view3 == null) {
            return z;
        }
        float left = view3.getLeft();
        float top = this.K0.getTop();
        float right = this.K0.getRight();
        float bottom = this.K0.getBottom();
        RectF rectF = this.J0;
        rectF.set(left, top, right, bottom);
        return (!rectF.contains(motionEvent.getX(), motionEvent.getY()) || m((float) this.K0.getLeft(), (float) this.K0.getTop(), this.K0, motionEvent)) ? z : onTouchEvent(motionEvent);
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.ViewGroup, android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
        this.t0 = true;
        try {
            if (this.r == null) {
                super.onLayout(z, i, i2, i3, i4);
                return;
            }
            int i5 = i3 - i;
            int i6 = i4 - i2;
            if (this.R != i5 || this.S != i6) {
                rebuildScene();
                j(true);
            }
            this.R = i5;
            this.S = i6;
        } finally {
            this.t0 = false;
        }
    }

    /* JADX WARN: Code duplicated, block: B:59:0x0100 A[PHI: r11
  0x0100: PHI (r11v4 float) = (r11v1 float), (r11v5 float) binds: [B:63:0x010a, B:57:0x00fd] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:60:0x0102  */
    /* JADX WARN: Code duplicated, block: B:62:0x0106  */
    /* JADX WARN: Code duplicated, block: B:77:0x012f  */
    /* JADX WARN: Code duplicated, block: B:79:0x0133  */
    /* JADX WARN: Code duplicated, block: B:81:0x0139  */
    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        boolean z;
        float f;
        float f2;
        if (this.r == null) {
            super.onMeasure(i, i2);
            return;
        }
        boolean z2 = true;
        boolean z3 = (this.y == i && this.z == i2) ? false : true;
        if (this.I0) {
            this.I0 = false;
            o();
            p();
            z3 = true;
        }
        if (this.mDirtyHierarchy) {
            z3 = true;
        }
        this.y = i;
        this.z = i2;
        int iF = this.r.f();
        MotionScene.Transition transition = this.r.c;
        int i3 = transition == null ? -1 : transition.c;
        a aVar = this.H0;
        if ((!z3 && iF == aVar.e && i3 == aVar.f) || this.v == -1) {
            if (z3) {
                super.onMeasure(i, i2);
            }
            z = true;
        } else {
            super.onMeasure(i, i2);
            aVar.e(this.r.getConstraintSet(iF), this.r.getConstraintSet(i3));
            aVar.f();
            aVar.e = iF;
            aVar.f = i3;
            z = false;
        }
        if (this.mMeasureDuringTransition || z) {
            int paddingBottom = getPaddingBottom() + getPaddingTop();
            int width = this.mLayoutWidget.getWidth() + getPaddingRight() + getPaddingLeft();
            int height = this.mLayoutWidget.getHeight() + paddingBottom;
            int i4 = this.p0;
            if (i4 == Integer.MIN_VALUE || i4 == 0) {
                int i5 = this.l0;
                width = (int) ((this.r0 * (this.n0 - i5)) + i5);
                requestLayout();
            }
            int i6 = this.q0;
            if (i6 == Integer.MIN_VALUE || i6 == 0) {
                int i7 = this.m0;
                height = (int) ((this.r0 * (this.o0 - i7)) + i7);
                requestLayout();
            }
            setMeasuredDimension(width, height);
        }
        float fSignum = Math.signum(this.H - this.F);
        long nanoTime = getNanoTime();
        MotionInterpolator motionInterpolator = this.s;
        float interpolation = this.F + (!(motionInterpolator instanceof StopLogic) ? (((nanoTime - this.G) * fSignum) * 1.0E-9f) / this.D : 0.0f);
        if (this.I) {
            interpolation = this.H;
        }
        if (fSignum > qf.HUE_RED) {
            f = this.H;
            if (interpolation < f) {
                if (fSignum <= qf.HUE_RED) {
                    f = this.H;
                    if (interpolation <= f) {
                        interpolation = f;
                    }
                }
                z2 = false;
            } else {
                interpolation = f;
            }
        } else {
            if (fSignum <= qf.HUE_RED) {
                f = this.H;
                if (interpolation <= f) {
                    interpolation = f;
                }
            }
            z2 = false;
        }
        if (motionInterpolator != null && !z2) {
            interpolation = this.N ? motionInterpolator.getInterpolation((nanoTime - this.C) * 1.0E-9f) : motionInterpolator.getInterpolation(interpolation);
        }
        if (fSignum > qf.HUE_RED) {
            float f3 = this.H;
            if (interpolation >= f3) {
                interpolation = f3;
            } else if (fSignum <= qf.HUE_RED) {
                f2 = this.H;
                if (interpolation <= f2) {
                    interpolation = f2;
                }
            }
        } else if (fSignum <= qf.HUE_RED) {
            f2 = this.H;
            if (interpolation <= f2) {
                interpolation = f2;
            }
        }
        this.r0 = interpolation;
        int childCount = getChildCount();
        long nanoTime2 = getNanoTime();
        Interpolator interpolator = this.t;
        if (interpolator != null) {
            interpolation = interpolator.getInterpolation(interpolation);
        }
        float f4 = interpolation;
        for (int i8 = 0; i8 < childCount; i8++) {
            View childAt = getChildAt(i8);
            MotionController motionController = (MotionController) this.B.get(childAt);
            if (motionController != null) {
                motionController.f(childAt, f4, nanoTime2, this.s0);
            }
        }
        if (this.mMeasureDuringTransition) {
            requestLayout();
        }
    }

    @Override // android.view.ViewGroup, android.view.ViewParent
    public final boolean onNestedFling(View view, float f, float f2, boolean z) {
        return false;
    }

    @Override // android.view.ViewGroup, android.view.ViewParent
    public final boolean onNestedPreFling(View view, float f, float f2) {
        return false;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // defpackage.i61
    public void onNestedPreScroll(View view, int i, int i2, int[] iArr, int i3) {
        MotionScene.Transition transition;
        float f;
        char c;
        c cVar;
        float f2;
        c cVar2;
        c cVar3;
        c touchResponse;
        int i4;
        MotionScene motionScene = this.r;
        if (motionScene == null || (transition = motionScene.c) == null || !transition.isEnabled()) {
            return;
        }
        int i5 = -1;
        if (!transition.isEnabled() || (touchResponse = transition.getTouchResponse()) == null || (i4 = touchResponse.e) == -1 || view.getId() == i4) {
            MotionScene.Transition transition2 = motionScene.c;
            if ((transition2 == null || (cVar3 = transition2.l) == null) ? false : cVar3.u) {
                c touchResponse2 = transition.getTouchResponse();
                if (touchResponse2 != null && (touchResponse2.w & 4) != 0) {
                    i5 = i2;
                }
                float f3 = this.E;
                if ((f3 == 1.0f || f3 == qf.HUE_RED) && view.canScrollVertically(i5)) {
                    return;
                }
            }
            if (transition.getTouchResponse() == null || (transition.getTouchResponse().w & 1) == 0) {
                f = 0.0f;
            } else {
                float f4 = i;
                float f5 = i2;
                MotionScene.Transition transition3 = motionScene.c;
                if (transition3 == null || (cVar2 = transition3.l) == null) {
                    f = 0.0f;
                    f2 = 0.0f;
                } else {
                    float[] fArr = cVar2.n;
                    f = 0.0f;
                    cVar2.r.l(cVar2.d, cVar2.r.getProgress(), cVar2.h, cVar2.g, fArr);
                    float f6 = cVar2.k;
                    if (f6 != qf.HUE_RED) {
                        if (fArr[0] == qf.HUE_RED) {
                            fArr[0] = 1.0E-7f;
                        }
                        f2 = (f4 * f6) / fArr[0];
                    } else {
                        if (fArr[1] == qf.HUE_RED) {
                            fArr[1] = 1.0E-7f;
                        }
                        f2 = (f5 * cVar2.l) / fArr[1];
                    }
                }
                float f7 = this.F;
                if ((f7 <= f && f2 < f) || (f7 >= 1.0f && f2 > f)) {
                    view.setNestedScrollingEnabled(false);
                    view.post(new h2(view, (byte) 13));
                    return;
                }
            }
            float f8 = this.E;
            long nanoTime = getNanoTime();
            float f9 = i;
            this.U = f9;
            float f10 = i2;
            this.V = f10;
            this.a0 = (float) ((nanoTime - this.W) * 1.0E-9d);
            this.W = nanoTime;
            MotionScene.Transition transition4 = motionScene.c;
            if (transition4 == null || (cVar = transition4.l) == null) {
                c = 1;
            } else {
                float[] fArr2 = cVar.n;
                MotionLayout motionLayout = cVar.r;
                float progress = motionLayout.getProgress();
                if (!cVar.m) {
                    cVar.m = true;
                    motionLayout.setProgress(progress);
                }
                c = 1;
                cVar.r.l(cVar.d, progress, cVar.h, cVar.g, fArr2);
                if (Math.abs((cVar.l * fArr2[1]) + (cVar.k * fArr2[0])) < 0.01d) {
                    fArr2[0] = 0.01f;
                    fArr2[1] = 0.01f;
                }
                float f11 = cVar.k;
                float fMax = Math.max(Math.min(progress + (f11 != f ? (f9 * f11) / fArr2[0] : (f10 * cVar.l) / fArr2[1]), 1.0f), f);
                if (fMax != motionLayout.getProgress()) {
                    motionLayout.setProgress(fMax);
                }
            }
            if (f8 != this.E) {
                iArr[0] = i;
                iArr[c] = i2;
            }
            j(false);
            if (iArr[0] == 0 && iArr[c] == 0) {
                return;
            }
            this.T = c;
        }
    }

    @Override // defpackage.j61
    public void onNestedScroll(View view, int i, int i2, int i3, int i4, int i5, int[] iArr) {
        if (this.T || i != 0 || i2 != 0) {
            iArr[0] = iArr[0] + i3;
            iArr[1] = iArr[1] + i4;
        }
        this.T = false;
    }

    @Override // defpackage.i61
    public void onNestedScrollAccepted(View view, View view2, int i, int i2) {
        this.W = getNanoTime();
        this.a0 = qf.HUE_RED;
        this.U = qf.HUE_RED;
        this.V = qf.HUE_RED;
    }

    @Override // android.view.View
    public final void onRtlPropertiesChanged(int i) {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            motionScene.setRtl(isRtl());
        }
    }

    @Override // defpackage.i61
    public boolean onStartNestedScroll(View view, View view2, int i, int i2) {
        MotionScene.Transition transition;
        MotionScene motionScene = this.r;
        return (motionScene == null || (transition = motionScene.c) == null || transition.getTouchResponse() == null || (this.r.c.getTouchResponse().w & 2) != 0) ? false : true;
    }

    @Override // defpackage.i61
    public void onStopNestedScroll(View view, int i) {
        c cVar;
        int i2;
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            float f = this.a0;
            float f2 = qf.HUE_RED;
            if (f == qf.HUE_RED) {
                return;
            }
            float f3 = this.U / f;
            float f4 = this.V / f;
            MotionScene.Transition transition = motionScene.c;
            if (transition == null || (cVar = transition.l) == null) {
                return;
            }
            float[] fArr = cVar.n;
            cVar.m = false;
            MotionLayout motionLayout = cVar.r;
            float progress = motionLayout.getProgress();
            cVar.r.l(cVar.d, progress, cVar.h, cVar.g, fArr);
            float f5 = cVar.k;
            float f6 = f5 != qf.HUE_RED ? (f3 * f5) / fArr[0] : (f4 * cVar.l) / fArr[1];
            if (!Float.isNaN(f6)) {
                progress += f6 / 3.0f;
            }
            if (progress == qf.HUE_RED || progress == 1.0f || (i2 = cVar.c) == 3) {
                return;
            }
            if (progress >= 0.5d) {
                f2 = 1.0f;
            }
            motionLayout.touchAnimateTo(i2, f2, f6);
        }
    }

    /* JADX WARN: Code duplicated, block: B:100:0x025e  */
    /* JADX WARN: Code duplicated, block: B:103:0x027c  */
    /* JADX WARN: Code duplicated, block: B:105:0x0280  */
    /* JADX WARN: Code duplicated, block: B:107:0x0284 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:108:0x0286  */
    /* JADX WARN: Code duplicated, block: B:109:0x0288  */
    /* JADX WARN: Code duplicated, block: B:112:0x02bf  */
    /* JADX WARN: Code duplicated, block: B:114:0x02cf  */
    /* JADX WARN: Code duplicated, block: B:116:0x02f8  */
    /* JADX WARN: Code duplicated, block: B:118:0x0329  */
    /* JADX WARN: Code duplicated, block: B:120:0x032e  */
    /* JADX WARN: Code duplicated, block: B:121:0x0365 A[PHI: r7 r8
  0x0365: PHI (r7v15 float) = (r7v8 float), (r7v29 float) binds: [B:119:0x032c, B:117:0x031e] A[DONT_GENERATE, DONT_INLINE]
  0x0365: PHI (r8v9 float) = (r8v4 float), (r8v14 float) binds: [B:119:0x032c, B:117:0x031e] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:123:0x037e  */
    /* JADX WARN: Code duplicated, block: B:124:0x0398  */
    /* JADX WARN: Code duplicated, block: B:127:0x03b8  */
    /* JADX WARN: Code duplicated, block: B:129:0x03c6  */
    /* JADX WARN: Code duplicated, block: B:132:0x03cc  */
    /* JADX WARN: Code duplicated, block: B:156:0x0424  */
    /* JADX WARN: Code duplicated, block: B:158:0x042a  */
    /* JADX WARN: Code duplicated, block: B:160:0x0430  */
    /* JADX WARN: Code duplicated, block: B:161:0x0437  */
    /* JADX WARN: Code duplicated, block: B:162:0x0448  */
    /* JADX WARN: Code duplicated, block: B:164:0x0458  */
    /* JADX WARN: Code duplicated, block: B:166:0x045b A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:168:0x045f  */
    /* JADX WARN: Code duplicated, block: B:170:0x047e  */
    /* JADX WARN: Code duplicated, block: B:172:0x0482  */
    /* JADX WARN: Code duplicated, block: B:174:0x048a  */
    /* JADX WARN: Code duplicated, block: B:177:0x0497  */
    /* JADX WARN: Code duplicated, block: B:178:0x04a3  */
    /* JADX WARN: Code duplicated, block: B:181:0x04da  */
    /* JADX WARN: Code duplicated, block: B:184:0x04e5  */
    /* JADX WARN: Code duplicated, block: B:185:0x04e9  */
    /* JADX WARN: Code duplicated, block: B:188:0x04fc  */
    /* JADX WARN: Code duplicated, block: B:191:0x0504  */
    /* JADX WARN: Code duplicated, block: B:194:0x0513  */
    /* JADX WARN: Code duplicated, block: B:196:0x0519  */
    /* JADX WARN: Code duplicated, block: B:198:0x051f A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:199:0x0521  */
    /* JADX WARN: Code duplicated, block: B:200:0x0523  */
    /* JADX WARN: Code duplicated, block: B:204:0x053e  */
    /* JADX WARN: Code duplicated, block: B:205:0x0544  */
    /* JADX WARN: Code duplicated, block: B:207:0x054d  */
    /* JADX WARN: Code duplicated, block: B:209:0x055e  */
    /* JADX WARN: Code duplicated, block: B:211:0x0579  */
    /* JADX WARN: Code duplicated, block: B:212:0x0585  */
    /* JADX WARN: Code duplicated, block: B:215:0x05ac  */
    /* JADX WARN: Code duplicated, block: B:216:0x05ae  */
    /* JADX WARN: Code duplicated, block: B:219:0x05b6  */
    /* JADX WARN: Code duplicated, block: B:221:0x05bc  */
    /* JADX WARN: Code duplicated, block: B:224:0x05c2  */
    /* JADX WARN: Code duplicated, block: B:248:0x060e  */
    /* JADX WARN: Code duplicated, block: B:250:0x0614  */
    /* JADX WARN: Code duplicated, block: B:252:0x061a  */
    /* JADX WARN: Code duplicated, block: B:253:0x0620  */
    /* JADX WARN: Code duplicated, block: B:256:0x0642  */
    /* JADX WARN: Code duplicated, block: B:260:0x0651  */
    /* JADX WARN: Code duplicated, block: B:56:0x0110  */
    /* JADX WARN: Code duplicated, block: B:59:0x0116  */
    /* JADX WARN: Code duplicated, block: B:61:0x011a  */
    /* JADX WARN: Code duplicated, block: B:65:0x0124  */
    /* JADX WARN: Code duplicated, block: B:67:0x0137  */
    /* JADX WARN: Code duplicated, block: B:69:0x0142  */
    /* JADX WARN: Code duplicated, block: B:71:0x0148 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:73:0x014c  */
    /* JADX WARN: Code duplicated, block: B:75:0x0164  */
    /* JADX WARN: Code duplicated, block: B:76:0x0191  */
    /* JADX WARN: Code duplicated, block: B:78:0x0195  */
    /* JADX WARN: Code duplicated, block: B:80:0x01ab  */
    /* JADX WARN: Code duplicated, block: B:81:0x01b3  */
    /* JADX WARN: Code duplicated, block: B:84:0x0217  */
    /* JADX WARN: Code duplicated, block: B:85:0x021a  */
    /* JADX WARN: Code duplicated, block: B:87:0x0220  */
    /* JADX WARN: Code duplicated, block: B:90:0x022b  */
    /* JADX WARN: Code duplicated, block: B:92:0x022f  */
    /* JADX WARN: Code duplicated, block: B:94:0x0237  */
    /* JADX WARN: Code duplicated, block: B:96:0x023f  */
    /* JADX WARN: Code duplicated, block: B:99:0x0246  */
    @Override // android.view.View
    public final boolean onTouchEvent(MotionEvent motionEvent) {
        MotionScene.Transition transition;
        MotionTracker motionTracker;
        int i;
        c cVar;
        float[] fArr;
        MotionTracker motionTracker2;
        MotionLayout motionLayout;
        int action;
        float fC;
        float fB;
        float progress;
        int i2;
        MotionLayout motionLayout2;
        char c;
        char c2;
        float f;
        float f2;
        float f3;
        float fAbs;
        float f4;
        int i3;
        float rawY;
        float rawX;
        float progress2;
        int i4;
        MotionLayout motionLayout3;
        char c3;
        char c4;
        float f5;
        float fMax;
        float progress3;
        boolean z;
        float fC2;
        float fB2;
        float f6;
        int[] iArr;
        int action2;
        float progress4;
        int i5;
        int i6;
        float right;
        float f7;
        int top;
        int bottom;
        int i7;
        float[] fArr2;
        int i8;
        int i9;
        float degrees;
        float f8;
        int i10;
        float width;
        float height;
        int i11;
        int i12;
        View viewFindViewById;
        float rawX2;
        float rawY2;
        double dAtan2;
        float fAtan2;
        float progress5;
        char c5;
        int i13;
        float fMax2;
        float progress6;
        boolean z2;
        MotionEvent motionEvent2;
        MotionScene motionScene = this.r;
        if (motionScene == null || !this.A || !motionScene.m()) {
            return super.onTouchEvent(motionEvent);
        }
        MotionScene.Transition transition2 = this.r.c;
        if (transition2 != null && !transition2.isEnabled()) {
            return super.onTouchEvent(motionEvent);
        }
        MotionScene motionScene2 = this.r;
        int currentState = getCurrentState();
        MotionLayout motionLayout4 = motionScene2.a;
        RectF rectF = new RectF();
        MotionTracker motionTrackerObtainVelocityTracker = motionScene2.p;
        if (motionTrackerObtainVelocityTracker == null) {
            motionTrackerObtainVelocityTracker = motionLayout4.obtainVelocityTracker();
            motionScene2.p = motionTrackerObtainVelocityTracker;
        }
        motionTrackerObtainVelocityTracker.a(motionEvent);
        if (currentState != -1) {
            int action3 = motionEvent.getAction();
            if (action3 == 0) {
                motionScene2.s = motionEvent.getRawX();
                motionScene2.t = motionEvent.getRawY();
                motionScene2.m = motionEvent;
                motionScene2.n = false;
                c cVar2 = motionScene2.c.l;
                if (cVar2 != null) {
                    RectF rectFA = cVar2.a(motionLayout4, rectF);
                    if (rectFA == null || rectFA.contains(motionScene2.m.getX(), motionScene2.m.getY())) {
                        RectF rectFB = motionScene2.c.l.b(motionLayout4, rectF);
                        if (rectFB == null || rectFB.contains(motionScene2.m.getX(), motionScene2.m.getY())) {
                            motionScene2.o = false;
                        } else {
                            motionScene2.o = true;
                        }
                        c cVar3 = motionScene2.c.l;
                        float f9 = motionScene2.s;
                        float f10 = motionScene2.t;
                        cVar3.p = f9;
                        cVar3.q = f10;
                    } else {
                        motionScene2.m = null;
                        motionScene2.n = true;
                    }
                }
            } else if (action3 == 2 && !motionScene2.n) {
                float rawY3 = motionEvent.getRawY() - motionScene2.t;
                float rawX3 = motionEvent.getRawX() - motionScene2.s;
                if ((rawX3 != 0.0d || rawY3 != 0.0d) && (motionEvent2 = motionScene2.m) != null) {
                    MotionScene.Transition transitionBestTransitionFor = motionScene2.bestTransitionFor(currentState, rawX3, rawY3, motionEvent2);
                    if (transitionBestTransitionFor != null) {
                        setTransition(transitionBestTransitionFor);
                        RectF rectFB2 = motionScene2.c.l.b(motionLayout4, rectF);
                        motionScene2.o = (rectFB2 == null || rectFB2.contains(motionScene2.m.getX(), motionScene2.m.getY())) ? false : true;
                        c cVar4 = motionScene2.c.l;
                        float f11 = motionScene2.s;
                        float f12 = motionScene2.t;
                        cVar4.p = f11;
                        cVar4.q = f12;
                        cVar4.m = false;
                    }
                    if (!motionScene2.n) {
                        transition = motionScene2.c;
                        if (transition != null) {
                            fArr = cVar.n;
                            if (!motionScene2.o) {
                                motionTracker2 = motionScene2.p;
                                motionLayout = cVar.r;
                                if (cVar.j) {
                                    iArr = cVar.o;
                                    motionTracker2.a(motionEvent);
                                    action2 = motionEvent.getAction();
                                    if (action2 == 0) {
                                        cVar.p = motionEvent.getRawX();
                                        cVar.q = motionEvent.getRawY();
                                        cVar.m = false;
                                    } else if (action2 == 1) {
                                        cVar.m = false;
                                        motionTracker2.d(16);
                                        float fC3 = motionTracker2.c();
                                        float fB3 = motionTracker2.b();
                                        progress4 = motionLayout.getProgress();
                                        float width2 = motionLayout.getWidth() / 2.0f;
                                        float height2 = motionLayout.getHeight() / 2.0f;
                                        i5 = cVar.i;
                                        if (i5 != -1) {
                                            View viewFindViewById2 = motionLayout.findViewById(i5);
                                            motionLayout.getLocationOnScreen(iArr);
                                            right = iArr[0] + ((viewFindViewById2.getRight() + viewFindViewById2.getLeft()) / 2.0f);
                                            f7 = iArr[1];
                                            top = viewFindViewById2.getTop();
                                            bottom = viewFindViewById2.getBottom();
                                        } else {
                                            i6 = cVar.d;
                                            if (i6 != -1) {
                                                View viewFindViewById3 = motionLayout.findViewById(((MotionController) motionLayout.B.get(motionLayout.findViewById(i6))).getAnimateRelativeTo());
                                                motionLayout.getLocationOnScreen(iArr);
                                                right = iArr[0] + ((viewFindViewById3.getRight() + viewFindViewById3.getLeft()) / 2.0f);
                                                f7 = iArr[1];
                                                top = viewFindViewById3.getTop();
                                                bottom = viewFindViewById3.getBottom();
                                            } else {
                                                float rawX4 = motionEvent.getRawX() - width2;
                                                float rawY4 = motionEvent.getRawY() - height2;
                                                double degrees2 = Math.toDegrees(Math.atan2(rawY4, rawX4));
                                                i7 = cVar.d;
                                                if (i7 != -1) {
                                                    fArr2 = fArr;
                                                    i8 = 3;
                                                    i9 = 6;
                                                    cVar.r.l(i7, progress4, cVar.h, cVar.g, fArr2);
                                                    fArr2[1] = (float) Math.toDegrees(fArr2[1]);
                                                } else {
                                                    fArr2 = fArr;
                                                    i8 = 3;
                                                    i9 = 6;
                                                    fArr2[1] = 360.0f;
                                                }
                                                degrees = ((float) (Math.toDegrees(Math.atan2(fB3 + rawY4, fC3 + rawX4)) - degrees2)) * 62.5f;
                                                if (Float.isNaN(degrees)) {
                                                    f8 = progress4;
                                                } else {
                                                    f8 = (((degrees * 3.0f) * cVar.v) / fArr2[1]) + progress4;
                                                }
                                                if (f8 == qf.HUE_RED) {
                                                    if (qf.HUE_RED < f8) {
                                                        motionLayout.setState(v11.FINISHED);
                                                    } else {
                                                        motionLayout.setState(v11.FINISHED);
                                                    }
                                                } else if (qf.HUE_RED < f8) {
                                                    motionLayout.setState(v11.FINISHED);
                                                } else {
                                                    motionLayout.setState(v11.FINISHED);
                                                }
                                            }
                                        }
                                        float f13 = right;
                                        height2 = ((bottom + top) / 2.0f) + f7;
                                        width2 = f13;
                                        float rawX5 = motionEvent.getRawX() - width2;
                                        float rawY5 = motionEvent.getRawY() - height2;
                                        double degrees3 = Math.toDegrees(Math.atan2(rawY5, rawX5));
                                        i7 = cVar.d;
                                        if (i7 != -1) {
                                            fArr2 = fArr;
                                            i8 = 3;
                                            i9 = 6;
                                            cVar.r.l(i7, progress4, cVar.h, cVar.g, fArr2);
                                            fArr2[1] = (float) Math.toDegrees(fArr2[1]);
                                        } else {
                                            fArr2 = fArr;
                                            i8 = 3;
                                            i9 = 6;
                                            fArr2[1] = 360.0f;
                                        }
                                        degrees = ((float) (Math.toDegrees(Math.atan2(fB3 + rawY5, fC3 + rawX5)) - degrees3)) * 62.5f;
                                        if (Float.isNaN(degrees)) {
                                            f8 = (((degrees * 3.0f) * cVar.v) / fArr2[1]) + progress4;
                                        } else {
                                            f8 = progress4;
                                        }
                                        if (f8 == qf.HUE_RED) {
                                            if (qf.HUE_RED < f8) {
                                                motionLayout.setState(v11.FINISHED);
                                            } else {
                                                motionLayout.setState(v11.FINISHED);
                                            }
                                        } else if (qf.HUE_RED < f8) {
                                            motionLayout.setState(v11.FINISHED);
                                        } else {
                                            motionLayout.setState(v11.FINISHED);
                                        }
                                    } else if (action2 == 2) {
                                        motionEvent.getRawY();
                                        motionEvent.getRawX();
                                        width = motionLayout.getWidth() / 2.0f;
                                        height = motionLayout.getHeight() / 2.0f;
                                        i11 = cVar.i;
                                        if (i11 != -1) {
                                            View viewFindViewById4 = motionLayout.findViewById(i11);
                                            motionLayout.getLocationOnScreen(iArr);
                                            float right2 = iArr[0] + ((viewFindViewById4.getRight() + viewFindViewById4.getLeft()) / 2.0f);
                                            height = ((viewFindViewById4.getBottom() + viewFindViewById4.getTop()) / 2.0f) + iArr[1];
                                            width = right2;
                                        } else {
                                            i12 = cVar.d;
                                            if (i12 != -1) {
                                                viewFindViewById = motionLayout.findViewById(((MotionController) motionLayout.B.get(motionLayout.findViewById(i12))).getAnimateRelativeTo());
                                                if (viewFindViewById == null) {
                                                    Log.e("TouchResponse", "could not find view to animate to");
                                                } else {
                                                    motionLayout.getLocationOnScreen(iArr);
                                                    width = iArr[0] + ((viewFindViewById.getRight() + viewFindViewById.getLeft()) / 2.0f);
                                                    height = ((viewFindViewById.getBottom() + viewFindViewById.getTop()) / 2.0f) + iArr[1];
                                                }
                                            }
                                        }
                                        rawX2 = motionEvent.getRawX() - width;
                                        rawY2 = motionEvent.getRawY() - height;
                                        float f14 = width;
                                        dAtan2 = Math.atan2(motionEvent.getRawY() - height, motionEvent.getRawX() - f14);
                                        fAtan2 = (float) (((dAtan2 - Math.atan2(cVar.q - height, cVar.p - f14)) * 180.0d) / 3.141592653589793d);
                                        if (fAtan2 > 330.0f) {
                                            fAtan2 -= 360.0f;
                                        } else if (fAtan2 < -330.0f) {
                                            fAtan2 += 360.0f;
                                        }
                                        if (Math.abs(fAtan2) <= 0.01d) {
                                            progress5 = motionLayout.getProgress();
                                            if (cVar.m) {
                                                c5 = 1;
                                            } else {
                                                c5 = 1;
                                                cVar.m = true;
                                                motionLayout.setProgress(progress5);
                                            }
                                            i13 = cVar.d;
                                            if (i13 != -1) {
                                                cVar.r.l(i13, progress5, cVar.h, cVar.g, fArr);
                                                fArr[c5] = (float) Math.toDegrees(fArr[c5]);
                                            } else {
                                                fArr[c5] = 360.0f;
                                            }
                                            fMax2 = Math.max(Math.min(((fAtan2 * cVar.v) / fArr[c5]) + progress5, 1.0f), qf.HUE_RED);
                                            progress6 = motionLayout.getProgress();
                                            if (fMax2 != progress6) {
                                                if (progress6 != qf.HUE_RED) {
                                                    if (progress6 == qf.HUE_RED) {
                                                        z2 = true;
                                                    } else {
                                                        z2 = false;
                                                    }
                                                    motionLayout.i(z2);
                                                } else {
                                                    if (progress6 == qf.HUE_RED) {
                                                        z2 = true;
                                                    } else {
                                                        z2 = false;
                                                    }
                                                    motionLayout.i(z2);
                                                }
                                                motionLayout.setProgress(fMax2);
                                                motionTracker2.d(1000);
                                                float fC4 = motionTracker2.c();
                                                double dB = motionTracker2.b();
                                                double d = fC4;
                                                motionLayout.u = (float) Math.toDegrees((float) ((Math.sin(Math.atan2(dB, d) - dAtan2) * Math.hypot(dB, d)) / Math.hypot(rawX2, rawY2)));
                                            } else {
                                                motionLayout.u = qf.HUE_RED;
                                            }
                                            cVar.p = motionEvent.getRawX();
                                            cVar.q = motionEvent.getRawY();
                                        } else {
                                            progress5 = motionLayout.getProgress();
                                            if (cVar.m) {
                                                c5 = 1;
                                                cVar.m = true;
                                                motionLayout.setProgress(progress5);
                                            } else {
                                                c5 = 1;
                                            }
                                            i13 = cVar.d;
                                            if (i13 != -1) {
                                                cVar.r.l(i13, progress5, cVar.h, cVar.g, fArr);
                                                fArr[c5] = (float) Math.toDegrees(fArr[c5]);
                                            } else {
                                                fArr[c5] = 360.0f;
                                            }
                                            fMax2 = Math.max(Math.min(((fAtan2 * cVar.v) / fArr[c5]) + progress5, 1.0f), qf.HUE_RED);
                                            progress6 = motionLayout.getProgress();
                                            if (fMax2 != progress6) {
                                                if (progress6 != qf.HUE_RED) {
                                                    if (progress6 == qf.HUE_RED) {
                                                        z2 = true;
                                                    } else {
                                                        z2 = false;
                                                    }
                                                    motionLayout.i(z2);
                                                } else {
                                                    if (progress6 == qf.HUE_RED) {
                                                        z2 = true;
                                                    } else {
                                                        z2 = false;
                                                    }
                                                    motionLayout.i(z2);
                                                }
                                                motionLayout.setProgress(fMax2);
                                                motionTracker2.d(1000);
                                                float fC5 = motionTracker2.c();
                                                double dB2 = motionTracker2.b();
                                                double d2 = fC5;
                                                motionLayout.u = (float) Math.toDegrees((float) ((Math.sin(Math.atan2(dB2, d2) - dAtan2) * Math.hypot(dB2, d2)) / Math.hypot(rawX2, rawY2)));
                                            } else {
                                                motionLayout.u = qf.HUE_RED;
                                            }
                                            cVar.p = motionEvent.getRawX();
                                            cVar.q = motionEvent.getRawY();
                                        }
                                    }
                                } else {
                                    motionTracker2.a(motionEvent);
                                    action = motionEvent.getAction();
                                    if (action == 0) {
                                        cVar.p = motionEvent.getRawX();
                                        cVar.q = motionEvent.getRawY();
                                        cVar.m = false;
                                    } else if (action == 1) {
                                        cVar.m = false;
                                        motionTracker2.d(1000);
                                        fC = motionTracker2.c();
                                        fB = motionTracker2.b();
                                        progress = motionLayout.getProgress();
                                        i2 = cVar.d;
                                        motionLayout2 = cVar.r;
                                        if (i2 != -1) {
                                            motionLayout2.l(i2, progress, cVar.h, cVar.g, fArr);
                                            c2 = 0;
                                            c = 1;
                                        } else {
                                            float fMin = Math.min(motionLayout2.getWidth(), motionLayout.getHeight());
                                            c = 1;
                                            fArr[1] = cVar.l * fMin;
                                            c2 = 0;
                                            fArr[0] = fMin * cVar.k;
                                        }
                                        f = cVar.k;
                                        f2 = fArr[c2];
                                        f3 = fArr[c];
                                        if (f != qf.HUE_RED) {
                                            fAbs = fC / f2;
                                        } else {
                                            fAbs = fB / f3;
                                        }
                                        if (Float.isNaN(fAbs)) {
                                            f4 = progress;
                                        } else {
                                            f4 = (fAbs / 3.0f) + progress;
                                        }
                                        if (f4 == qf.HUE_RED) {
                                            if (qf.HUE_RED < f4) {
                                                motionLayout.setState(v11.FINISHED);
                                            } else {
                                                motionLayout.setState(v11.FINISHED);
                                            }
                                        } else if (qf.HUE_RED < f4) {
                                            motionLayout.setState(v11.FINISHED);
                                        } else {
                                            motionLayout.setState(v11.FINISHED);
                                        }
                                    } else if (action == 2) {
                                        rawY = motionEvent.getRawY() - cVar.q;
                                        rawX = motionEvent.getRawX() - cVar.p;
                                        if (Math.abs((cVar.l * rawY) + (cVar.k * rawX)) <= cVar.x) {
                                            progress2 = motionLayout.getProgress();
                                            if (!cVar.m) {
                                                cVar.m = true;
                                                motionLayout.setProgress(progress2);
                                            }
                                            i4 = cVar.d;
                                            motionLayout3 = cVar.r;
                                            if (i4 != -1) {
                                                motionLayout3.l(i4, progress2, cVar.h, cVar.g, fArr);
                                                c4 = 0;
                                                c3 = 1;
                                            } else {
                                                float fMin2 = Math.min(motionLayout3.getWidth(), motionLayout.getHeight());
                                                c3 = 1;
                                                fArr[1] = cVar.l * fMin2;
                                                c4 = 0;
                                                fArr[0] = fMin2 * cVar.k;
                                            }
                                            if (Math.abs(((cVar.l * fArr[c3]) + (cVar.k * fArr[c4])) * cVar.v) < 0.01d) {
                                                fArr[0] = 0.01f;
                                                fArr[c3] = 0.01f;
                                            }
                                            if (cVar.k != qf.HUE_RED) {
                                                f5 = rawX / fArr[0];
                                            } else {
                                                f5 = rawY / fArr[c3];
                                            }
                                            fMax = Math.max(Math.min(progress2 + f5, 1.0f), qf.HUE_RED);
                                            if (cVar.c == 6) {
                                                fMax = Math.max(fMax, 0.01f);
                                            }
                                            if (cVar.c == 7) {
                                                fMax = Math.min(fMax, 0.99f);
                                            }
                                            progress3 = motionLayout.getProgress();
                                            if (fMax != progress3) {
                                                if (progress3 != qf.HUE_RED) {
                                                    if (progress3 == qf.HUE_RED) {
                                                        z = true;
                                                    } else {
                                                        z = false;
                                                    }
                                                    motionLayout.i(z);
                                                } else {
                                                    if (progress3 == qf.HUE_RED) {
                                                        z = true;
                                                    } else {
                                                        z = false;
                                                    }
                                                    motionLayout.i(z);
                                                }
                                                motionLayout.setProgress(fMax);
                                                motionTracker2.d(1000);
                                                fC2 = motionTracker2.c();
                                                fB2 = motionTracker2.b();
                                                if (cVar.k != qf.HUE_RED) {
                                                    f6 = fC2 / fArr[0];
                                                } else {
                                                    f6 = fB2 / fArr[1];
                                                }
                                                motionLayout.u = f6;
                                            } else {
                                                motionLayout.u = qf.HUE_RED;
                                            }
                                            cVar.p = motionEvent.getRawX();
                                            cVar.q = motionEvent.getRawY();
                                        } else {
                                            progress2 = motionLayout.getProgress();
                                            if (!cVar.m) {
                                                cVar.m = true;
                                                motionLayout.setProgress(progress2);
                                            }
                                            i4 = cVar.d;
                                            motionLayout3 = cVar.r;
                                            if (i4 != -1) {
                                                motionLayout3.l(i4, progress2, cVar.h, cVar.g, fArr);
                                                c4 = 0;
                                                c3 = 1;
                                            } else {
                                                float fMin3 = Math.min(motionLayout3.getWidth(), motionLayout.getHeight());
                                                c3 = 1;
                                                fArr[1] = cVar.l * fMin3;
                                                c4 = 0;
                                                fArr[0] = fMin3 * cVar.k;
                                            }
                                            if (Math.abs(((cVar.l * fArr[c3]) + (cVar.k * fArr[c4])) * cVar.v) < 0.01d) {
                                                fArr[0] = 0.01f;
                                                fArr[c3] = 0.01f;
                                            }
                                            if (cVar.k != qf.HUE_RED) {
                                                f5 = rawX / fArr[0];
                                            } else {
                                                f5 = rawY / fArr[c3];
                                            }
                                            fMax = Math.max(Math.min(progress2 + f5, 1.0f), qf.HUE_RED);
                                            if (cVar.c == 6) {
                                                fMax = Math.max(fMax, 0.01f);
                                            }
                                            if (cVar.c == 7) {
                                                fMax = Math.min(fMax, 0.99f);
                                            }
                                            progress3 = motionLayout.getProgress();
                                            if (fMax != progress3) {
                                                if (progress3 != qf.HUE_RED) {
                                                    if (progress3 == qf.HUE_RED) {
                                                        z = true;
                                                    } else {
                                                        z = false;
                                                    }
                                                    motionLayout.i(z);
                                                } else {
                                                    if (progress3 == qf.HUE_RED) {
                                                        z = true;
                                                    } else {
                                                        z = false;
                                                    }
                                                    motionLayout.i(z);
                                                }
                                                motionLayout.setProgress(fMax);
                                                motionTracker2.d(1000);
                                                fC2 = motionTracker2.c();
                                                fB2 = motionTracker2.b();
                                                if (cVar.k != qf.HUE_RED) {
                                                    f6 = fC2 / fArr[0];
                                                } else {
                                                    f6 = fB2 / fArr[1];
                                                }
                                                motionLayout.u = f6;
                                            } else {
                                                motionLayout.u = qf.HUE_RED;
                                            }
                                            cVar.p = motionEvent.getRawX();
                                            cVar.q = motionEvent.getRawY();
                                        }
                                    }
                                }
                            }
                        }
                        motionScene2.s = motionEvent.getRawX();
                        motionScene2.t = motionEvent.getRawY();
                        if (motionEvent.getAction() == 1) {
                            motionTracker.recycle();
                            motionScene2.p = null;
                            i = this.w;
                            if (i != -1) {
                                motionScene2.a(this, i);
                            }
                        }
                    }
                }
            } else if (!motionScene2.n) {
                transition = motionScene2.c;
                if (transition != null) {
                    fArr = cVar.n;
                    if (!motionScene2.o) {
                        motionTracker2 = motionScene2.p;
                        motionLayout = cVar.r;
                        if (cVar.j) {
                            iArr = cVar.o;
                            motionTracker2.a(motionEvent);
                            action2 = motionEvent.getAction();
                            if (action2 == 0) {
                                cVar.p = motionEvent.getRawX();
                                cVar.q = motionEvent.getRawY();
                                cVar.m = false;
                            } else if (action2 == 1) {
                                cVar.m = false;
                                motionTracker2.d(16);
                                float fC6 = motionTracker2.c();
                                float fB4 = motionTracker2.b();
                                progress4 = motionLayout.getProgress();
                                float width3 = motionLayout.getWidth() / 2.0f;
                                float height3 = motionLayout.getHeight() / 2.0f;
                                i5 = cVar.i;
                                if (i5 != -1) {
                                    View viewFindViewById5 = motionLayout.findViewById(i5);
                                    motionLayout.getLocationOnScreen(iArr);
                                    right = iArr[0] + ((viewFindViewById5.getRight() + viewFindViewById5.getLeft()) / 2.0f);
                                    f7 = iArr[1];
                                    top = viewFindViewById5.getTop();
                                    bottom = viewFindViewById5.getBottom();
                                } else {
                                    i6 = cVar.d;
                                    if (i6 != -1) {
                                        View viewFindViewById6 = motionLayout.findViewById(((MotionController) motionLayout.B.get(motionLayout.findViewById(i6))).getAnimateRelativeTo());
                                        motionLayout.getLocationOnScreen(iArr);
                                        right = iArr[0] + ((viewFindViewById6.getRight() + viewFindViewById6.getLeft()) / 2.0f);
                                        f7 = iArr[1];
                                        top = viewFindViewById6.getTop();
                                        bottom = viewFindViewById6.getBottom();
                                    } else {
                                        float rawX6 = motionEvent.getRawX() - width3;
                                        float rawY6 = motionEvent.getRawY() - height3;
                                        double degrees4 = Math.toDegrees(Math.atan2(rawY6, rawX6));
                                        i7 = cVar.d;
                                        if (i7 != -1) {
                                            fArr2 = fArr;
                                            i8 = 3;
                                            i9 = 6;
                                            cVar.r.l(i7, progress4, cVar.h, cVar.g, fArr2);
                                            fArr2[1] = (float) Math.toDegrees(fArr2[1]);
                                        } else {
                                            fArr2 = fArr;
                                            i8 = 3;
                                            i9 = 6;
                                            fArr2[1] = 360.0f;
                                        }
                                        degrees = ((float) (Math.toDegrees(Math.atan2(fB4 + rawY6, fC6 + rawX6)) - degrees4)) * 62.5f;
                                        if (Float.isNaN(degrees)) {
                                            f8 = (((degrees * 3.0f) * cVar.v) / fArr2[1]) + progress4;
                                        } else {
                                            f8 = progress4;
                                        }
                                        if (f8 == qf.HUE_RED) {
                                            if (qf.HUE_RED < f8) {
                                                motionLayout.setState(v11.FINISHED);
                                            } else {
                                                motionLayout.setState(v11.FINISHED);
                                            }
                                        } else if (qf.HUE_RED < f8) {
                                            motionLayout.setState(v11.FINISHED);
                                        } else {
                                            motionLayout.setState(v11.FINISHED);
                                        }
                                    }
                                }
                                float f15 = right;
                                height3 = ((bottom + top) / 2.0f) + f7;
                                width3 = f15;
                                float rawX7 = motionEvent.getRawX() - width3;
                                float rawY7 = motionEvent.getRawY() - height3;
                                double degrees5 = Math.toDegrees(Math.atan2(rawY7, rawX7));
                                i7 = cVar.d;
                                if (i7 != -1) {
                                    fArr2 = fArr;
                                    i8 = 3;
                                    i9 = 6;
                                    cVar.r.l(i7, progress4, cVar.h, cVar.g, fArr2);
                                    fArr2[1] = (float) Math.toDegrees(fArr2[1]);
                                } else {
                                    fArr2 = fArr;
                                    i8 = 3;
                                    i9 = 6;
                                    fArr2[1] = 360.0f;
                                }
                                degrees = ((float) (Math.toDegrees(Math.atan2(fB4 + rawY7, fC6 + rawX7)) - degrees5)) * 62.5f;
                                if (Float.isNaN(degrees)) {
                                    f8 = (((degrees * 3.0f) * cVar.v) / fArr2[1]) + progress4;
                                } else {
                                    f8 = progress4;
                                }
                                if (f8 == qf.HUE_RED) {
                                    if (qf.HUE_RED < f8) {
                                        motionLayout.setState(v11.FINISHED);
                                    } else {
                                        motionLayout.setState(v11.FINISHED);
                                    }
                                } else if (qf.HUE_RED < f8) {
                                    motionLayout.setState(v11.FINISHED);
                                } else {
                                    motionLayout.setState(v11.FINISHED);
                                }
                            } else if (action2 == 2) {
                                motionEvent.getRawY();
                                motionEvent.getRawX();
                                width = motionLayout.getWidth() / 2.0f;
                                height = motionLayout.getHeight() / 2.0f;
                                i11 = cVar.i;
                                if (i11 != -1) {
                                    View viewFindViewById7 = motionLayout.findViewById(i11);
                                    motionLayout.getLocationOnScreen(iArr);
                                    float right3 = iArr[0] + ((viewFindViewById7.getRight() + viewFindViewById7.getLeft()) / 2.0f);
                                    height = ((viewFindViewById7.getBottom() + viewFindViewById7.getTop()) / 2.0f) + iArr[1];
                                    width = right3;
                                } else {
                                    i12 = cVar.d;
                                    if (i12 != -1) {
                                        viewFindViewById = motionLayout.findViewById(((MotionController) motionLayout.B.get(motionLayout.findViewById(i12))).getAnimateRelativeTo());
                                        if (viewFindViewById == null) {
                                            Log.e("TouchResponse", "could not find view to animate to");
                                        } else {
                                            motionLayout.getLocationOnScreen(iArr);
                                            width = iArr[0] + ((viewFindViewById.getRight() + viewFindViewById.getLeft()) / 2.0f);
                                            height = ((viewFindViewById.getBottom() + viewFindViewById.getTop()) / 2.0f) + iArr[1];
                                        }
                                    }
                                }
                                rawX2 = motionEvent.getRawX() - width;
                                rawY2 = motionEvent.getRawY() - height;
                                float f16 = width;
                                dAtan2 = Math.atan2(motionEvent.getRawY() - height, motionEvent.getRawX() - f16);
                                fAtan2 = (float) (((dAtan2 - Math.atan2(cVar.q - height, cVar.p - f16)) * 180.0d) / 3.141592653589793d);
                                if (fAtan2 > 330.0f) {
                                    fAtan2 -= 360.0f;
                                } else if (fAtan2 < -330.0f) {
                                    fAtan2 += 360.0f;
                                }
                                if (Math.abs(fAtan2) <= 0.01d) {
                                    progress5 = motionLayout.getProgress();
                                    if (cVar.m) {
                                        c5 = 1;
                                        cVar.m = true;
                                        motionLayout.setProgress(progress5);
                                    } else {
                                        c5 = 1;
                                    }
                                    i13 = cVar.d;
                                    if (i13 != -1) {
                                        cVar.r.l(i13, progress5, cVar.h, cVar.g, fArr);
                                        fArr[c5] = (float) Math.toDegrees(fArr[c5]);
                                    } else {
                                        fArr[c5] = 360.0f;
                                    }
                                    fMax2 = Math.max(Math.min(((fAtan2 * cVar.v) / fArr[c5]) + progress5, 1.0f), qf.HUE_RED);
                                    progress6 = motionLayout.getProgress();
                                    if (fMax2 != progress6) {
                                        if (progress6 != qf.HUE_RED) {
                                            if (progress6 == qf.HUE_RED) {
                                                z2 = true;
                                            } else {
                                                z2 = false;
                                            }
                                            motionLayout.i(z2);
                                        } else {
                                            if (progress6 == qf.HUE_RED) {
                                                z2 = true;
                                            } else {
                                                z2 = false;
                                            }
                                            motionLayout.i(z2);
                                        }
                                        motionLayout.setProgress(fMax2);
                                        motionTracker2.d(1000);
                                        float fC7 = motionTracker2.c();
                                        double dB3 = motionTracker2.b();
                                        double d3 = fC7;
                                        motionLayout.u = (float) Math.toDegrees((float) ((Math.sin(Math.atan2(dB3, d3) - dAtan2) * Math.hypot(dB3, d3)) / Math.hypot(rawX2, rawY2)));
                                    } else {
                                        motionLayout.u = qf.HUE_RED;
                                    }
                                    cVar.p = motionEvent.getRawX();
                                    cVar.q = motionEvent.getRawY();
                                } else {
                                    progress5 = motionLayout.getProgress();
                                    if (cVar.m) {
                                        c5 = 1;
                                        cVar.m = true;
                                        motionLayout.setProgress(progress5);
                                    } else {
                                        c5 = 1;
                                    }
                                    i13 = cVar.d;
                                    if (i13 != -1) {
                                        cVar.r.l(i13, progress5, cVar.h, cVar.g, fArr);
                                        fArr[c5] = (float) Math.toDegrees(fArr[c5]);
                                    } else {
                                        fArr[c5] = 360.0f;
                                    }
                                    fMax2 = Math.max(Math.min(((fAtan2 * cVar.v) / fArr[c5]) + progress5, 1.0f), qf.HUE_RED);
                                    progress6 = motionLayout.getProgress();
                                    if (fMax2 != progress6) {
                                        if (progress6 != qf.HUE_RED) {
                                            if (progress6 == qf.HUE_RED) {
                                                z2 = true;
                                            } else {
                                                z2 = false;
                                            }
                                            motionLayout.i(z2);
                                        } else {
                                            if (progress6 == qf.HUE_RED) {
                                                z2 = true;
                                            } else {
                                                z2 = false;
                                            }
                                            motionLayout.i(z2);
                                        }
                                        motionLayout.setProgress(fMax2);
                                        motionTracker2.d(1000);
                                        float fC8 = motionTracker2.c();
                                        double dB4 = motionTracker2.b();
                                        double d4 = fC8;
                                        motionLayout.u = (float) Math.toDegrees((float) ((Math.sin(Math.atan2(dB4, d4) - dAtan2) * Math.hypot(dB4, d4)) / Math.hypot(rawX2, rawY2)));
                                    } else {
                                        motionLayout.u = qf.HUE_RED;
                                    }
                                    cVar.p = motionEvent.getRawX();
                                    cVar.q = motionEvent.getRawY();
                                }
                            }
                        } else {
                            motionTracker2.a(motionEvent);
                            action = motionEvent.getAction();
                            if (action == 0) {
                                cVar.p = motionEvent.getRawX();
                                cVar.q = motionEvent.getRawY();
                                cVar.m = false;
                            } else if (action == 1) {
                                cVar.m = false;
                                motionTracker2.d(1000);
                                fC = motionTracker2.c();
                                fB = motionTracker2.b();
                                progress = motionLayout.getProgress();
                                i2 = cVar.d;
                                motionLayout2 = cVar.r;
                                if (i2 != -1) {
                                    motionLayout2.l(i2, progress, cVar.h, cVar.g, fArr);
                                    c2 = 0;
                                    c = 1;
                                } else {
                                    float fMin4 = Math.min(motionLayout2.getWidth(), motionLayout.getHeight());
                                    c = 1;
                                    fArr[1] = cVar.l * fMin4;
                                    c2 = 0;
                                    fArr[0] = fMin4 * cVar.k;
                                }
                                f = cVar.k;
                                f2 = fArr[c2];
                                f3 = fArr[c];
                                if (f != qf.HUE_RED) {
                                    fAbs = fC / f2;
                                } else {
                                    fAbs = fB / f3;
                                }
                                if (Float.isNaN(fAbs)) {
                                    f4 = (fAbs / 3.0f) + progress;
                                } else {
                                    f4 = progress;
                                }
                                if (f4 == qf.HUE_RED) {
                                    if (qf.HUE_RED < f4) {
                                        motionLayout.setState(v11.FINISHED);
                                    } else {
                                        motionLayout.setState(v11.FINISHED);
                                    }
                                } else if (qf.HUE_RED < f4) {
                                    motionLayout.setState(v11.FINISHED);
                                } else {
                                    motionLayout.setState(v11.FINISHED);
                                }
                            } else if (action == 2) {
                                rawY = motionEvent.getRawY() - cVar.q;
                                rawX = motionEvent.getRawX() - cVar.p;
                                if (Math.abs((cVar.l * rawY) + (cVar.k * rawX)) <= cVar.x) {
                                    progress2 = motionLayout.getProgress();
                                    if (!cVar.m) {
                                        cVar.m = true;
                                        motionLayout.setProgress(progress2);
                                    }
                                    i4 = cVar.d;
                                    motionLayout3 = cVar.r;
                                    if (i4 != -1) {
                                        motionLayout3.l(i4, progress2, cVar.h, cVar.g, fArr);
                                        c4 = 0;
                                        c3 = 1;
                                    } else {
                                        float fMin5 = Math.min(motionLayout3.getWidth(), motionLayout.getHeight());
                                        c3 = 1;
                                        fArr[1] = cVar.l * fMin5;
                                        c4 = 0;
                                        fArr[0] = fMin5 * cVar.k;
                                    }
                                    if (Math.abs(((cVar.l * fArr[c3]) + (cVar.k * fArr[c4])) * cVar.v) < 0.01d) {
                                        fArr[0] = 0.01f;
                                        fArr[c3] = 0.01f;
                                    }
                                    if (cVar.k != qf.HUE_RED) {
                                        f5 = rawX / fArr[0];
                                    } else {
                                        f5 = rawY / fArr[c3];
                                    }
                                    fMax = Math.max(Math.min(progress2 + f5, 1.0f), qf.HUE_RED);
                                    if (cVar.c == 6) {
                                        fMax = Math.max(fMax, 0.01f);
                                    }
                                    if (cVar.c == 7) {
                                        fMax = Math.min(fMax, 0.99f);
                                    }
                                    progress3 = motionLayout.getProgress();
                                    if (fMax != progress3) {
                                        if (progress3 != qf.HUE_RED) {
                                            if (progress3 == qf.HUE_RED) {
                                                z = true;
                                            } else {
                                                z = false;
                                            }
                                            motionLayout.i(z);
                                        } else {
                                            if (progress3 == qf.HUE_RED) {
                                                z = true;
                                            } else {
                                                z = false;
                                            }
                                            motionLayout.i(z);
                                        }
                                        motionLayout.setProgress(fMax);
                                        motionTracker2.d(1000);
                                        fC2 = motionTracker2.c();
                                        fB2 = motionTracker2.b();
                                        if (cVar.k != qf.HUE_RED) {
                                            f6 = fC2 / fArr[0];
                                        } else {
                                            f6 = fB2 / fArr[1];
                                        }
                                        motionLayout.u = f6;
                                    } else {
                                        motionLayout.u = qf.HUE_RED;
                                    }
                                    cVar.p = motionEvent.getRawX();
                                    cVar.q = motionEvent.getRawY();
                                } else {
                                    progress2 = motionLayout.getProgress();
                                    if (!cVar.m) {
                                        cVar.m = true;
                                        motionLayout.setProgress(progress2);
                                    }
                                    i4 = cVar.d;
                                    motionLayout3 = cVar.r;
                                    if (i4 != -1) {
                                        motionLayout3.l(i4, progress2, cVar.h, cVar.g, fArr);
                                        c4 = 0;
                                        c3 = 1;
                                    } else {
                                        float fMin6 = Math.min(motionLayout3.getWidth(), motionLayout.getHeight());
                                        c3 = 1;
                                        fArr[1] = cVar.l * fMin6;
                                        c4 = 0;
                                        fArr[0] = fMin6 * cVar.k;
                                    }
                                    if (Math.abs(((cVar.l * fArr[c3]) + (cVar.k * fArr[c4])) * cVar.v) < 0.01d) {
                                        fArr[0] = 0.01f;
                                        fArr[c3] = 0.01f;
                                    }
                                    if (cVar.k != qf.HUE_RED) {
                                        f5 = rawX / fArr[0];
                                    } else {
                                        f5 = rawY / fArr[c3];
                                    }
                                    fMax = Math.max(Math.min(progress2 + f5, 1.0f), qf.HUE_RED);
                                    if (cVar.c == 6) {
                                        fMax = Math.max(fMax, 0.01f);
                                    }
                                    if (cVar.c == 7) {
                                        fMax = Math.min(fMax, 0.99f);
                                    }
                                    progress3 = motionLayout.getProgress();
                                    if (fMax != progress3) {
                                        if (progress3 != qf.HUE_RED) {
                                            if (progress3 == qf.HUE_RED) {
                                                z = true;
                                            } else {
                                                z = false;
                                            }
                                            motionLayout.i(z);
                                        } else {
                                            if (progress3 == qf.HUE_RED) {
                                                z = true;
                                            } else {
                                                z = false;
                                            }
                                            motionLayout.i(z);
                                        }
                                        motionLayout.setProgress(fMax);
                                        motionTracker2.d(1000);
                                        fC2 = motionTracker2.c();
                                        fB2 = motionTracker2.b();
                                        if (cVar.k != qf.HUE_RED) {
                                            f6 = fC2 / fArr[0];
                                        } else {
                                            f6 = fB2 / fArr[1];
                                        }
                                        motionLayout.u = f6;
                                    } else {
                                        motionLayout.u = qf.HUE_RED;
                                    }
                                    cVar.p = motionEvent.getRawX();
                                    cVar.q = motionEvent.getRawY();
                                }
                            }
                        }
                    }
                }
                motionScene2.s = motionEvent.getRawX();
                motionScene2.t = motionEvent.getRawY();
                if (motionEvent.getAction() == 1) {
                    motionTracker.recycle();
                    motionScene2.p = null;
                    i = this.w;
                    if (i != -1) {
                        motionScene2.a(this, i);
                    }
                }
            }
        } else if (!motionScene2.n) {
            transition = motionScene2.c;
            if (transition != null && (cVar = transition.l) != null) {
                fArr = cVar.n;
                if (!motionScene2.o) {
                    motionTracker2 = motionScene2.p;
                    motionLayout = cVar.r;
                    if (cVar.j) {
                        iArr = cVar.o;
                        motionTracker2.a(motionEvent);
                        action2 = motionEvent.getAction();
                        if (action2 == 0) {
                            cVar.p = motionEvent.getRawX();
                            cVar.q = motionEvent.getRawY();
                            cVar.m = false;
                        } else if (action2 == 1) {
                            cVar.m = false;
                            motionTracker2.d(16);
                            float fC9 = motionTracker2.c();
                            float fB5 = motionTracker2.b();
                            progress4 = motionLayout.getProgress();
                            float width4 = motionLayout.getWidth() / 2.0f;
                            float height4 = motionLayout.getHeight() / 2.0f;
                            i5 = cVar.i;
                            if (i5 != -1) {
                                View viewFindViewById8 = motionLayout.findViewById(i5);
                                motionLayout.getLocationOnScreen(iArr);
                                right = iArr[0] + ((viewFindViewById8.getRight() + viewFindViewById8.getLeft()) / 2.0f);
                                f7 = iArr[1];
                                top = viewFindViewById8.getTop();
                                bottom = viewFindViewById8.getBottom();
                            } else {
                                i6 = cVar.d;
                                if (i6 != -1) {
                                    View viewFindViewById9 = motionLayout.findViewById(((MotionController) motionLayout.B.get(motionLayout.findViewById(i6))).getAnimateRelativeTo());
                                    motionLayout.getLocationOnScreen(iArr);
                                    right = iArr[0] + ((viewFindViewById9.getRight() + viewFindViewById9.getLeft()) / 2.0f);
                                    f7 = iArr[1];
                                    top = viewFindViewById9.getTop();
                                    bottom = viewFindViewById9.getBottom();
                                } else {
                                    float rawX8 = motionEvent.getRawX() - width4;
                                    float rawY8 = motionEvent.getRawY() - height4;
                                    double degrees6 = Math.toDegrees(Math.atan2(rawY8, rawX8));
                                    i7 = cVar.d;
                                    if (i7 != -1) {
                                        fArr2 = fArr;
                                        i8 = 3;
                                        i9 = 6;
                                        cVar.r.l(i7, progress4, cVar.h, cVar.g, fArr2);
                                        fArr2[1] = (float) Math.toDegrees(fArr2[1]);
                                    } else {
                                        fArr2 = fArr;
                                        i8 = 3;
                                        i9 = 6;
                                        fArr2[1] = 360.0f;
                                    }
                                    degrees = ((float) (Math.toDegrees(Math.atan2(fB5 + rawY8, fC9 + rawX8)) - degrees6)) * 62.5f;
                                    if (Float.isNaN(degrees)) {
                                        f8 = (((degrees * 3.0f) * cVar.v) / fArr2[1]) + progress4;
                                    } else {
                                        f8 = progress4;
                                    }
                                    if (f8 == qf.HUE_RED && f8 != 1.0f && (i10 = cVar.c) != i8) {
                                        float fAbs2 = (degrees * cVar.v) / fArr2[1];
                                        float f17 = ((double) f8) < 0.5d ? qf.HUE_RED : 1.0f;
                                        if (i10 == i9) {
                                            if (progress4 + fAbs2 < qf.HUE_RED) {
                                                fAbs2 = Math.abs(fAbs2);
                                            }
                                            f17 = 1.0f;
                                        }
                                        if (cVar.c == 7) {
                                            if (progress4 + fAbs2 > 1.0f) {
                                                fAbs2 = -Math.abs(fAbs2);
                                            }
                                            f17 = qf.HUE_RED;
                                        }
                                        motionLayout.touchAnimateTo(cVar.c, f17, fAbs2 * 3.0f);
                                        if (qf.HUE_RED >= progress4 || 1.0f <= progress4) {
                                            motionLayout.setState(v11.FINISHED);
                                        }
                                    } else if (qf.HUE_RED < f8 || 1.0f <= f8) {
                                        motionLayout.setState(v11.FINISHED);
                                    }
                                }
                            }
                            float f18 = right;
                            height4 = ((bottom + top) / 2.0f) + f7;
                            width4 = f18;
                            float rawX9 = motionEvent.getRawX() - width4;
                            float rawY9 = motionEvent.getRawY() - height4;
                            double degrees7 = Math.toDegrees(Math.atan2(rawY9, rawX9));
                            i7 = cVar.d;
                            if (i7 != -1) {
                                fArr2 = fArr;
                                i8 = 3;
                                i9 = 6;
                                cVar.r.l(i7, progress4, cVar.h, cVar.g, fArr2);
                                fArr2[1] = (float) Math.toDegrees(fArr2[1]);
                            } else {
                                fArr2 = fArr;
                                i8 = 3;
                                i9 = 6;
                                fArr2[1] = 360.0f;
                            }
                            degrees = ((float) (Math.toDegrees(Math.atan2(fB5 + rawY9, fC9 + rawX9)) - degrees7)) * 62.5f;
                            if (Float.isNaN(degrees)) {
                                f8 = (((degrees * 3.0f) * cVar.v) / fArr2[1]) + progress4;
                            } else {
                                f8 = progress4;
                            }
                            if (f8 == qf.HUE_RED) {
                                if (qf.HUE_RED < f8) {
                                    motionLayout.setState(v11.FINISHED);
                                } else {
                                    motionLayout.setState(v11.FINISHED);
                                }
                            } else if (qf.HUE_RED < f8) {
                                motionLayout.setState(v11.FINISHED);
                            } else {
                                motionLayout.setState(v11.FINISHED);
                            }
                        } else if (action2 == 2) {
                            motionEvent.getRawY();
                            motionEvent.getRawX();
                            width = motionLayout.getWidth() / 2.0f;
                            height = motionLayout.getHeight() / 2.0f;
                            i11 = cVar.i;
                            if (i11 != -1) {
                                View viewFindViewById10 = motionLayout.findViewById(i11);
                                motionLayout.getLocationOnScreen(iArr);
                                float right4 = iArr[0] + ((viewFindViewById10.getRight() + viewFindViewById10.getLeft()) / 2.0f);
                                height = ((viewFindViewById10.getBottom() + viewFindViewById10.getTop()) / 2.0f) + iArr[1];
                                width = right4;
                            } else {
                                i12 = cVar.d;
                                if (i12 != -1) {
                                    viewFindViewById = motionLayout.findViewById(((MotionController) motionLayout.B.get(motionLayout.findViewById(i12))).getAnimateRelativeTo());
                                    if (viewFindViewById == null) {
                                        Log.e("TouchResponse", "could not find view to animate to");
                                    } else {
                                        motionLayout.getLocationOnScreen(iArr);
                                        width = iArr[0] + ((viewFindViewById.getRight() + viewFindViewById.getLeft()) / 2.0f);
                                        height = ((viewFindViewById.getBottom() + viewFindViewById.getTop()) / 2.0f) + iArr[1];
                                    }
                                }
                            }
                            rawX2 = motionEvent.getRawX() - width;
                            rawY2 = motionEvent.getRawY() - height;
                            float f19 = width;
                            dAtan2 = Math.atan2(motionEvent.getRawY() - height, motionEvent.getRawX() - f19);
                            fAtan2 = (float) (((dAtan2 - Math.atan2(cVar.q - height, cVar.p - f19)) * 180.0d) / 3.141592653589793d);
                            if (fAtan2 > 330.0f) {
                                fAtan2 -= 360.0f;
                            } else if (fAtan2 < -330.0f) {
                                fAtan2 += 360.0f;
                            }
                            if (Math.abs(fAtan2) <= 0.01d || cVar.m) {
                                progress5 = motionLayout.getProgress();
                                if (cVar.m) {
                                    c5 = 1;
                                    cVar.m = true;
                                    motionLayout.setProgress(progress5);
                                } else {
                                    c5 = 1;
                                }
                                i13 = cVar.d;
                                if (i13 != -1) {
                                    cVar.r.l(i13, progress5, cVar.h, cVar.g, fArr);
                                    fArr[c5] = (float) Math.toDegrees(fArr[c5]);
                                } else {
                                    fArr[c5] = 360.0f;
                                }
                                fMax2 = Math.max(Math.min(((fAtan2 * cVar.v) / fArr[c5]) + progress5, 1.0f), qf.HUE_RED);
                                progress6 = motionLayout.getProgress();
                                if (fMax2 != progress6) {
                                    if (progress6 != qf.HUE_RED || progress6 == 1.0f) {
                                        if (progress6 == qf.HUE_RED) {
                                            z2 = true;
                                        } else {
                                            z2 = false;
                                        }
                                        motionLayout.i(z2);
                                    }
                                    motionLayout.setProgress(fMax2);
                                    motionTracker2.d(1000);
                                    float fC10 = motionTracker2.c();
                                    double dB5 = motionTracker2.b();
                                    double d5 = fC10;
                                    motionLayout.u = (float) Math.toDegrees((float) ((Math.sin(Math.atan2(dB5, d5) - dAtan2) * Math.hypot(dB5, d5)) / Math.hypot(rawX2, rawY2)));
                                } else {
                                    motionLayout.u = qf.HUE_RED;
                                }
                                cVar.p = motionEvent.getRawX();
                                cVar.q = motionEvent.getRawY();
                            }
                        }
                    } else {
                        motionTracker2.a(motionEvent);
                        action = motionEvent.getAction();
                        if (action == 0) {
                            cVar.p = motionEvent.getRawX();
                            cVar.q = motionEvent.getRawY();
                            cVar.m = false;
                        } else if (action == 1) {
                            cVar.m = false;
                            motionTracker2.d(1000);
                            fC = motionTracker2.c();
                            fB = motionTracker2.b();
                            progress = motionLayout.getProgress();
                            i2 = cVar.d;
                            motionLayout2 = cVar.r;
                            if (i2 != -1) {
                                motionLayout2.l(i2, progress, cVar.h, cVar.g, fArr);
                                c2 = 0;
                                c = 1;
                            } else {
                                float fMin7 = Math.min(motionLayout2.getWidth(), motionLayout.getHeight());
                                c = 1;
                                fArr[1] = cVar.l * fMin7;
                                c2 = 0;
                                fArr[0] = fMin7 * cVar.k;
                            }
                            f = cVar.k;
                            f2 = fArr[c2];
                            f3 = fArr[c];
                            if (f != qf.HUE_RED) {
                                fAbs = fC / f2;
                            } else {
                                fAbs = fB / f3;
                            }
                            if (Float.isNaN(fAbs)) {
                                f4 = (fAbs / 3.0f) + progress;
                            } else {
                                f4 = progress;
                            }
                            if (f4 == qf.HUE_RED && f4 != 1.0f && (i3 = cVar.c) != 3) {
                                float f20 = ((double) f4) < 0.5d ? qf.HUE_RED : 1.0f;
                                if (i3 == 6) {
                                    if (progress + fAbs < qf.HUE_RED) {
                                        fAbs = Math.abs(fAbs);
                                    }
                                    f20 = 1.0f;
                                }
                                if (cVar.c == 7) {
                                    if (progress + fAbs > 1.0f) {
                                        fAbs = -Math.abs(fAbs);
                                    }
                                    f20 = qf.HUE_RED;
                                }
                                motionLayout.touchAnimateTo(cVar.c, f20, fAbs);
                                if (qf.HUE_RED >= progress || 1.0f <= progress) {
                                    motionLayout.setState(v11.FINISHED);
                                }
                            } else if (qf.HUE_RED < f4 || 1.0f <= f4) {
                                motionLayout.setState(v11.FINISHED);
                            }
                        } else if (action == 2) {
                            rawY = motionEvent.getRawY() - cVar.q;
                            rawX = motionEvent.getRawX() - cVar.p;
                            if (Math.abs((cVar.l * rawY) + (cVar.k * rawX)) <= cVar.x || cVar.m) {
                                progress2 = motionLayout.getProgress();
                                if (!cVar.m) {
                                    cVar.m = true;
                                    motionLayout.setProgress(progress2);
                                }
                                i4 = cVar.d;
                                motionLayout3 = cVar.r;
                                if (i4 != -1) {
                                    motionLayout3.l(i4, progress2, cVar.h, cVar.g, fArr);
                                    c4 = 0;
                                    c3 = 1;
                                } else {
                                    float fMin8 = Math.min(motionLayout3.getWidth(), motionLayout.getHeight());
                                    c3 = 1;
                                    fArr[1] = cVar.l * fMin8;
                                    c4 = 0;
                                    fArr[0] = fMin8 * cVar.k;
                                }
                                if (Math.abs(((cVar.l * fArr[c3]) + (cVar.k * fArr[c4])) * cVar.v) < 0.01d) {
                                    fArr[0] = 0.01f;
                                    fArr[c3] = 0.01f;
                                }
                                if (cVar.k != qf.HUE_RED) {
                                    f5 = rawX / fArr[0];
                                } else {
                                    f5 = rawY / fArr[c3];
                                }
                                fMax = Math.max(Math.min(progress2 + f5, 1.0f), qf.HUE_RED);
                                if (cVar.c == 6) {
                                    fMax = Math.max(fMax, 0.01f);
                                }
                                if (cVar.c == 7) {
                                    fMax = Math.min(fMax, 0.99f);
                                }
                                progress3 = motionLayout.getProgress();
                                if (fMax != progress3) {
                                    if (progress3 != qf.HUE_RED || progress3 == 1.0f) {
                                        if (progress3 == qf.HUE_RED) {
                                            z = true;
                                        } else {
                                            z = false;
                                        }
                                        motionLayout.i(z);
                                    }
                                    motionLayout.setProgress(fMax);
                                    motionTracker2.d(1000);
                                    fC2 = motionTracker2.c();
                                    fB2 = motionTracker2.b();
                                    if (cVar.k != qf.HUE_RED) {
                                        f6 = fC2 / fArr[0];
                                    } else {
                                        f6 = fB2 / fArr[1];
                                    }
                                    motionLayout.u = f6;
                                } else {
                                    motionLayout.u = qf.HUE_RED;
                                }
                                cVar.p = motionEvent.getRawX();
                                cVar.q = motionEvent.getRawY();
                            }
                        }
                    }
                }
            }
            motionScene2.s = motionEvent.getRawX();
            motionScene2.t = motionEvent.getRawY();
            if (motionEvent.getAction() == 1 && (motionTracker = motionScene2.p) != null) {
                motionTracker.recycle();
                motionScene2.p = null;
                i = this.w;
                if (i != -1) {
                    motionScene2.a(this, i);
                }
            }
        }
        if (this.r.c.isTransitionFlag(4)) {
            return this.r.c.getTouchResponse().m;
        }
        return true;
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.ViewGroup
    public final void onViewAdded(View view) {
        super.onViewAdded(view);
        if (view instanceof MotionHelper) {
            MotionHelper motionHelper = (MotionHelper) view;
            CopyOnWriteArrayList copyOnWriteArrayList = this.f0;
            if (copyOnWriteArrayList == null) {
                copyOnWriteArrayList = new CopyOnWriteArrayList();
                this.f0 = copyOnWriteArrayList;
            }
            copyOnWriteArrayList.add(motionHelper);
            if (motionHelper.isUsedOnShow()) {
                ArrayList arrayList = this.c0;
                if (arrayList == null) {
                    arrayList = new ArrayList();
                    this.c0 = arrayList;
                }
                arrayList.add(motionHelper);
            }
            if (motionHelper.isUseOnHide()) {
                ArrayList arrayList2 = this.d0;
                if (arrayList2 == null) {
                    arrayList2 = new ArrayList();
                    this.d0 = arrayList2;
                }
                arrayList2.add(motionHelper);
            }
            if (motionHelper.isDecorator()) {
                ArrayList arrayList3 = this.e0;
                if (arrayList3 == null) {
                    arrayList3 = new ArrayList();
                    this.e0 = arrayList3;
                }
                arrayList3.add(motionHelper);
            }
        }
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.ViewGroup
    public final void onViewRemoved(View view) {
        super.onViewRemoved(view);
        ArrayList arrayList = this.c0;
        if (arrayList != null) {
            arrayList.remove(view);
        }
        ArrayList arrayList2 = this.d0;
        if (arrayList2 != null) {
            arrayList2.remove(view);
        }
    }

    public final void p() {
        CopyOnWriteArrayList copyOnWriteArrayList;
        if (this.K == null && ((copyOnWriteArrayList = this.f0) == null || copyOnWriteArrayList.isEmpty())) {
            return;
        }
        ArrayList arrayList = this.M0;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            Integer num = (Integer) obj;
            TransitionListener transitionListener = this.K;
            if (transitionListener != null) {
                transitionListener.onTransitionCompleted(this, num.intValue());
            }
            CopyOnWriteArrayList copyOnWriteArrayList2 = this.f0;
            if (copyOnWriteArrayList2 != null) {
                Iterator it = copyOnWriteArrayList2.iterator();
                while (it.hasNext()) {
                    ((TransitionListener) it.next()).onTransitionCompleted(this, num.intValue());
                }
            }
        }
        arrayList.clear();
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout
    public final void parseLayoutDescription(int i) {
        this.mConstraintLayoutSpec = null;
    }

    public final Rect q(ConstraintWidget constraintWidget) {
        int y = constraintWidget.getY();
        Rect rect = this.E0;
        rect.top = y;
        rect.left = constraintWidget.getX();
        rect.right = constraintWidget.getWidth() + rect.left;
        rect.bottom = constraintWidget.getHeight() + rect.top;
        return rect;
    }

    @Deprecated
    public void rebuildMotion() {
        Log.e("MotionLayout", "This method is deprecated. Please call rebuildScene() instead.");
        rebuildScene();
    }

    public void rebuildScene() {
        this.H0.f();
        invalidate();
    }

    public boolean removeTransitionListener(TransitionListener transitionListener) {
        CopyOnWriteArrayList copyOnWriteArrayList = this.f0;
        if (copyOnWriteArrayList == null) {
            return false;
        }
        return copyOnWriteArrayList.remove(transitionListener);
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.View, android.view.ViewParent
    public final void requestLayout() {
        MotionScene motionScene;
        MotionScene.Transition transition;
        if (!this.mMeasureDuringTransition && this.w == -1 && (motionScene = this.r) != null && (transition = motionScene.c) != null) {
            int layoutDuringTransition = transition.getLayoutDuringTransition();
            if (layoutDuringTransition == 0) {
                return;
            }
            if (layoutDuringTransition == 2) {
                int childCount = getChildCount();
                for (int i = 0; i < childCount; i++) {
                    ((MotionController) this.B.get(getChildAt(i))).remeasure();
                }
                return;
            }
        }
        super.requestLayout();
    }

    public void rotateTo(int i, int i2) {
        byte b = 1;
        this.y0 = true;
        this.B0 = getWidth();
        this.C0 = getHeight();
        int rotation = getDisplay().getRotation();
        this.z0 = (rotation + 1) % 4 > (this.D0 + 1) % 4 ? 1 : 2;
        this.D0 = rotation;
        int childCount = getChildCount();
        for (int i3 = 0; i3 < childCount; i3++) {
            View childAt = getChildAt(i3);
            HashMap map = this.A0;
            ViewState viewState = (ViewState) map.get(childAt);
            if (viewState == null) {
                viewState = new ViewState();
                map.put(childAt, viewState);
            }
            viewState.getState(childAt);
        }
        this.v = -1;
        this.x = i;
        this.r.setTransition(-1, i);
        this.H0.e(null, this.r.getConstraintSet(this.x));
        this.E = qf.HUE_RED;
        this.F = qf.HUE_RED;
        invalidate();
        transitionToEnd(new r11(this, b));
        if (i2 > 0) {
            this.D = i2 / 1000.0f;
        }
    }

    public void scheduleTransitionTo(int i) {
        if (getCurrentState() == -1) {
            transitionToState(i);
            return;
        }
        int[] iArrCopyOf = this.w0;
        if (iArrCopyOf == null) {
            iArrCopyOf = new int[4];
            this.w0 = iArrCopyOf;
        } else if (iArrCopyOf.length <= this.x0) {
            iArrCopyOf = Arrays.copyOf(iArrCopyOf, iArrCopyOf.length * 2);
            this.w0 = iArrCopyOf;
        }
        int i2 = this.x0;
        this.x0 = i2 + 1;
        iArrCopyOf[i2] = i;
    }

    public void setDebugMode(int i) {
        this.L = i;
        invalidate();
    }

    public void setDelayedApplicationOfInitialState(boolean z) {
        this.F0 = z;
    }

    public void setInteractionEnabled(boolean z) {
        this.A = z;
    }

    public void setInterpolatedProgress(float f) {
        if (this.r != null) {
            setState(v11.MOVING);
            Interpolator interpolator = this.r.getInterpolator();
            if (interpolator != null) {
                setProgress(interpolator.getInterpolation(f));
                return;
            }
        }
        setProgress(f);
    }

    public void setOnHide(float f) {
        ArrayList arrayList = this.d0;
        if (arrayList != null) {
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                ((MotionHelper) this.d0.get(i)).setProgress(f);
            }
        }
    }

    public void setOnShow(float f) {
        ArrayList arrayList = this.c0;
        if (arrayList != null) {
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                ((MotionHelper) this.c0.get(i)).setProgress(f);
            }
        }
    }

    public void setProgress(float f) {
        if (f < qf.HUE_RED || f > 1.0f) {
            Log.w("MotionLayout", "Warning! Progress is defined for values between 0.0 and 1.0 inclusive");
        }
        if (!isAttachedToWindow()) {
            u11 u11Var = this.u0;
            if (u11Var == null) {
                u11Var = new u11(this);
                this.u0 = u11Var;
            }
            u11Var.a = f;
            return;
        }
        if (f <= qf.HUE_RED) {
            if (this.F == 1.0f && this.w == this.x) {
                setState(v11.MOVING);
            }
            this.w = this.v;
            if (this.F == qf.HUE_RED) {
                setState(v11.FINISHED);
            }
        } else if (f >= 1.0f) {
            if (this.F == qf.HUE_RED && this.w == this.v) {
                setState(v11.MOVING);
            }
            this.w = this.x;
            if (this.F == 1.0f) {
                setState(v11.FINISHED);
            }
        } else {
            this.w = -1;
            setState(v11.MOVING);
        }
        if (this.r == null) {
            return;
        }
        this.I = true;
        this.H = f;
        this.E = f;
        this.G = -1L;
        this.C = -1L;
        this.s = null;
        this.J = true;
        invalidate();
    }

    public void setScene(MotionScene motionScene) {
        this.r = motionScene;
        motionScene.setRtl(isRtl());
        rebuildScene();
    }

    public void setStartState(int i) {
        if (isAttachedToWindow()) {
            this.w = i;
            return;
        }
        u11 u11Var = this.u0;
        if (u11Var == null) {
            u11Var = new u11(this);
            this.u0 = u11Var;
        }
        u11Var.c = i;
        u11Var.d = i;
    }

    public void setState(v11 v11Var) {
        v11 v11Var2 = v11.FINISHED;
        if (v11Var == v11Var2 && this.w == -1) {
            return;
        }
        v11 v11Var3 = this.G0;
        this.G0 = v11Var;
        v11 v11Var4 = v11.MOVING;
        if (v11Var3 == v11Var4 && v11Var == v11Var4) {
            k();
        }
        int iOrdinal = v11Var3.ordinal();
        if (iOrdinal != 0 && iOrdinal != 1) {
            if (iOrdinal == 2 && v11Var == v11Var2) {
                fireTransitionCompleted();
                return;
            }
            return;
        }
        if (v11Var == v11Var4) {
            k();
        }
        if (v11Var == v11Var2) {
            fireTransitionCompleted();
        }
    }

    public void setTransition(int i) {
        float f;
        if (this.r != null) {
            MotionScene.Transition transition = getTransition(i);
            this.v = transition.getStartConstraintSetId();
            this.x = transition.getEndConstraintSetId();
            if (!isAttachedToWindow()) {
                u11 u11Var = this.u0;
                if (u11Var == null) {
                    u11Var = new u11(this);
                    this.u0 = u11Var;
                }
                u11Var.c = this.v;
                u11Var.d = this.x;
                return;
            }
            int i2 = this.w;
            int i3 = this.v;
            float f2 = qf.HUE_RED;
            if (i2 == i3) {
                f = 0.0f;
            } else {
                f = i2 == this.x ? 1.0f : Float.NaN;
            }
            this.r.setTransition(transition);
            this.H0.e(this.r.getConstraintSet(this.v), this.r.getConstraintSet(this.x));
            rebuildScene();
            if (this.F != f) {
                if (f == qf.HUE_RED) {
                    i(true);
                    this.r.getConstraintSet(this.v).applyTo(this);
                } else if (f == 1.0f) {
                    i(false);
                    this.r.getConstraintSet(this.x).applyTo(this);
                }
            }
            if (!Float.isNaN(f)) {
                f2 = f;
            }
            this.F = f2;
            if (!Float.isNaN(f)) {
                setProgress(f);
                return;
            }
            Log.v("MotionLayout", Debug.getLocation() + " transitionToStart ");
            transitionToStart();
        }
    }

    public void setTransitionDuration(int i) {
        MotionScene motionScene = this.r;
        if (motionScene == null) {
            Log.e("MotionLayout", "MotionScene not defined");
        } else {
            motionScene.setDuration(i);
        }
    }

    public void setTransitionListener(TransitionListener transitionListener) {
        this.K = transitionListener;
    }

    public void setTransitionState(Bundle bundle) {
        u11 u11Var = this.u0;
        if (u11Var == null) {
            u11Var = new u11(this);
            this.u0 = u11Var;
        }
        u11Var.getClass();
        u11Var.a = bundle.getFloat("motion.progress");
        u11Var.b = bundle.getFloat("motion.velocity");
        u11Var.c = bundle.getInt("motion.StartState");
        u11Var.d = bundle.getInt("motion.EndState");
        if (isAttachedToWindow()) {
            this.u0.a();
        }
    }

    @Override // android.view.View
    public final String toString() {
        Context context = getContext();
        return Debug.getName(context, this.v) + "->" + Debug.getName(context, this.x) + " (pos:" + this.F + " Dpos/Dt:" + this.u;
    }

    /* JADX WARN: Code duplicated, block: B:26:0x006e  */
    /* JADX WARN: Code duplicated, block: B:27:0x0080  */
    /* JADX WARN: Code duplicated, block: B:32:0x0098  */
    /* JADX WARN: Code duplicated, block: B:35:0x00bd  */
    /* JADX WARN: Code duplicated, block: B:43:0x00cb  */
    /* JADX WARN: Code duplicated, block: B:49:0x00d9  */
    /* JADX WARN: Code duplicated, block: B:52:0x00e1  */
    /* JADX WARN: Code duplicated, block: B:58:0x00f8  */
    /* JADX WARN: Code duplicated, block: B:63:0x0103  */
    /* JADX WARN: Code duplicated, block: B:68:0x010e  */
    /* JADX WARN: Code duplicated, block: B:73:0x0118  */
    /* JADX WARN: Code duplicated, block: B:84:0x012f  */
    public void touchAnimateTo(int i, float f, float f2) {
        float f3;
        MotionScene motionScene;
        MotionScene.Transition transition;
        int i2;
        float f4;
        StopLogic stopLogic;
        float f5;
        float f6;
        float f7;
        int i3;
        c cVar;
        c cVar2;
        c cVar3;
        c cVar4;
        c cVar5;
        MotionScene.Transition transition2;
        c cVar6;
        c cVar7;
        MotionScene.Transition transition3;
        float f8;
        c cVar8;
        if (this.r == null || this.F == f) {
            return;
        }
        this.N = true;
        this.C = getNanoTime();
        float duration = this.r.getDuration() / 1000.0f;
        this.D = duration;
        this.H = f;
        this.J = true;
        StopLogic stopLogic2 = this.O;
        float f9 = qf.HUE_RED;
        if (i == 0 || i == 1 || i == 2) {
            if (i != 1 || i == 7) {
                f3 = 0.0f;
            } else {
                f3 = (i == 2 || i == 6) ? 1.0f : f;
            }
            motionScene = this.r;
            transition = motionScene.c;
            if (transition != null || (cVar7 = transition.l) == null) {
                i2 = 0;
            } else {
                i2 = cVar7.D;
            }
            f4 = this.F;
            stopLogic = this.O;
            if (i2 == 0) {
                float fE = motionScene.e();
                transition2 = this.r.c;
                if (transition2 != null && (cVar6 = transition2.l) != null) {
                    f9 = cVar6.s;
                }
                stopLogic.config(f4, f3, f2, duration, fE, f9);
            } else {
                if (transition != null || (cVar5 = transition.l) == null) {
                    f5 = 0.0f;
                } else {
                    f5 = cVar5.z;
                }
                if (transition != null || (cVar4 = transition.l) == null) {
                    f6 = 0.0f;
                } else {
                    f6 = cVar4.A;
                }
                if (transition != null || (cVar3 = transition.l) == null) {
                    f7 = 0.0f;
                } else {
                    f7 = cVar3.y;
                }
                if (transition != null && (cVar2 = transition.l) != null) {
                    f9 = cVar2.B;
                }
                float f10 = f9;
                if (transition != null || (cVar = transition.l) == null) {
                    i3 = 0;
                } else {
                    i3 = cVar.C;
                }
                stopLogic.springConfig(f4, f3, f2, f5, f6, f7, f10, i3);
            }
            int i4 = this.w;
            this.H = f3;
            this.w = i4;
            this.s = stopLogic2;
        } else {
            s11 s11Var = this.P;
            if (i == 4) {
                float f11 = this.F;
                float fE2 = this.r.e();
                s11Var.a = f2;
                s11Var.b = f11;
                s11Var.c = fE2;
                this.s = s11Var;
            } else if (i == 5) {
                float f12 = this.F;
                float fE3 = this.r.e();
                if (f2 > qf.HUE_RED) {
                    float f13 = f2 / fE3;
                    if (((f2 * f13) - (((fE3 * f13) * f13) / 2.0f)) + f12 > 1.0f) {
                        float f14 = this.F;
                        float fE4 = this.r.e();
                        s11Var.a = f2;
                        s11Var.b = f14;
                        s11Var.c = fE4;
                        this.s = s11Var;
                    } else {
                        float f15 = this.F;
                        float f16 = this.D;
                        float fE5 = this.r.e();
                        transition3 = this.r.c;
                        if (transition3 != null || (cVar8 = transition3.l) == null) {
                            f8 = 0.0f;
                        } else {
                            f8 = cVar8.s;
                        }
                        this.O.config(f15, f, f2, f16, fE5, f8);
                        this.u = qf.HUE_RED;
                        int i5 = this.w;
                        this.H = f;
                        this.w = i5;
                        this.s = stopLogic2;
                    }
                } else {
                    float f17 = (-f2) / fE3;
                    if ((((fE3 * f17) * f17) / 2.0f) + (f2 * f17) + f12 < qf.HUE_RED) {
                        float f18 = this.F;
                        float fE6 = this.r.e();
                        s11Var.a = f2;
                        s11Var.b = f18;
                        s11Var.c = fE6;
                        this.s = s11Var;
                    } else {
                        float f19 = this.F;
                        float f110 = this.D;
                        float fE7 = this.r.e();
                        transition3 = this.r.c;
                        if (transition3 != null) {
                            f8 = 0.0f;
                        } else {
                            f8 = 0.0f;
                        }
                        this.O.config(f19, f, f2, f110, fE7, f8);
                        this.u = qf.HUE_RED;
                        int i6 = this.w;
                        this.H = f;
                        this.w = i6;
                        this.s = stopLogic2;
                    }
                }
            } else if (i == 6 || i == 7) {
                if (i != 1) {
                    f3 = 0.0f;
                } else {
                    f3 = 0.0f;
                }
                motionScene = this.r;
                transition = motionScene.c;
                if (transition != null) {
                    i2 = 0;
                } else {
                    i2 = 0;
                }
                f4 = this.F;
                stopLogic = this.O;
                if (i2 == 0) {
                    float fE8 = motionScene.e();
                    transition2 = this.r.c;
                    if (transition2 != null) {
                        f9 = cVar6.s;
                    }
                    stopLogic.config(f4, f3, f2, duration, fE8, f9);
                } else {
                    if (transition != null) {
                        f5 = 0.0f;
                    } else {
                        f5 = 0.0f;
                    }
                    if (transition != null) {
                        f6 = 0.0f;
                    } else {
                        f6 = 0.0f;
                    }
                    if (transition != null) {
                        f7 = 0.0f;
                    } else {
                        f7 = 0.0f;
                    }
                    if (transition != null) {
                        f9 = cVar2.B;
                    }
                    float f111 = f9;
                    if (transition != null) {
                        i3 = 0;
                    } else {
                        i3 = 0;
                    }
                    stopLogic.springConfig(f4, f3, f2, f5, f6, f7, f111, i3);
                }
                int i7 = this.w;
                this.H = f3;
                this.w = i7;
                this.s = stopLogic2;
            }
        }
        this.I = false;
        this.C = getNanoTime();
        invalidate();
    }

    public void touchSpringTo(float f, float f2) {
        c cVar;
        c cVar2;
        c cVar3;
        c cVar4;
        c cVar5;
        if (this.r == null || this.F == f) {
            return;
        }
        this.N = true;
        this.C = getNanoTime();
        this.D = this.r.getDuration() / 1000.0f;
        this.H = f;
        this.J = true;
        float f3 = this.F;
        MotionScene.Transition transition = this.r.c;
        float f4 = qf.HUE_RED;
        float f5 = (transition == null || (cVar5 = transition.l) == null) ? 0.0f : cVar5.z;
        float f6 = (transition == null || (cVar4 = transition.l) == null) ? 0.0f : cVar4.A;
        float f7 = (transition == null || (cVar3 = transition.l) == null) ? 0.0f : cVar3.y;
        if (transition != null && (cVar2 = transition.l) != null) {
            f4 = cVar2.B;
        }
        this.O.springConfig(f3, f, f2, f5, f6, f7, f4, (transition == null || (cVar = transition.l) == null) ? 0 : cVar.C);
        int i = this.w;
        this.H = f;
        this.w = i;
        this.s = this.O;
        this.I = false;
        this.C = getNanoTime();
        invalidate();
    }

    public void transitionToEnd() {
        h(1.0f);
        this.v0 = null;
    }

    public void transitionToStart(Runnable runnable) {
        h(qf.HUE_RED);
        this.v0 = runnable;
    }

    public void transitionToState(int i, int i2, int i3, int i4) {
        StateSet stateSet;
        int iConvertToConstraintSet;
        MotionScene motionScene = this.r;
        if (motionScene != null && (stateSet = motionScene.b) != null && (iConvertToConstraintSet = stateSet.convertToConstraintSet(this.w, i, i2, i3)) != -1) {
            i = iConvertToConstraintSet;
        }
        int i5 = this.w;
        if (i5 == i) {
            return;
        }
        if (this.v == i) {
            h(qf.HUE_RED);
            if (i4 > 0) {
                this.D = i4 / 1000.0f;
                return;
            }
            return;
        }
        if (this.x == i) {
            h(1.0f);
            if (i4 > 0) {
                this.D = i4 / 1000.0f;
                return;
            }
            return;
        }
        this.x = i;
        if (i5 != -1) {
            setTransition(i5, i);
            h(1.0f);
            this.F = qf.HUE_RED;
            transitionToEnd();
            if (i4 > 0) {
                this.D = i4 / 1000.0f;
                return;
            }
            return;
        }
        this.N = false;
        this.H = 1.0f;
        this.E = qf.HUE_RED;
        this.F = qf.HUE_RED;
        this.G = getNanoTime();
        this.C = getNanoTime();
        this.I = false;
        this.s = null;
        if (i4 == -1) {
            this.D = this.r.getDuration() / 1000.0f;
        }
        this.v = -1;
        this.r.setTransition(-1, this.x);
        SparseArray sparseArray = new SparseArray();
        if (i4 == 0) {
            this.D = this.r.getDuration() / 1000.0f;
        } else if (i4 > 0) {
            this.D = i4 / 1000.0f;
        }
        int childCount = getChildCount();
        HashMap<View, MotionController> map = this.B;
        map.clear();
        for (int i6 = 0; i6 < childCount; i6++) {
            View childAt = getChildAt(i6);
            map.put(childAt, new MotionController(childAt));
            sparseArray.put(childAt.getId(), map.get(childAt));
        }
        this.J = true;
        ConstraintSet constraintSet = this.r.getConstraintSet(i);
        a aVar = this.H0;
        aVar.e(null, constraintSet);
        rebuildScene();
        aVar.a();
        int childCount2 = getChildCount();
        for (int i7 = 0; i7 < childCount2; i7++) {
            View childAt2 = getChildAt(i7);
            MotionController motionController = map.get(childAt2);
            if (motionController != null) {
                w11 w11Var = motionController.f;
                w11Var.c = qf.HUE_RED;
                w11Var.d = qf.HUE_RED;
                w11Var.i(childAt2.getX(), childAt2.getY(), childAt2.getWidth(), childAt2.getHeight());
                m11 m11Var = motionController.h;
                m11Var.getClass();
                childAt2.getX();
                childAt2.getY();
                childAt2.getWidth();
                childAt2.getHeight();
                m11Var.e(childAt2);
            }
        }
        int width = getWidth();
        int height = getHeight();
        if (this.e0 != null) {
            for (int i8 = 0; i8 < childCount; i8++) {
                MotionController motionController2 = map.get(getChildAt(i8));
                if (motionController2 != null) {
                    this.r.getKeyFrames(motionController2);
                }
            }
            ArrayList arrayList = this.e0;
            int size = arrayList.size();
            int i9 = 0;
            while (i9 < size) {
                Object obj = arrayList.get(i9);
                i9++;
                ((MotionHelper) obj).onPreSetup(this, map);
            }
            for (int i10 = 0; i10 < childCount; i10++) {
                MotionController motionController3 = map.get(getChildAt(i10));
                if (motionController3 != null) {
                    motionController3.setup(width, height, this.D, getNanoTime());
                }
            }
        } else {
            for (int i11 = 0; i11 < childCount; i11++) {
                MotionController motionController4 = map.get(getChildAt(i11));
                if (motionController4 != null) {
                    this.r.getKeyFrames(motionController4);
                    motionController4.setup(width, height, this.D, getNanoTime());
                }
            }
        }
        float staggered = this.r.getStaggered();
        if (staggered != qf.HUE_RED) {
            float fMin = Float.MAX_VALUE;
            float fMax = -3.4028235E38f;
            for (int i12 = 0; i12 < childCount; i12++) {
                MotionController motionController5 = map.get(getChildAt(i12));
                float finalY = motionController5.getFinalY() + motionController5.getFinalX();
                fMin = Math.min(fMin, finalY);
                fMax = Math.max(fMax, finalY);
            }
            for (int i13 = 0; i13 < childCount; i13++) {
                MotionController motionController6 = map.get(getChildAt(i13));
                float finalX = motionController6.getFinalX();
                float finalY2 = motionController6.getFinalY();
                motionController6.n = 1.0f / (1.0f - staggered);
                motionController6.m = staggered - ((((finalX + finalY2) - fMin) * staggered) / (fMax - fMin));
            }
        }
        this.E = qf.HUE_RED;
        this.F = qf.HUE_RED;
        this.J = true;
        invalidate();
    }

    public void updateState() {
        this.H0.e(this.r.getConstraintSet(this.v), this.r.getConstraintSet(this.x));
        rebuildScene();
    }

    public void updateStateAnimate(int i, ConstraintSet constraintSet, int i2) {
        if (this.r != null && this.w == i) {
            int i3 = sg1.view_transition;
            updateState(i3, getConstraintSet(i));
            setState(i3, -1, -1);
            updateState(i, constraintSet);
            MotionScene.Transition transition = new MotionScene.Transition(-1, this.r, i3, i);
            transition.setDuration(i2);
            setTransition(transition);
            transitionToEnd();
        }
    }

    public void viewTransition(int i, View... viewArr) {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            motionScene.viewTransition(i, viewArr);
        } else {
            Log.e("MotionLayout", " no motionScene");
        }
    }

    public void transitionToStart() {
        h(qf.HUE_RED);
    }

    public void transitionToEnd(Runnable runnable) {
        h(1.0f);
        this.v0 = runnable;
    }

    @Override // defpackage.i61
    public void onNestedScroll(View view, int i, int i2, int i3, int i4, int i5) {
    }

    public void updateState(int i, ConstraintSet constraintSet) {
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            motionScene.setConstraintSet(i, constraintSet);
        }
        updateState();
        if (this.w == i) {
            constraintSet.applyTo(this);
        }
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout
    public void setState(int i, int i2, int i3) {
        setState(v11.SETUP);
        this.w = i;
        this.v = -1;
        this.x = -1;
        ConstraintLayoutStates constraintLayoutStates = this.mConstraintLayoutSpec;
        if (constraintLayoutStates != null) {
            constraintLayoutStates.updateConstraints(i, i2, i3);
            return;
        }
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            motionScene.getConstraintSet(i).applyTo(this);
        }
    }

    public void setProgress(float f, float f2) {
        if (!isAttachedToWindow()) {
            u11 u11Var = this.u0;
            if (u11Var == null) {
                u11Var = new u11(this);
                this.u0 = u11Var;
            }
            u11Var.a = f;
            u11Var.b = f2;
            return;
        }
        setProgress(f);
        setState(v11.MOVING);
        this.u = f2;
        float f3 = qf.HUE_RED;
        if (f2 != qf.HUE_RED) {
            if (f2 > qf.HUE_RED) {
                f3 = 1.0f;
            }
            h(f3);
        } else {
            if (f == qf.HUE_RED || f == 1.0f) {
                return;
            }
            if (f > 0.5f) {
                f3 = 1.0f;
            }
            h(f3);
        }
    }

    public MotionLayout(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.t = null;
        this.u = qf.HUE_RED;
        this.v = -1;
        this.w = -1;
        this.x = -1;
        this.y = 0;
        this.z = 0;
        this.A = true;
        this.B = new HashMap();
        this.C = 0L;
        this.D = 1.0f;
        this.E = qf.HUE_RED;
        this.F = qf.HUE_RED;
        this.H = qf.HUE_RED;
        this.J = false;
        this.L = 0;
        this.N = false;
        this.O = new StopLogic();
        this.P = new s11(this);
        this.T = false;
        this.b0 = false;
        this.c0 = null;
        this.d0 = null;
        this.e0 = null;
        this.f0 = null;
        this.g0 = 0;
        this.h0 = -1L;
        this.i0 = qf.HUE_RED;
        this.j0 = 0;
        this.k0 = qf.HUE_RED;
        this.mMeasureDuringTransition = false;
        this.s0 = new KeyCache();
        this.t0 = false;
        this.v0 = null;
        this.w0 = null;
        this.x0 = 0;
        this.y0 = false;
        this.z0 = 0;
        this.A0 = new HashMap();
        this.E0 = new Rect();
        this.F0 = false;
        this.G0 = v11.UNDEFINED;
        this.H0 = new a(this);
        this.I0 = false;
        this.J0 = new RectF();
        this.K0 = null;
        this.L0 = null;
        this.M0 = new ArrayList();
        n(attributeSet);
    }

    public void setTransition(int i, int i2) {
        if (!isAttachedToWindow()) {
            u11 u11Var = this.u0;
            if (u11Var == null) {
                u11Var = new u11(this);
                this.u0 = u11Var;
            }
            u11Var.c = i;
            u11Var.d = i2;
            return;
        }
        MotionScene motionScene = this.r;
        if (motionScene != null) {
            this.v = i;
            this.x = i2;
            motionScene.setTransition(i, i2);
            this.H0.e(this.r.getConstraintSet(i), this.r.getConstraintSet(i2));
            rebuildScene();
            this.F = qf.HUE_RED;
            transitionToStart();
        }
    }

    public void setTransition(MotionScene.Transition transition) {
        this.r.setTransition(transition);
        setState(v11.SETUP);
        int i = this.w;
        MotionScene.Transition transition2 = this.r.c;
        if (i == (transition2 == null ? -1 : transition2.c)) {
            this.F = 1.0f;
            this.E = 1.0f;
            this.H = 1.0f;
        } else {
            this.F = qf.HUE_RED;
            this.E = qf.HUE_RED;
            this.H = qf.HUE_RED;
        }
        this.G = transition.isTransitionFlag(1) ? -1L : getNanoTime();
        int iF = this.r.f();
        MotionScene motionScene = this.r;
        MotionScene.Transition transition3 = motionScene.c;
        int i2 = transition3 != null ? transition3.c : -1;
        if (iF == this.v && i2 == this.x) {
            return;
        }
        this.v = iF;
        this.x = i2;
        motionScene.setTransition(iF, i2);
        ConstraintSet constraintSet = this.r.getConstraintSet(this.v);
        ConstraintSet constraintSet2 = this.r.getConstraintSet(this.x);
        a aVar = this.H0;
        aVar.e(constraintSet, constraintSet2);
        int i3 = this.v;
        int i4 = this.x;
        aVar.e = i3;
        aVar.f = i4;
        aVar.f();
        rebuildScene();
    }

    public MotionLayout(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.t = null;
        this.u = qf.HUE_RED;
        this.v = -1;
        this.w = -1;
        this.x = -1;
        this.y = 0;
        this.z = 0;
        this.A = true;
        this.B = new HashMap();
        this.C = 0L;
        this.D = 1.0f;
        this.E = qf.HUE_RED;
        this.F = qf.HUE_RED;
        this.H = qf.HUE_RED;
        this.J = false;
        this.L = 0;
        this.N = false;
        this.O = new StopLogic();
        this.P = new s11(this);
        this.T = false;
        this.b0 = false;
        this.c0 = null;
        this.d0 = null;
        this.e0 = null;
        this.f0 = null;
        this.g0 = 0;
        this.h0 = -1L;
        this.i0 = qf.HUE_RED;
        this.j0 = 0;
        this.k0 = qf.HUE_RED;
        this.mMeasureDuringTransition = false;
        this.s0 = new KeyCache();
        this.t0 = false;
        this.v0 = null;
        this.w0 = null;
        this.x0 = 0;
        this.y0 = false;
        this.z0 = 0;
        this.A0 = new HashMap();
        this.E0 = new Rect();
        this.F0 = false;
        this.G0 = v11.UNDEFINED;
        this.H0 = new a(this);
        this.I0 = false;
        this.J0 = new RectF();
        this.K0 = null;
        this.L0 = null;
        this.M0 = new ArrayList();
        n(attributeSet);
    }

    public void transitionToState(int i, int i2) {
        if (!isAttachedToWindow()) {
            u11 u11Var = this.u0;
            if (u11Var == null) {
                u11Var = new u11(this);
                this.u0 = u11Var;
            }
            u11Var.d = i;
            return;
        }
        transitionToState(i, -1, -1, i2);
    }

    public void transitionToState(int i, int i2, int i3) {
        transitionToState(i, i2, i3, -1);
    }

    public void transitionToState(int i) {
        if (!isAttachedToWindow()) {
            u11 u11Var = this.u0;
            if (u11Var == null) {
                u11Var = new u11(this);
                this.u0 = u11Var;
            }
            u11Var.d = i;
            return;
        }
        transitionToState(i, -1, -1);
    }
}
