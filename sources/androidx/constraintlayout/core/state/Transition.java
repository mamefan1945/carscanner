package androidx.constraintlayout.core.state;

import androidx.constraintlayout.core.motion.CustomVariable;
import androidx.constraintlayout.core.motion.Motion;
import androidx.constraintlayout.core.motion.MotionWidget;
import androidx.constraintlayout.core.motion.key.MotionKeyAttributes;
import androidx.constraintlayout.core.motion.key.MotionKeyCycle;
import androidx.constraintlayout.core.motion.key.MotionKeyPosition;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.core.motion.utils.SpringStopEngine;
import androidx.constraintlayout.core.motion.utils.StopEngine;
import androidx.constraintlayout.core.motion.utils.StopLogicEngine;
import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import defpackage.di1;
import defpackage.my1;
import defpackage.qf;
import defpackage.u42;
import defpackage.v42;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Transition implements TypedValues {
    public static final int END = 1;
    public static final int INTERPOLATED = 2;
    public static final int START = 0;
    public final HashMap a = new HashMap();
    public final HashMap b = new HashMap();
    public final TypedBundle c = new TypedBundle();
    public String d = null;
    public Easing e = null;
    public final short f = 400;
    public float g = qf.HUE_RED;
    public v42 h = null;
    public final CorePixelDp i;
    public int j;
    public int k;
    public int l;
    public int m;
    public int n;
    public int o;
    public boolean p;

    public Transition(CorePixelDp corePixelDp) {
        this.i = corePixelDp;
    }

    public static Interpolator getInterpolator(int i, String str) {
        switch (i) {
            case -1:
                return new my1((byte) 6);
            case 0:
                return new my1((byte) 6);
            case 1:
                return new my1((byte) 6);
            case 2:
                return new my1((byte) 6);
            case 3:
                return new my1((byte) 6);
            case 4:
                return new my1((byte) 6);
            case 5:
                return new my1((byte) 6);
            case 6:
                return new my1((byte) 6);
            default:
                return null;
        }
    }

    public void addCustomColor(int i, String str, String str2, int i2) {
        getWidgetState(str, null, i).getFrame(i).addCustomColor(str2, i2);
    }

    public void addCustomFloat(int i, String str, String str2, float f) {
        getWidgetState(str, null, i).getFrame(i).addCustomFloat(str2, f);
    }

    public void addKeyAttribute(String str, TypedBundle typedBundle) {
        getWidgetState(str, null, 0).setKeyAttribute(typedBundle);
    }

    public void addKeyCycle(String str, TypedBundle typedBundle) {
        getWidgetState(str, null, 0).setKeyCycle(typedBundle);
    }

    public void addKeyPosition(String str, int i, int i2, float f, float f2) {
        TypedBundle typedBundle = new TypedBundle();
        typedBundle.add(TypedValues.PositionType.TYPE_POSITION_TYPE, 2);
        typedBundle.add(100, i);
        typedBundle.add(TypedValues.PositionType.TYPE_PERCENT_X, f);
        typedBundle.add(TypedValues.PositionType.TYPE_PERCENT_Y, f2);
        getWidgetState(str, null, 0).setKeyPosition(typedBundle);
        u42 u42Var = new u42();
        u42Var.a = i;
        u42Var.b = f;
        u42Var.c = f2;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = this.a;
        HashMap map2 = (HashMap) map.get(numValueOf);
        if (map2 == null) {
            map2 = new HashMap();
            map.put(Integer.valueOf(i), map2);
        }
        map2.put(str, u42Var);
    }

    public void calcStagger() {
        float fMin;
        float fMax;
        float f = this.g;
        if (f == qf.HUE_RED) {
            return;
        }
        boolean z = ((double) f) < 0.0d;
        float fAbs = Math.abs(f);
        HashMap map = this.b;
        Iterator it = map.keySet().iterator();
        do {
            fMin = Float.MAX_VALUE;
            fMax = -3.4028235E38f;
            if (!it.hasNext()) {
                Iterator it2 = map.keySet().iterator();
                while (it2.hasNext()) {
                    Motion motion = ((WidgetState) map.get((String) it2.next())).d;
                    float finalY = motion.getFinalY() + motion.getFinalX();
                    fMin = Math.min(fMin, finalY);
                    fMax = Math.max(fMax, finalY);
                }
                Iterator it3 = map.keySet().iterator();
                while (it3.hasNext()) {
                    Motion motion2 = ((WidgetState) map.get((String) it3.next())).d;
                    float finalY2 = motion2.getFinalY() + motion2.getFinalX();
                    float f2 = fMax - fMin;
                    float f3 = fAbs - (((finalY2 - fMin) * fAbs) / f2);
                    if (z) {
                        f3 = fAbs - (((fMax - finalY2) / f2) * fAbs);
                    }
                    motion2.setStaggerScale(1.0f / (1.0f - fAbs));
                    motion2.setStaggerOffset(f3);
                }
                return;
            }
        } while (Float.isNaN(((WidgetState) map.get((String) it.next())).d.getMotionStagger()));
        Iterator it4 = map.keySet().iterator();
        while (it4.hasNext()) {
            float motionStagger = ((WidgetState) map.get((String) it4.next())).d.getMotionStagger();
            if (!Float.isNaN(motionStagger)) {
                fMin = Math.min(fMin, motionStagger);
                fMax = Math.max(fMax, motionStagger);
            }
        }
        Iterator it5 = map.keySet().iterator();
        while (it5.hasNext()) {
            Motion motion3 = ((WidgetState) map.get((String) it5.next())).d;
            float motionStagger2 = motion3.getMotionStagger();
            if (!Float.isNaN(motionStagger2)) {
                float f4 = 1.0f / (1.0f - fAbs);
                float f5 = fMax - fMin;
                float f6 = fAbs - (((motionStagger2 - fMin) * fAbs) / f5);
                if (z) {
                    f6 = fAbs - (((fMax - motionStagger2) / f5) * fAbs);
                }
                motion3.setStaggerScale(f4);
                motion3.setStaggerOffset(f6);
            }
        }
    }

    public void clear() {
        this.b.clear();
    }

    public boolean contains(String str) {
        return this.b.containsKey(str);
    }

    public float dragToProgress(float f, int i, int i2, float f2, float f3) {
        float fAbs;
        float f4;
        float fAbs2;
        float f5;
        HashMap map = this.b;
        Iterator it = map.values().iterator();
        WidgetState widgetState = it.hasNext() ? (WidgetState) it.next() : null;
        v42 v42Var = this.h;
        if (v42Var == null || widgetState == null) {
            if (widgetState != null) {
                return (-f3) / widgetState.j;
            }
            return 1.0f;
        }
        String str = v42Var.a;
        float[][] fArr = v42.s;
        if (str == null) {
            float[] fArr2 = fArr[v42Var.e];
            float f6 = widgetState.j;
            float f7 = fArr2[0];
            fAbs2 = (f7 != qf.HUE_RED ? Math.abs(f7) * f2 : Math.abs(fArr2[1]) * f3) / f6;
            f5 = this.h.f;
        } else {
            WidgetState widgetState2 = (WidgetState) map.get(str);
            v42 v42Var2 = this.h;
            float[] fArr3 = fArr[v42Var2.e];
            float[] fArr4 = v42.r[v42Var2.b];
            float[] fArr5 = new float[2];
            widgetState2.interpolate(i, i2, f, this);
            widgetState2.d.getDpDt(f, fArr4[0], fArr4[1], fArr5);
            float f8 = fArr3[0];
            if (f8 != qf.HUE_RED) {
                fAbs = Math.abs(f8) * f2;
                f4 = fArr5[0];
            } else {
                fAbs = Math.abs(fArr3[1]) * f3;
                f4 = fArr5[1];
            }
            fAbs2 = fAbs / f4;
            f5 = this.h.f;
        }
        return fAbs2 * f5;
    }

    public void fillKeyPositions(WidgetFrame widgetFrame, float[] fArr, float[] fArr2, float[] fArr3) {
        u42 u42Var;
        int i = 0;
        for (int i2 = 0; i2 <= 100; i2++) {
            HashMap map = (HashMap) this.a.get(Integer.valueOf(i2));
            if (map != null && (u42Var = (u42) map.get(widgetFrame.widget.stringId)) != null) {
                fArr[i] = u42Var.b;
                fArr2[i] = u42Var.c;
                fArr3[i] = u42Var.a;
                i++;
            }
        }
    }

    public u42 findNextPosition(String str, int i) {
        u42 u42Var;
        while (i <= 100) {
            HashMap map = (HashMap) this.a.get(Integer.valueOf(i));
            if (map != null && (u42Var = (u42) map.get(str)) != null) {
                return u42Var;
            }
            i++;
        }
        return null;
    }

    public u42 findPreviousPosition(String str, int i) {
        u42 u42Var;
        while (i >= 0) {
            HashMap map = (HashMap) this.a.get(Integer.valueOf(i));
            if (map != null && (u42Var = (u42) map.get(str)) != null) {
                return u42Var;
            }
            i--;
        }
        return null;
    }

    public int getAutoTransition() {
        return 0;
    }

    public WidgetFrame getEnd(String str) {
        WidgetState widgetState = (WidgetState) this.b.get(str);
        if (widgetState == null) {
            return null;
        }
        return widgetState.b;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public int getId(String str) {
        return 0;
    }

    public WidgetFrame getInterpolated(String str) {
        WidgetState widgetState = (WidgetState) this.b.get(str);
        if (widgetState == null) {
            return null;
        }
        return widgetState.c;
    }

    public int getInterpolatedHeight() {
        return this.o;
    }

    public int getInterpolatedWidth() {
        return this.n;
    }

    public int getKeyFrames(String str, float[] fArr, int[] iArr, int[] iArr2) {
        return ((WidgetState) this.b.get(str)).d.buildKeyFrames(fArr, iArr, iArr2);
    }

    public Motion getMotion(String str) {
        return getWidgetState(str, null, 0).d;
    }

    public int getNumberKeyPositions(WidgetFrame widgetFrame) {
        int i = 0;
        for (int i2 = 0; i2 <= 100; i2++) {
            HashMap map = (HashMap) this.a.get(Integer.valueOf(i2));
            if (map != null && ((u42) map.get(widgetFrame.widget.stringId)) != null) {
                i++;
            }
        }
        return i;
    }

    public float[] getPath(String str) {
        WidgetState widgetState = (WidgetState) this.b.get(str);
        float[] fArr = new float[di1.AppCompatTheme_windowMinWidthMajor];
        widgetState.d.buildPath(fArr, 62);
        return fArr;
    }

    public WidgetFrame getStart(String str) {
        WidgetState widgetState = (WidgetState) this.b.get(str);
        if (widgetState == null) {
            return null;
        }
        return widgetState.a;
    }

    public float getTouchUpProgress(long j) {
        v42 v42Var = this.h;
        if (v42Var != null) {
            return v42Var.c.isStopped() ? v42Var.o : v42Var.c.getInterpolation((j - v42Var.q) * 1.0E-9f);
        }
        return qf.HUE_RED;
    }

    public WidgetState getWidgetState(String str, ConstraintWidget constraintWidget, int i) {
        HashMap map = this.b;
        WidgetState widgetState = (WidgetState) map.get(str);
        if (widgetState == null) {
            widgetState = new WidgetState();
            TypedBundle typedBundle = this.c;
            Motion motion = widgetState.d;
            typedBundle.applyDelta(motion);
            widgetState.f.updateMotion(motion);
            map.put(str, widgetState);
            if (constraintWidget != null) {
                widgetState.update(constraintWidget, i);
            }
        }
        return widgetState;
    }

    public boolean hasOnSwipe() {
        return this.h != null;
    }

    public boolean hasPositionKeyframes() {
        return this.a.size() > 0;
    }

    public void interpolate(int i, int i2, float f) {
        if (this.p) {
            int i3 = this.j;
            this.n = (int) (((this.l - i3) * f) + i3 + 0.5f);
            int i4 = this.k;
            this.o = (int) (((this.m - i4) * f) + i4 + 0.5f);
        }
        Easing easing = this.e;
        if (easing != null) {
            f = (float) easing.get(f);
        }
        HashMap map = this.b;
        Iterator it = map.keySet().iterator();
        while (it.hasNext()) {
            ((WidgetState) map.get((String) it.next())).interpolate(i, i2, f, this);
        }
    }

    public boolean isEmpty() {
        return this.b.isEmpty();
    }

    public boolean isFirstDownAccepted(float f, float f2) {
        v42 v42Var = this.h;
        if (v42Var == null) {
            return false;
        }
        String str = v42Var.d;
        if (str == null) {
            return true;
        }
        WidgetState widgetState = (WidgetState) this.b.get(str);
        if (widgetState == null) {
            System.err.println("mLimitBoundsTo target is null");
            return false;
        }
        WidgetFrame frame = widgetState.getFrame(2);
        return f >= ((float) frame.left) && f < ((float) frame.right) && f2 >= ((float) frame.top) && f2 < ((float) frame.bottom);
    }

    public boolean isTouchNotDone(float f) {
        StopEngine stopEngine;
        v42 v42Var = this.h;
        return (v42Var.j == 3 || (stopEngine = v42Var.c) == null || stopEngine.isStopped()) ? false : true;
    }

    public void setTouchUp(float f, long j, float f2, float f3) {
        SpringStopEngine springStopEngine;
        StopLogicEngine stopLogicEngine;
        StopLogicEngine.Decelerate decelerate;
        v42 v42Var = this.h;
        if (v42Var != null) {
            WidgetState widgetState = (WidgetState) this.b.get(v42Var.a);
            float[] fArr = new float[2];
            v42 v42Var2 = this.h;
            float[] fArr2 = v42.s[v42Var2.e];
            float[] fArr3 = v42.r[v42Var2.b];
            widgetState.d.getDpDt(f, fArr3[0], fArr3[1], fArr);
            if (Math.abs((fArr2[1] * fArr[1]) + (fArr2[0] * fArr[0])) < 0.01d) {
                fArr[0] = 0.01f;
                fArr[1] = 0.01f;
            }
            float f4 = fArr2[0];
            float fMax = qf.HUE_RED;
            float f5 = f4 != qf.HUE_RED ? f2 / fArr[0] : f3 / fArr[1];
            v42 v42Var3 = this.h;
            float fSignum = f5 * v42Var3.f;
            float f6 = this.f * 0.001f;
            v42Var3.q = j;
            float fAbs = Math.abs(fSignum);
            float f7 = v42Var3.h;
            if (fAbs > f7) {
                fSignum = Math.signum(fSignum) * f7;
            }
            float fAbs2 = (((Math.abs(fSignum) * 0.5f) * fSignum) / v42Var3.i) + f;
            switch (v42Var3.j) {
                case 1:
                    if (f >= 1.0f) {
                        fMax = 1.0f;
                    }
                    break;
                case 2:
                    if (f > qf.HUE_RED) {
                        fMax = 1.0f;
                    }
                    break;
                case 3:
                    fMax = Float.NaN;
                    break;
                case 4:
                    fMax = Math.max(qf.HUE_RED, Math.min(1.0f, fAbs2));
                    break;
                case 5:
                    if (fAbs2 > 0.2f && fAbs2 < 0.8f) {
                        fMax = fAbs2;
                    } else if (fAbs2 > 0.5f) {
                        fMax = 1.0f;
                    }
                    break;
                case 6:
                    fMax = 1.0f;
                    break;
                case 7:
                    break;
                default:
                    if (fAbs2 > 0.5d) {
                        fMax = 1.0f;
                    }
                    break;
            }
            v42Var3.o = fMax;
            if (fMax == f) {
                v42Var3.c = null;
                return;
            }
            if (v42Var3.j == 4 && v42Var3.g == 0) {
                StopEngine stopEngine = v42Var3.c;
                if (stopEngine instanceof StopLogicEngine.Decelerate) {
                    decelerate = (StopLogicEngine.Decelerate) stopEngine;
                } else {
                    decelerate = new StopLogicEngine.Decelerate();
                    v42Var3.c = decelerate;
                }
                decelerate.config(f, v42Var3.o, fSignum);
                return;
            }
            int i = v42Var3.g;
            StopEngine stopEngine2 = v42Var3.c;
            if (i == 0) {
                if (stopEngine2 instanceof StopLogicEngine) {
                    stopLogicEngine = (StopLogicEngine) stopEngine2;
                } else {
                    stopLogicEngine = new StopLogicEngine();
                    v42Var3.c = stopLogicEngine;
                }
                stopLogicEngine.config(f, v42Var3.o, fSignum, f6, v42Var3.i, v42Var3.h);
                return;
            }
            float f8 = fSignum;
            if (stopEngine2 instanceof SpringStopEngine) {
                springStopEngine = (SpringStopEngine) stopEngine2;
            } else {
                springStopEngine = new SpringStopEngine();
                v42Var3.c = springStopEngine;
            }
            springStopEngine.springConfig(f, v42Var3.o, f8, v42Var3.k, v42Var3.l, v42Var3.m, v42Var3.n, v42Var3.p);
        }
    }

    public void setTransitionProperties(TypedBundle typedBundle) {
        typedBundle.applyDelta(this.c);
        typedBundle.applyDelta(this);
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, String str) {
        if (i != 705) {
            return false;
        }
        this.d = str;
        this.e = Easing.getInterpolator(str);
        return false;
    }

    public void updateFrom(ConstraintWidgetContainer constraintWidgetContainer, int i) {
        ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = constraintWidgetContainer.mListDimensionBehaviors;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour = dimensionBehaviourArr[0];
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
        boolean z = dimensionBehaviour == dimensionBehaviour2;
        this.p = z;
        this.p = z | (dimensionBehaviourArr[1] == dimensionBehaviour2);
        if (i == 0) {
            int width = constraintWidgetContainer.getWidth();
            this.j = width;
            this.n = width;
            int height = constraintWidgetContainer.getHeight();
            this.k = height;
            this.o = height;
        } else {
            this.l = constraintWidgetContainer.getWidth();
            this.m = constraintWidgetContainer.getHeight();
        }
        ArrayList<ConstraintWidget> children = constraintWidgetContainer.getChildren();
        int size = children.size();
        WidgetState[] widgetStateArr = new WidgetState[size];
        for (int i2 = 0; i2 < size; i2++) {
            ConstraintWidget constraintWidget = children.get(i2);
            WidgetState widgetState = getWidgetState(constraintWidget.stringId, null, i);
            widgetStateArr[i2] = widgetState;
            widgetState.update(constraintWidget, i);
            String animateRelativeTo = widgetState.d.getAnimateRelativeTo();
            if (animateRelativeTo != null) {
                widgetState.setPathRelative(getWidgetState(animateRelativeTo, null, i));
            }
        }
        calcStagger();
    }

    public void addKeyAttribute(String str, TypedBundle typedBundle, CustomVariable[] customVariableArr) {
        getWidgetState(str, null, 0).setKeyAttribute(typedBundle, customVariableArr);
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, boolean z) {
        return false;
    }

    public WidgetFrame getEnd(ConstraintWidget constraintWidget) {
        return getWidgetState(constraintWidget.stringId, null, 1).b;
    }

    public WidgetFrame getInterpolated(ConstraintWidget constraintWidget) {
        return getWidgetState(constraintWidget.stringId, null, 2).c;
    }

    public WidgetFrame getStart(ConstraintWidget constraintWidget) {
        return getWidgetState(constraintWidget.stringId, null, 0).a;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, float f) {
        if (i != 706) {
            return false;
        }
        this.g = f;
        return false;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, int i2) {
        return false;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class WidgetState {
        public final WidgetFrame a;
        public final WidgetFrame b;
        public final WidgetFrame c;
        public final Motion d;
        public final MotionWidget f;
        public final MotionWidget g;
        public final MotionWidget h;
        public boolean e = true;
        public final KeyCache i = new KeyCache();
        public int j = -1;

        public WidgetState() {
            WidgetFrame widgetFrame = new WidgetFrame();
            this.a = widgetFrame;
            WidgetFrame widgetFrame2 = new WidgetFrame();
            this.b = widgetFrame2;
            WidgetFrame widgetFrame3 = new WidgetFrame();
            this.c = widgetFrame3;
            MotionWidget motionWidget = new MotionWidget(widgetFrame);
            this.f = motionWidget;
            MotionWidget motionWidget2 = new MotionWidget(widgetFrame2);
            this.g = motionWidget2;
            this.h = new MotionWidget(widgetFrame3);
            Motion motion = new Motion(motionWidget);
            this.d = motion;
            motion.setStart(motionWidget);
            motion.setEnd(motionWidget2);
        }

        public WidgetFrame getFrame(int i) {
            if (i == 0) {
                return this.a;
            }
            return i == 1 ? this.b : this.c;
        }

        public void interpolate(int i, int i2, float f, Transition transition) {
            this.j = i2;
            if (this.e) {
                this.d.setup(i, i2, 1.0f, System.nanoTime());
                this.e = false;
            }
            WidgetFrame.interpolate(i, i2, this.c, this.a, this.b, transition, f);
            this.c.interpolatedPos = f;
            this.d.interpolate(this.h, f, System.nanoTime(), this.i);
        }

        public void setKeyAttribute(TypedBundle typedBundle, CustomVariable[] customVariableArr) {
            MotionKeyAttributes motionKeyAttributes = new MotionKeyAttributes();
            typedBundle.applyDelta(motionKeyAttributes);
            if (customVariableArr != null) {
                for (int i = 0; i < customVariableArr.length; i++) {
                    motionKeyAttributes.mCustom.put(customVariableArr[i].getName(), customVariableArr[i]);
                }
            }
            this.d.addKey(motionKeyAttributes);
        }

        public void setKeyCycle(TypedBundle typedBundle) {
            MotionKeyCycle motionKeyCycle = new MotionKeyCycle();
            typedBundle.applyDelta(motionKeyCycle);
            this.d.addKey(motionKeyCycle);
        }

        public void setKeyPosition(TypedBundle typedBundle) {
            MotionKeyPosition motionKeyPosition = new MotionKeyPosition();
            typedBundle.applyDelta(motionKeyPosition);
            this.d.addKey(motionKeyPosition);
        }

        public void setPathRelative(WidgetState widgetState) {
            this.d.setupRelative(widgetState.d);
        }

        /* JADX WARN: Type inference fix 'apply assigned field type' failed
        java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
        	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
        	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
        	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
         */
        public void update(ConstraintWidget constraintWidget, int i) {
            Motion motion = this.d;
            if (i == 0) {
                this.a.update(constraintWidget);
                MotionWidget motionWidget = this.f;
                motionWidget.updateMotion(motionWidget);
                motion.setStart(motionWidget);
                this.e = true;
                return;
            }
            if (i == 1) {
                this.b.update(constraintWidget);
                motion.setEnd(this.g);
                this.e = true;
            }
        }

        public void setKeyAttribute(TypedBundle typedBundle) {
            MotionKeyAttributes motionKeyAttributes = new MotionKeyAttributes();
            typedBundle.applyDelta(motionKeyAttributes);
            this.d.addKey(motionKeyAttributes);
        }
    }

    private WidgetState getWidgetState(String str) {
        return (WidgetState) this.b.get(str);
    }

    public Interpolator getInterpolator() {
        return getInterpolator(0, this.d);
    }

    public void addKeyPosition(String str, TypedBundle typedBundle) {
        getWidgetState(str, null, 0).setKeyPosition(typedBundle);
    }
}
