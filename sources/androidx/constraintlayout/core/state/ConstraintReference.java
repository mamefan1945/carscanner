package androidx.constraintlayout.core.state;

import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.state.helpers.Facade;
import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import defpackage.ud;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintReference implements Reference {
    public float C;
    public float D;
    public Dimension F;
    public Dimension G;
    public Object H;
    public ConstraintWidget I;
    public final HashMap J;
    public HashMap K;
    public TypedBundle L;
    public Object a;
    public final State b;
    public String c = null;
    public Facade d = null;
    public int e = 0;
    public int f = 0;
    public float g = -1.0f;
    public float h = -1.0f;
    protected float mHorizontalBias = 0.5f;
    protected float mVerticalBias = 0.5f;
    protected int mMarginLeft = 0;
    protected int mMarginRight = 0;
    protected int mMarginStart = 0;
    protected int mMarginEnd = 0;
    protected int mMarginTop = 0;
    protected int mMarginBottom = 0;
    protected int mMarginLeftGone = 0;
    protected int mMarginRightGone = 0;
    protected int mMarginStartGone = 0;
    protected int mMarginEndGone = 0;
    protected int mMarginTopGone = 0;
    protected int mMarginBottomGone = 0;
    public int i = 0;
    public int j = 0;
    public float k = Float.NaN;
    public float l = Float.NaN;
    public float m = Float.NaN;
    public float n = Float.NaN;
    public float o = Float.NaN;
    public float p = Float.NaN;
    public float q = Float.NaN;
    public float r = Float.NaN;
    public float s = Float.NaN;
    public float t = Float.NaN;
    public float u = Float.NaN;
    public int v = 0;
    protected Object mLeftToLeft = null;
    protected Object mLeftToRight = null;
    protected Object mRightToLeft = null;
    protected Object mRightToRight = null;
    protected Object mStartToStart = null;
    protected Object mStartToEnd = null;
    protected Object mEndToStart = null;
    protected Object mEndToEnd = null;
    protected Object mTopToTop = null;
    protected Object mTopToBottom = null;
    public ConstraintReference w = null;
    protected Object mBottomToTop = null;
    protected Object mBottomToBottom = null;
    public ConstraintReference x = null;
    public Object y = null;
    public Object z = null;
    public Object A = null;
    public Object B = null;
    public State.Constraint E = null;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ConstraintReferenceFactory {
    }

    public ConstraintReference(State state) {
        Object obj = Dimension.WRAP_DIMENSION;
        this.F = Dimension.createFixed(obj);
        this.G = Dimension.createFixed(obj);
        this.J = new HashMap();
        this.K = new HashMap();
        this.L = null;
        this.b = state;
    }

    public final void a(ConstraintWidget constraintWidget, Object obj, State.Constraint constraint) {
        ConstraintWidget constraintWidget2 = obj instanceof Reference ? ((Reference) obj).getConstraintWidget() : null;
        if (constraintWidget2 == null) {
            return;
        }
        int[] iArr = a.a;
        int i = iArr[constraint.ordinal()];
        switch (iArr[constraint.ordinal()]) {
            case 1:
                ConstraintAnchor.Type type = ConstraintAnchor.Type.LEFT;
                constraintWidget.getAnchor(type).connect(constraintWidget2.getAnchor(type), this.mMarginLeft, this.mMarginLeftGone, false);
                break;
            case 2:
                constraintWidget.getAnchor(ConstraintAnchor.Type.LEFT).connect(constraintWidget2.getAnchor(ConstraintAnchor.Type.RIGHT), this.mMarginLeft, this.mMarginLeftGone, false);
                break;
            case 3:
                constraintWidget.getAnchor(ConstraintAnchor.Type.RIGHT).connect(constraintWidget2.getAnchor(ConstraintAnchor.Type.LEFT), this.mMarginRight, this.mMarginRightGone, false);
                break;
            case 4:
                ConstraintAnchor.Type type2 = ConstraintAnchor.Type.RIGHT;
                constraintWidget.getAnchor(type2).connect(constraintWidget2.getAnchor(type2), this.mMarginRight, this.mMarginRightGone, false);
                break;
            case 5:
                ConstraintAnchor.Type type3 = ConstraintAnchor.Type.LEFT;
                constraintWidget.getAnchor(type3).connect(constraintWidget2.getAnchor(type3), this.mMarginStart, this.mMarginStartGone, false);
                break;
            case 6:
                constraintWidget.getAnchor(ConstraintAnchor.Type.LEFT).connect(constraintWidget2.getAnchor(ConstraintAnchor.Type.RIGHT), this.mMarginStart, this.mMarginStartGone, false);
                break;
            case 7:
                constraintWidget.getAnchor(ConstraintAnchor.Type.RIGHT).connect(constraintWidget2.getAnchor(ConstraintAnchor.Type.LEFT), this.mMarginEnd, this.mMarginEndGone, false);
                break;
            case 8:
                ConstraintAnchor.Type type4 = ConstraintAnchor.Type.RIGHT;
                constraintWidget.getAnchor(type4).connect(constraintWidget2.getAnchor(type4), this.mMarginEnd, this.mMarginEndGone, false);
                break;
            case 9:
                ConstraintAnchor.Type type5 = ConstraintAnchor.Type.TOP;
                constraintWidget.getAnchor(type5).connect(constraintWidget2.getAnchor(type5), this.mMarginTop, this.mMarginTopGone, false);
                break;
            case 10:
                constraintWidget.getAnchor(ConstraintAnchor.Type.TOP).connect(constraintWidget2.getAnchor(ConstraintAnchor.Type.BOTTOM), this.mMarginTop, this.mMarginTopGone, false);
                break;
            case 11:
                constraintWidget.immediateConnect(ConstraintAnchor.Type.TOP, constraintWidget2, ConstraintAnchor.Type.BASELINE, this.mMarginTop, this.mMarginTopGone);
                break;
            case 12:
                constraintWidget.getAnchor(ConstraintAnchor.Type.BOTTOM).connect(constraintWidget2.getAnchor(ConstraintAnchor.Type.TOP), this.mMarginBottom, this.mMarginBottomGone, false);
                break;
            case 13:
                ConstraintAnchor.Type type6 = ConstraintAnchor.Type.BOTTOM;
                constraintWidget.getAnchor(type6).connect(constraintWidget2.getAnchor(type6), this.mMarginBottom, this.mMarginBottomGone, false);
                break;
            case 14:
                constraintWidget.immediateConnect(ConstraintAnchor.Type.BOTTOM, constraintWidget2, ConstraintAnchor.Type.BASELINE, this.mMarginBottom, this.mMarginBottomGone);
                break;
            case 15:
                constraintWidget.immediateConnect(ConstraintAnchor.Type.BASELINE, constraintWidget2, ConstraintAnchor.Type.BOTTOM, this.i, this.j);
                break;
            case 16:
                constraintWidget.immediateConnect(ConstraintAnchor.Type.BASELINE, constraintWidget2, ConstraintAnchor.Type.TOP, this.i, this.j);
                break;
            case 17:
                ConstraintAnchor.Type type7 = ConstraintAnchor.Type.BASELINE;
                constraintWidget.immediateConnect(type7, constraintWidget2, type7, this.i, this.j);
                break;
            case 18:
                constraintWidget.connectCircularConstraint(constraintWidget2, this.C, (int) this.D);
                break;
        }
    }

    public void addCustomColor(String str, int i) {
        this.J.put(str, Integer.valueOf(i));
    }

    public void addCustomFloat(String str, float f) {
        HashMap map = this.K;
        if (map == null) {
            map = new HashMap();
            this.K = map;
        }
        map.put(str, Float.valueOf(f));
    }

    public ConstraintReference alpha(float f) {
        this.s = f;
        return this;
    }

    @Override // androidx.constraintlayout.core.state.Reference
    public void apply() {
        if (this.I == null) {
            return;
        }
        Facade facade = this.d;
        if (facade != null) {
            facade.apply();
        }
        Dimension dimension = this.F;
        ConstraintWidget constraintWidget = this.I;
        State state = this.b;
        dimension.apply(state, constraintWidget, 0);
        this.G.apply(state, this.I, 1);
        this.mLeftToLeft = b(this.mLeftToLeft);
        this.mLeftToRight = b(this.mLeftToRight);
        this.mRightToLeft = b(this.mRightToLeft);
        this.mRightToRight = b(this.mRightToRight);
        this.mStartToStart = b(this.mStartToStart);
        this.mStartToEnd = b(this.mStartToEnd);
        this.mEndToStart = b(this.mEndToStart);
        this.mEndToEnd = b(this.mEndToEnd);
        this.mTopToTop = b(this.mTopToTop);
        this.mTopToBottom = b(this.mTopToBottom);
        this.mBottomToTop = b(this.mBottomToTop);
        this.mBottomToBottom = b(this.mBottomToBottom);
        this.y = b(this.y);
        this.z = b(this.z);
        this.A = b(this.A);
        applyWidgetConstraints();
        int i = this.e;
        if (i != 0) {
            this.I.setHorizontalChainStyle(i);
        }
        int i2 = this.f;
        if (i2 != 0) {
            this.I.setVerticalChainStyle(i2);
        }
        float f = this.g;
        if (f != -1.0f) {
            this.I.setHorizontalWeight(f);
        }
        float f2 = this.h;
        if (f2 != -1.0f) {
            this.I.setVerticalWeight(f2);
        }
        this.I.setHorizontalBiasPercent(this.mHorizontalBias);
        this.I.setVerticalBiasPercent(this.mVerticalBias);
        ConstraintWidget constraintWidget2 = this.I;
        WidgetFrame widgetFrame = constraintWidget2.frame;
        widgetFrame.pivotX = this.k;
        widgetFrame.pivotY = this.l;
        widgetFrame.rotationX = this.m;
        widgetFrame.rotationY = this.n;
        widgetFrame.rotationZ = this.o;
        widgetFrame.translationX = this.p;
        widgetFrame.translationY = this.q;
        widgetFrame.translationZ = this.r;
        widgetFrame.scaleX = this.t;
        widgetFrame.scaleY = this.u;
        widgetFrame.alpha = this.s;
        int i3 = this.v;
        widgetFrame.visibility = i3;
        constraintWidget2.setVisibility(i3);
        this.I.frame.b = this.L;
        HashMap map = this.J;
        if (map != null) {
            for (String str : map.keySet()) {
                this.I.frame.setCustomAttribute(str, TypedValues.Custom.TYPE_COLOR, ((Integer) map.get(str)).intValue());
            }
        }
        HashMap map2 = this.K;
        if (map2 != null) {
            for (String str2 : map2.keySet()) {
                this.I.frame.setCustomAttribute(str2, TypedValues.Custom.TYPE_FLOAT, ((Float) this.K.get(str2)).floatValue());
            }
        }
    }

    public void applyWidgetConstraints() {
        a(this.I, this.mLeftToLeft, State.Constraint.LEFT_TO_LEFT);
        a(this.I, this.mLeftToRight, State.Constraint.LEFT_TO_RIGHT);
        a(this.I, this.mRightToLeft, State.Constraint.RIGHT_TO_LEFT);
        a(this.I, this.mRightToRight, State.Constraint.RIGHT_TO_RIGHT);
        a(this.I, this.mStartToStart, State.Constraint.START_TO_START);
        a(this.I, this.mStartToEnd, State.Constraint.START_TO_END);
        a(this.I, this.mEndToStart, State.Constraint.END_TO_START);
        a(this.I, this.mEndToEnd, State.Constraint.END_TO_END);
        a(this.I, this.mTopToTop, State.Constraint.TOP_TO_TOP);
        a(this.I, this.mTopToBottom, State.Constraint.TOP_TO_BOTTOM);
        a(this.I, this.w, State.Constraint.TOP_TO_BASELINE);
        a(this.I, this.mBottomToTop, State.Constraint.BOTTOM_TO_TOP);
        a(this.I, this.mBottomToBottom, State.Constraint.BOTTOM_TO_BOTTOM);
        a(this.I, this.x, State.Constraint.BOTTOM_TO_BASELINE);
        a(this.I, this.y, State.Constraint.BASELINE_TO_BASELINE);
        a(this.I, this.z, State.Constraint.BASELINE_TO_TOP);
        a(this.I, this.A, State.Constraint.BASELINE_TO_BOTTOM);
        a(this.I, this.B, State.Constraint.CIRCULAR_CONSTRAINT);
    }

    public final Object b(Object obj) {
        if (obj == null) {
            return null;
        }
        return !(obj instanceof ConstraintReference) ? this.b.mReferences.get(obj) : obj;
    }

    public ConstraintReference baseline() {
        this.E = State.Constraint.BASELINE_TO_BASELINE;
        return this;
    }

    public ConstraintReference baselineToBaseline(Object obj) {
        this.E = State.Constraint.BASELINE_TO_BASELINE;
        this.y = obj;
        return this;
    }

    public ConstraintReference baselineToBottom(Object obj) {
        this.E = State.Constraint.BASELINE_TO_BOTTOM;
        this.A = obj;
        return this;
    }

    public ConstraintReference baselineToTop(Object obj) {
        this.E = State.Constraint.BASELINE_TO_TOP;
        this.z = obj;
        return this;
    }

    public ConstraintReference bias(float f) {
        State.Constraint constraint = this.E;
        if (constraint != null) {
            int i = a.a[constraint.ordinal()];
            if (i != 19) {
                if (i != 20) {
                    switch (i) {
                    }
                }
                this.mVerticalBias = f;
                return this;
            }
            this.mHorizontalBias = f;
            return this;
        }
        return this;
    }

    public ConstraintReference bottom() {
        if (this.mBottomToTop != null) {
            this.E = State.Constraint.BOTTOM_TO_TOP;
            return this;
        }
        this.E = State.Constraint.BOTTOM_TO_BOTTOM;
        return this;
    }

    public ConstraintReference bottomToBottom(Object obj) {
        this.E = State.Constraint.BOTTOM_TO_BOTTOM;
        this.mBottomToBottom = obj;
        return this;
    }

    public ConstraintReference bottomToTop(Object obj) {
        this.E = State.Constraint.BOTTOM_TO_TOP;
        this.mBottomToTop = obj;
        return this;
    }

    public ConstraintReference centerHorizontally(Object obj) {
        Object objB = b(obj);
        this.mStartToStart = objB;
        this.mEndToEnd = objB;
        this.E = State.Constraint.CENTER_HORIZONTALLY;
        this.mHorizontalBias = 0.5f;
        return this;
    }

    public ConstraintReference centerVertically(Object obj) {
        Object objB = b(obj);
        this.mTopToTop = objB;
        this.mBottomToBottom = objB;
        this.E = State.Constraint.CENTER_VERTICALLY;
        this.mVerticalBias = 0.5f;
        return this;
    }

    public ConstraintReference circularConstraint(Object obj, float f, float f2) {
        this.B = b(obj);
        this.C = f;
        this.D = f2;
        this.E = State.Constraint.CIRCULAR_CONSTRAINT;
        return this;
    }

    public ConstraintReference clear() {
        State.Constraint constraint = this.E;
        if (constraint == null) {
            clearAll();
            return this;
        }
        switch (a.a[constraint.ordinal()]) {
            case 1:
            case 2:
                this.mLeftToLeft = null;
                this.mLeftToRight = null;
                this.mMarginLeft = 0;
                this.mMarginLeftGone = 0;
                break;
            case 3:
            case 4:
                this.mRightToLeft = null;
                this.mRightToRight = null;
                this.mMarginRight = 0;
                this.mMarginRightGone = 0;
                break;
            case 5:
            case 6:
                this.mStartToStart = null;
                this.mStartToEnd = null;
                this.mMarginStart = 0;
                this.mMarginStartGone = 0;
                break;
            case 7:
            case 8:
                this.mEndToStart = null;
                this.mEndToEnd = null;
                this.mMarginEnd = 0;
                this.mMarginEndGone = 0;
                break;
            case 9:
            case 10:
            case 11:
                this.mTopToTop = null;
                this.mTopToBottom = null;
                this.w = null;
                this.mMarginTop = 0;
                this.mMarginTopGone = 0;
                break;
            case 12:
            case 13:
            case 14:
                this.mBottomToTop = null;
                this.mBottomToBottom = null;
                this.x = null;
                this.mMarginBottom = 0;
                this.mMarginBottomGone = 0;
                break;
            case 17:
                this.y = null;
                break;
            case 18:
                this.B = null;
                break;
        }
        return this;
    }

    public ConstraintReference clearAll() {
        this.mLeftToLeft = null;
        this.mLeftToRight = null;
        this.mMarginLeft = 0;
        this.mRightToLeft = null;
        this.mRightToRight = null;
        this.mMarginRight = 0;
        this.mStartToStart = null;
        this.mStartToEnd = null;
        this.mMarginStart = 0;
        this.mEndToStart = null;
        this.mEndToEnd = null;
        this.mMarginEnd = 0;
        this.mTopToTop = null;
        this.mTopToBottom = null;
        this.mMarginTop = 0;
        this.mBottomToTop = null;
        this.mBottomToBottom = null;
        this.mMarginBottom = 0;
        this.y = null;
        this.B = null;
        this.mHorizontalBias = 0.5f;
        this.mVerticalBias = 0.5f;
        this.mMarginLeftGone = 0;
        this.mMarginRightGone = 0;
        this.mMarginStartGone = 0;
        this.mMarginEndGone = 0;
        this.mMarginTopGone = 0;
        this.mMarginBottomGone = 0;
        return this;
    }

    public ConstraintReference clearHorizontal() {
        start().clear();
        end().clear();
        left().clear();
        right().clear();
        return this;
    }

    public ConstraintReference clearVertical() {
        top().clear();
        baseline().clear();
        bottom().clear();
        return this;
    }

    public ConstraintWidget createConstraintWidget() {
        return new ConstraintWidget(getWidth().d, getHeight().d);
    }

    public ConstraintReference end() {
        if (this.mEndToStart != null) {
            this.E = State.Constraint.END_TO_START;
            return this;
        }
        this.E = State.Constraint.END_TO_END;
        return this;
    }

    public ConstraintReference endToEnd(Object obj) {
        this.E = State.Constraint.END_TO_END;
        this.mEndToEnd = obj;
        return this;
    }

    public ConstraintReference endToStart(Object obj) {
        this.E = State.Constraint.END_TO_START;
        this.mEndToStart = obj;
        return this;
    }

    public float getAlpha() {
        return this.s;
    }

    @Override // androidx.constraintlayout.core.state.Reference
    public ConstraintWidget getConstraintWidget() {
        if (this.I == null) {
            ConstraintWidget constraintWidgetCreateConstraintWidget = createConstraintWidget();
            this.I = constraintWidgetCreateConstraintWidget;
            constraintWidgetCreateConstraintWidget.setCompanionWidget(this.H);
        }
        return this.I;
    }

    @Override // androidx.constraintlayout.core.state.Reference
    public Facade getFacade() {
        return this.d;
    }

    public Dimension getHeight() {
        return this.G;
    }

    public int getHorizontalChainStyle() {
        return this.e;
    }

    public float getHorizontalChainWeight() {
        return this.g;
    }

    @Override // androidx.constraintlayout.core.state.Reference
    public Object getKey() {
        return this.a;
    }

    public float getPivotX() {
        return this.k;
    }

    public float getPivotY() {
        return this.l;
    }

    public float getRotationX() {
        return this.m;
    }

    public float getRotationY() {
        return this.n;
    }

    public float getRotationZ() {
        return this.o;
    }

    public float getScaleX() {
        return this.t;
    }

    public float getScaleY() {
        return this.u;
    }

    public String getTag() {
        return this.c;
    }

    public float getTranslationX() {
        return this.p;
    }

    public float getTranslationY() {
        return this.q;
    }

    public float getTranslationZ() {
        return this.r;
    }

    public int getVerticalChainStyle(int i) {
        return this.f;
    }

    public float getVerticalChainWeight() {
        return this.h;
    }

    public Object getView() {
        return this.H;
    }

    public Dimension getWidth() {
        return this.F;
    }

    public ConstraintReference height(Dimension dimension) {
        return setHeight(dimension);
    }

    public ConstraintReference horizontalBias(float f) {
        this.mHorizontalBias = f;
        return this;
    }

    public ConstraintReference left() {
        if (this.mLeftToLeft != null) {
            this.E = State.Constraint.LEFT_TO_LEFT;
            return this;
        }
        this.E = State.Constraint.LEFT_TO_RIGHT;
        return this;
    }

    public ConstraintReference leftToLeft(Object obj) {
        this.E = State.Constraint.LEFT_TO_LEFT;
        this.mLeftToLeft = obj;
        return this;
    }

    public ConstraintReference leftToRight(Object obj) {
        this.E = State.Constraint.LEFT_TO_RIGHT;
        this.mLeftToRight = obj;
        return this;
    }

    public ConstraintReference margin(int i) {
        State.Constraint constraint = this.E;
        if (constraint == null) {
            this.mMarginLeft = i;
            this.mMarginRight = i;
            this.mMarginStart = i;
            this.mMarginEnd = i;
            this.mMarginTop = i;
            this.mMarginBottom = i;
            return this;
        }
        switch (a.a[constraint.ordinal()]) {
            case 1:
            case 2:
                this.mMarginLeft = i;
                break;
            case 3:
            case 4:
                this.mMarginRight = i;
                break;
            case 5:
            case 6:
                this.mMarginStart = i;
                break;
            case 7:
            case 8:
                this.mMarginEnd = i;
                break;
            case 9:
            case 10:
            case 11:
                this.mMarginTop = i;
                break;
            case 12:
            case 13:
            case 14:
                this.mMarginBottom = i;
                break;
            case 15:
            case 16:
            case 17:
                this.i = i;
                break;
            case 18:
                this.D = i;
                break;
        }
        return this;
    }

    public ConstraintReference marginGone(int i) {
        State.Constraint constraint = this.E;
        if (constraint == null) {
            this.mMarginLeftGone = i;
            this.mMarginRightGone = i;
            this.mMarginStartGone = i;
            this.mMarginEndGone = i;
            this.mMarginTopGone = i;
            this.mMarginBottomGone = i;
            return this;
        }
        switch (a.a[constraint.ordinal()]) {
            case 1:
            case 2:
                this.mMarginLeftGone = i;
                break;
            case 3:
            case 4:
                this.mMarginRightGone = i;
                break;
            case 5:
            case 6:
                this.mMarginStartGone = i;
                break;
            case 7:
            case 8:
                this.mMarginEndGone = i;
                break;
            case 9:
            case 10:
            case 11:
                this.mMarginTopGone = i;
                break;
            case 12:
            case 13:
            case 14:
                this.mMarginBottomGone = i;
                break;
            case 15:
            case 16:
            case 17:
                this.j = i;
                break;
        }
        return this;
    }

    public ConstraintReference pivotX(float f) {
        this.k = f;
        return this;
    }

    public ConstraintReference pivotY(float f) {
        this.l = f;
        return this;
    }

    public ConstraintReference right() {
        if (this.mRightToLeft != null) {
            this.E = State.Constraint.RIGHT_TO_LEFT;
            return this;
        }
        this.E = State.Constraint.RIGHT_TO_RIGHT;
        return this;
    }

    public ConstraintReference rightToLeft(Object obj) {
        this.E = State.Constraint.RIGHT_TO_LEFT;
        this.mRightToLeft = obj;
        return this;
    }

    public ConstraintReference rightToRight(Object obj) {
        this.E = State.Constraint.RIGHT_TO_RIGHT;
        this.mRightToRight = obj;
        return this;
    }

    public ConstraintReference rotationX(float f) {
        this.m = f;
        return this;
    }

    public ConstraintReference rotationY(float f) {
        this.n = f;
        return this;
    }

    public ConstraintReference rotationZ(float f) {
        this.o = f;
        return this;
    }

    public ConstraintReference scaleX(float f) {
        this.t = f;
        return this;
    }

    public ConstraintReference scaleY(float f) {
        this.u = f;
        return this;
    }

    @Override // androidx.constraintlayout.core.state.Reference
    public void setConstraintWidget(ConstraintWidget constraintWidget) {
        if (constraintWidget == null) {
            return;
        }
        this.I = constraintWidget;
        constraintWidget.setCompanionWidget(this.H);
    }

    public void setFacade(Facade facade) {
        this.d = facade;
        if (facade != null) {
            setConstraintWidget(facade.getConstraintWidget());
        }
    }

    public ConstraintReference setHeight(Dimension dimension) {
        this.G = dimension;
        return this;
    }

    public void setHorizontalChainStyle(int i) {
        this.e = i;
    }

    public void setHorizontalChainWeight(float f) {
        this.g = f;
    }

    @Override // androidx.constraintlayout.core.state.Reference
    public void setKey(Object obj) {
        this.a = obj;
    }

    public void setTag(String str) {
        this.c = str;
    }

    public void setVerticalChainStyle(int i) {
        this.f = i;
    }

    public void setVerticalChainWeight(float f) {
        this.h = f;
    }

    public void setView(Object obj) {
        this.H = obj;
        ConstraintWidget constraintWidget = this.I;
        if (constraintWidget != null) {
            constraintWidget.setCompanionWidget(obj);
        }
    }

    public ConstraintReference setWidth(Dimension dimension) {
        this.F = dimension;
        return this;
    }

    public ConstraintReference start() {
        if (this.mStartToStart != null) {
            this.E = State.Constraint.START_TO_START;
            return this;
        }
        this.E = State.Constraint.START_TO_END;
        return this;
    }

    public ConstraintReference startToEnd(Object obj) {
        this.E = State.Constraint.START_TO_END;
        this.mStartToEnd = obj;
        return this;
    }

    public ConstraintReference startToStart(Object obj) {
        this.E = State.Constraint.START_TO_START;
        this.mStartToStart = obj;
        return this;
    }

    public ConstraintReference top() {
        if (this.mTopToTop != null) {
            this.E = State.Constraint.TOP_TO_TOP;
            return this;
        }
        this.E = State.Constraint.TOP_TO_BOTTOM;
        return this;
    }

    public ConstraintReference topToBottom(Object obj) {
        this.E = State.Constraint.TOP_TO_BOTTOM;
        this.mTopToBottom = obj;
        return this;
    }

    public ConstraintReference topToTop(Object obj) {
        this.E = State.Constraint.TOP_TO_TOP;
        this.mTopToTop = obj;
        return this;
    }

    public ConstraintReference translationX(float f) {
        this.p = f;
        return this;
    }

    public ConstraintReference translationY(float f) {
        this.q = f;
        return this;
    }

    public ConstraintReference translationZ(float f) {
        this.r = f;
        return this;
    }

    public void validate() throws ud {
        ArrayList arrayList = new ArrayList();
        if (this.mLeftToLeft != null && this.mLeftToRight != null) {
            arrayList.add("LeftToLeft and LeftToRight both defined");
        }
        if (this.mRightToLeft != null && this.mRightToRight != null) {
            arrayList.add("RightToLeft and RightToRight both defined");
        }
        if (this.mStartToStart != null && this.mStartToEnd != null) {
            arrayList.add("StartToStart and StartToEnd both defined");
        }
        if (this.mEndToStart != null && this.mEndToEnd != null) {
            arrayList.add("EndToStart and EndToEnd both defined");
        }
        if ((this.mLeftToLeft != null || this.mLeftToRight != null || this.mRightToLeft != null || this.mRightToRight != null) && (this.mStartToStart != null || this.mStartToEnd != null || this.mEndToStart != null || this.mEndToEnd != null)) {
            arrayList.add("Both left/right and start/end constraints defined");
        }
        if (arrayList.size() > 0) {
            throw new ud(arrayList, (byte) 1);
        }
    }

    public ConstraintReference verticalBias(float f) {
        this.mVerticalBias = f;
        return this;
    }

    public ConstraintReference visibility(int i) {
        this.v = i;
        return this;
    }

    public ConstraintReference width(Dimension dimension) {
        return setWidth(dimension);
    }

    public ConstraintReference marginGone(Object obj) {
        return marginGone(this.b.convertDimension(obj));
    }

    public ConstraintReference margin(Object obj) {
        return margin(this.b.convertDimension(obj));
    }
}
